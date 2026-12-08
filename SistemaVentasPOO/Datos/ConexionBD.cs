using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Excepciones;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO.Datos
{
    public static class ConexionBD
    {
        private static readonly string cadenaConexion =
            ObtenerCadenaConexion();

        private static string ObtenerCadenaConexion()
        {
            var configuracion =
                ConfigurationManager.ConnectionStrings["ConexionTaller"];

            if (configuracion == null ||
                string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión ConexionTaller.");
            }

            return configuracion.ConnectionString;
        }

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }

        public static bool ProbarConexion()
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                return true;
            }
        }

        public static string ObtenerInformacionServidor()
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();

                return "Servidor: " + conexion.DataSource +
                       "\nBase de datos: " + conexion.Database +
                       "\nEstado: " + conexion.State;
            }
        }

        public static int EjecutarComando(
            string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddRange(parametros);
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        public static DataTable EjecutarConsulta(
            string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddRange(parametros);
                conexion.Open();

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    return tabla;
                }
            }
        }

        public static async Task<object> EjecutarEscalarAsync(
            string sql)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                await conexion.OpenAsync();
                return await comando.ExecuteScalarAsync();
            }
        }

        public static SqlParameter Parametro(
            string nombre, object valor)
        {
            return new SqlParameter(
                nombre, valor ?? DBNull.Value);
        }
    }
}

namespace SistemaVentasPOO.Repositorios
{
    public class ClienteRepositorio
    {
        public void Guardar(Cliente cliente)
        {
            string sql = @"INSERT INTO Clientes
                (Nombre, Telefono, Correo, Direccion)
                VALUES
                (@Nombre, @Telefono, @Correo, @Direccion)";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@Nombre", cliente.Nombre),
                ConexionBD.Parametro("@Telefono", cliente.Telefono),
                ConexionBD.Parametro("@Correo", cliente.Correo),
                ConexionBD.Parametro("@Direccion", cliente.Direccion));
        }

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> lista = new List<Cliente>();

            DataTable tabla = ConexionBD.EjecutarConsulta(
                @"SELECT IdCliente, Nombre, Telefono,
                Correo, Direccion FROM Clientes
                ORDER BY IdCliente");

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Cliente
                {
                    IdCliente = Convert.ToInt32(fila["IdCliente"]),
                    Nombre = fila["Nombre"].ToString(),
                    Telefono = fila["Telefono"].ToString(),
                    Correo = fila["Correo"].ToString(),
                    Direccion = fila["Direccion"].ToString()
                });
            }

            return lista;
        }

        public void Modificar(Cliente cliente)
        {
            string sql = @"UPDATE Clientes SET
                Nombre = @Nombre,
                Telefono = @Telefono,
                Correo = @Correo,
                Direccion = @Direccion
                WHERE IdCliente = @IdCliente";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdCliente", cliente.IdCliente),
                ConexionBD.Parametro("@Nombre", cliente.Nombre),
                ConexionBD.Parametro("@Telefono", cliente.Telefono),
                ConexionBD.Parametro("@Correo", cliente.Correo),
                ConexionBD.Parametro("@Direccion", cliente.Direccion));
        }

        public void Eliminar(int idCliente)
        {
            ConexionBD.EjecutarComando(
                "DELETE FROM Clientes WHERE IdCliente = @IdCliente",
                ConexionBD.Parametro("@IdCliente", idCliente));
        }
    }

    public class VehiculoRepositorio
    {
        public List<Vehiculo> ObtenerTodos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            DataTable tabla = ConexionBD.EjecutarConsulta(
                "SELECT * FROM Vehiculos");

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Vehiculo
                {
                    IdVehiculo = Convert.ToInt32(fila["IdVehiculo"]),
                    IdCliente = Convert.ToInt32(fila["IdCliente"]),
                    Marca = fila["Marca"].ToString(),
                    Modelo = fila["Modelo"].ToString(),
                    Anio = Convert.ToInt32(fila["Anio"]),
                    Placas = fila["Placas"].ToString(),
                    Color = fila["Color"].ToString()
                });
            }

            return lista;
        }

        public void Guardar(Vehiculo vehiculo)
        {
            string sql = @"INSERT INTO Vehiculos
                (IdCliente, Marca, Modelo, Anio, Placas, Color)
                VALUES
                (@IdCliente, @Marca, @Modelo, @Anio, @Placas, @Color)";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdCliente", vehiculo.IdCliente),
                ConexionBD.Parametro("@Marca", vehiculo.Marca),
                ConexionBD.Parametro("@Modelo", vehiculo.Modelo),
                ConexionBD.Parametro("@Anio", vehiculo.Anio),
                ConexionBD.Parametro("@Placas", vehiculo.Placas),
                ConexionBD.Parametro("@Color", vehiculo.Color));
        }

        public void Modificar(Vehiculo vehiculo)
        {
            string sql = @"UPDATE Vehiculos SET
                IdCliente = @IdCliente,
                Marca = @Marca,
                Modelo = @Modelo,
                Anio = @Anio,
                Placas = @Placas,
                Color = @Color
                WHERE IdVehiculo = @IdVehiculo";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdVehiculo", vehiculo.IdVehiculo),
                ConexionBD.Parametro("@IdCliente", vehiculo.IdCliente),
                ConexionBD.Parametro("@Marca", vehiculo.Marca),
                ConexionBD.Parametro("@Modelo", vehiculo.Modelo),
                ConexionBD.Parametro("@Anio", vehiculo.Anio),
                ConexionBD.Parametro("@Placas", vehiculo.Placas),
                ConexionBD.Parametro("@Color", vehiculo.Color));
        }

        public void Eliminar(int idVehiculo)
        {
            ConexionBD.EjecutarComando(
                "DELETE FROM Vehiculos WHERE IdVehiculo = @IdVehiculo",
                ConexionBD.Parametro("@IdVehiculo", idVehiculo));
        }
    }

    public class MecanicoRepositorio
    {
        public void Guardar(Mecanicos mecanico)
        {
            string sql = @"INSERT INTO Mecanicos
                (Nombre, Telefono, Especialidad, Correo)
                VALUES
                (@Nombre, @Telefono, @Especialidad, @Correo)";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@Nombre", mecanico.Nombre),
                ConexionBD.Parametro("@Telefono", mecanico.Telefono),
                ConexionBD.Parametro("@Especialidad", mecanico.Especialidad),
                ConexionBD.Parametro("@Correo", mecanico.Correo));
        }

        public List<Mecanicos> ObtenerTodos()
        {
            List<Mecanicos> lista = new List<Mecanicos>();

            DataTable tabla = ConexionBD.EjecutarConsulta(
                "SELECT * FROM Mecanicos ORDER BY IdMecanico");

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Mecanicos
                {
                    IdMecanico = Convert.ToInt32(fila["IdMecanico"]),
                    Nombre = fila["Nombre"].ToString(),
                    Telefono = fila["Telefono"].ToString(),
                    Especialidad = fila["Especialidad"].ToString(),
                    Correo = fila["Correo"].ToString()
                });
            }

            return lista;
        }

        public void Actualizar(Mecanicos mecanico)
        {
            string sql = @"UPDATE Mecanicos SET
                Nombre = @Nombre,
                Telefono = @Telefono,
                Especialidad = @Especialidad,
                Correo = @Correo
                WHERE IdMecanico = @IdMecanico";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdMecanico", mecanico.IdMecanico),
                ConexionBD.Parametro("@Nombre", mecanico.Nombre),
                ConexionBD.Parametro("@Telefono", mecanico.Telefono),
                ConexionBD.Parametro("@Especialidad", mecanico.Especialidad),
                ConexionBD.Parametro("@Correo", mecanico.Correo));
        }

        public void Eliminar(int id)
        {
            ConexionBD.EjecutarComando(
                "DELETE FROM Mecanicos WHERE IdMecanico = @Id",
                ConexionBD.Parametro("@Id", id));
        }
    }

    public class ProductoRepositorio
    {
        public void Guardar(Productos producto)
        {
            string sql = @"INSERT INTO Productos
                (Nombre, Descripcion, Categoria, Precio, Stock)
                VALUES
                (@Nombre, @Descripcion, @Categoria, @Precio, @Stock)";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@Nombre", producto.Nombre),
                ConexionBD.Parametro("@Descripcion", producto.Descripcion),
                ConexionBD.Parametro("@Categoria", producto.Categoria),
                ConexionBD.Parametro("@Precio", producto.Precio),
                ConexionBD.Parametro("@Stock", producto.Stock));
        }

        public List<Productos> ObtenerTodos()
        {
            List<Productos> lista = new List<Productos>();

            DataTable tabla = ConexionBD.EjecutarConsulta(
                "SELECT * FROM Productos ORDER BY IdProducto");

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Productos
                {
                    IdProducto = Convert.ToInt32(fila["IdProducto"]),
                    Nombre = fila["Nombre"].ToString(),
                    Descripcion = fila["Descripcion"].ToString(),
                    Categoria = fila["Categoria"].ToString(),
                    Precio = Convert.ToDecimal(fila["Precio"]),
                    Stock = Convert.ToInt32(fila["Stock"])
                });
            }

            return lista;
        }

        public void Actualizar(Productos producto)
        {
            string sql = @"UPDATE Productos SET
                Nombre = @Nombre,
                Descripcion = @Descripcion,
                Categoria = @Categoria,
                Precio = @Precio,
                Stock = @Stock
                WHERE IdProducto = @IdProducto";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdProducto", producto.IdProducto),
                ConexionBD.Parametro("@Nombre", producto.Nombre),
                ConexionBD.Parametro("@Descripcion", producto.Descripcion),
                ConexionBD.Parametro("@Categoria", producto.Categoria),
                ConexionBD.Parametro("@Precio", producto.Precio),
                ConexionBD.Parametro("@Stock", producto.Stock));
        }

        public void Eliminar(int id)
        {
            ConexionBD.EjecutarComando(
                "DELETE FROM Productos WHERE IdProducto = @Id",
                ConexionBD.Parametro("@Id", id));
        }
    }

    public class ReparacionRepositorio
    {
        public void Guardar(Reparaciones reparacion)
        {
            string sql = @"INSERT INTO Reparaciones
                (IdVehiculo, IdMecanico, Descripcion,
                FechaIngreso, Costo, Estado)
                VALUES
                (@IdVehiculo, @IdMecanico, @Descripcion,
                @FechaIngreso, @Costo, @Estado)";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdVehiculo", reparacion.IdVehiculo),
                ConexionBD.Parametro("@IdMecanico", reparacion.IdMecanico),
                ConexionBD.Parametro("@Descripcion", reparacion.Descripcion),
                ConexionBD.Parametro("@FechaIngreso", reparacion.FechaIngreso.Date),
                ConexionBD.Parametro("@Costo", reparacion.Costo),
                ConexionBD.Parametro("@Estado", reparacion.Estado));
        }

        public List<Reparaciones> ObtenerTodos()
        {
            List<Reparaciones> lista = new List<Reparaciones>();

            DataTable tabla = ConexionBD.EjecutarConsulta(
                "SELECT * FROM Reparaciones ORDER BY IdReparacion");

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Reparaciones
                {
                    IdReparacion = Convert.ToInt32(fila["IdReparacion"]),
                    IdVehiculo = Convert.ToInt32(fila["IdVehiculo"]),
                    IdMecanico = Convert.ToInt32(fila["IdMecanico"]),
                    Descripcion = fila["Descripcion"].ToString(),
                    FechaIngreso = Convert.ToDateTime(fila["FechaIngreso"]),
                    Costo = Convert.ToDecimal(fila["Costo"]),
                    Estado = fila["Estado"].ToString()
                });
            }

            return lista;
        }

        public void Actualizar(Reparaciones reparacion)
        {
            string sql = @"UPDATE Reparaciones SET
                IdVehiculo = @IdVehiculo,
                IdMecanico = @IdMecanico,
                Descripcion = @Descripcion,
                FechaIngreso = @FechaIngreso,
                Costo = @Costo,
                Estado = @Estado
                WHERE IdReparacion = @IdReparacion";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@IdReparacion", reparacion.IdReparacion),
                ConexionBD.Parametro("@IdVehiculo", reparacion.IdVehiculo),
                ConexionBD.Parametro("@IdMecanico", reparacion.IdMecanico),
                ConexionBD.Parametro("@Descripcion", reparacion.Descripcion),
                ConexionBD.Parametro("@FechaIngreso", reparacion.FechaIngreso.Date),
                ConexionBD.Parametro("@Costo", reparacion.Costo),
                ConexionBD.Parametro("@Estado", reparacion.Estado));
        }

        public void Eliminar(int id)
        {
            ConexionBD.EjecutarComando(
                "DELETE FROM Reparaciones WHERE IdReparacion = @Id",
                ConexionBD.Parametro("@Id", id));
        }
    }

    public class VentaRepositorio
    {
        public int Guardar(Ventas venta)
        {
            if (venta.Detalles.Count == 0)
            {
                throw new DatosInvalidosException(
                    "La venta no tiene productos.");
            }

            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (SqlTransaction transaccion =
                    conexion.BeginTransaction())
                {
                    try
                    {
                        string sqlVenta = @"INSERT INTO Ventas
                            (IdCliente, Fecha, Total)
                            OUTPUT INSERTED.IdVenta
                            VALUES (@IdCliente, @Fecha, @Total)";

                        int idVenta;

                        using (SqlCommand comando = new SqlCommand(
                            sqlVenta, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue(
                                "@IdCliente", venta.IdCliente);

                            comando.Parameters.AddWithValue(
                                "@Fecha", venta.Fecha);

                            comando.Parameters.AddWithValue(
                                "@Total", venta.Total);

                            idVenta = Convert.ToInt32(
                                comando.ExecuteScalar());
                        }

                        foreach (DetalleVenta detalle in venta.Detalles)
                        {
                            if (detalle.Cantidad <= 0)
                            {
                                throw new DatosInvalidosException(
                                    "Cantidad inválida.");
                            }

                            string sqlStock = @"UPDATE Productos
                                SET Stock = Stock - @Cantidad
                                WHERE IdProducto = @IdProducto
                                AND Stock >= @Cantidad
                                AND Precio = @Precio";

                            using (SqlCommand comando = new SqlCommand(
                                sqlStock, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@Cantidad", detalle.Cantidad);

                                comando.Parameters.AddWithValue(
                                    "@IdProducto", detalle.IdProducto);

                                comando.Parameters.AddWithValue(
                                    "@Precio", detalle.PrecioUnitario);

                                int filas = comando.ExecuteNonQuery();

                                if (filas == 0)
                                {
                                    throw new StockInsuficienteException(
                                        "Stock insuficiente o precio actualizado: " +
                                        detalle.NombreProducto);
                                }
                            }

                            string sqlDetalle = @"INSERT INTO DetalleVenta
                                (IdVenta, IdProducto, Cantidad, PrecioUnitario)
                                VALUES
                                (@IdVenta, @IdProducto, @Cantidad, @Precio)";

                            using (SqlCommand comando = new SqlCommand(
                                sqlDetalle, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@IdVenta", idVenta);

                                comando.Parameters.AddWithValue(
                                    "@IdProducto", detalle.IdProducto);

                                comando.Parameters.AddWithValue(
                                    "@Cantidad", detalle.Cantidad);

                                comando.Parameters.AddWithValue(
                                    "@Precio", detalle.PrecioUnitario);

                                comando.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();

                        return idVenta;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }

    public class UsuarioRepositorio
    {
        public void Guardar(Usuarios usuario)
        {
            string sql = @"INSERT INTO Usuarios
                (Nombre, Usuario, Contrasena, Rol, Activo)
                VALUES
                (@Nombre, @Usuario, @Contrasena, @Rol, @Activo)";

            ConexionBD.EjecutarComando(sql,
                ConexionBD.Parametro("@Nombre", usuario.Nombre),
                ConexionBD.Parametro("@Usuario", usuario.Usuario),
                ConexionBD.Parametro("@Contrasena",
                    Seguridad.Encriptar(usuario.Contrasena)),
                ConexionBD.Parametro("@Rol", usuario.Rol),
                ConexionBD.Parametro("@Activo", usuario.Activo));
        }

        public List<Usuarios> ObtenerTodos()
        {
            List<Usuarios> lista = new List<Usuarios>();

            DataTable tabla = ConexionBD.EjecutarConsulta(
                @"SELECT IdUsuario, Nombre, Usuario,
                Rol, Activo FROM Usuarios");

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Usuarios
                {
                    IdUsuario = Convert.ToInt32(fila["IdUsuario"]),
                    Nombre = fila["Nombre"].ToString(),
                    Usuario = fila["Usuario"].ToString(),
                    Rol = fila["Rol"].ToString(),
                    Activo = Convert.ToBoolean(fila["Activo"])
                });
            }

            return lista;
        }

        public void Actualizar(Usuarios usuario)
        {
            string sql = @"UPDATE Usuarios SET
                Nombre = @Nombre,
                Usuario = @Usuario,
                Rol = @Rol,
                Activo = @Activo";

            List<SqlParameter> parametros =
                new List<SqlParameter>
                {
                    ConexionBD.Parametro("@IdUsuario", usuario.IdUsuario),
                    ConexionBD.Parametro("@Nombre", usuario.Nombre),
                    ConexionBD.Parametro("@Usuario", usuario.Usuario),
                    ConexionBD.Parametro("@Rol", usuario.Rol),
                    ConexionBD.Parametro("@Activo", usuario.Activo)
                };

            if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
            {
                sql += ", Contrasena = @Contrasena";

                parametros.Add(
                    ConexionBD.Parametro("@Contrasena",
                        Seguridad.Encriptar(usuario.Contrasena)));
            }

            sql += " WHERE IdUsuario = @IdUsuario";

            ConexionBD.EjecutarComando(
                sql, parametros.ToArray());
        }

        public void Eliminar(int id)
        {
            ConexionBD.EjecutarComando(
                @"UPDATE Usuarios SET Activo = 0
                WHERE IdUsuario = @IdUsuario",
                ConexionBD.Parametro("@IdUsuario", id));
        }

        public Usuarios IniciarSesion(
            string usuario, string contrasena)
        {
            string sql = @"SELECT * FROM Usuarios
                WHERE Usuario = @Usuario AND Activo = 1";

            DataTable tabla = ConexionBD.EjecutarConsulta(
                sql,
                ConexionBD.Parametro("@Usuario", usuario));

            if (tabla.Rows.Count == 0)
                return null;

            DataRow fila = tabla.Rows[0];

            string hash = fila["Contrasena"].ToString();

            if (!Seguridad.Verificar(contrasena, hash))
                return null;

            return new Usuarios
            {
                IdUsuario = Convert.ToInt32(fila["IdUsuario"]),
                Nombre = fila["Nombre"].ToString(),
                Usuario = fila["Usuario"].ToString(),
                Rol = fila["Rol"].ToString(),
                Activo = true
            };
        }
    }

    public class HistorialVentaRepositorio
    {
        public DataTable ObtenerVentas(string buscar)
        {
            string sql = @"
                SELECT V.IdVenta,
                       C.Nombre AS Cliente,
                       V.Fecha,
                       V.Total,
                       V.Estado
                FROM Ventas V
                INNER JOIN Clientes C
                ON V.IdCliente = C.IdCliente
                WHERE C.Nombre LIKE @Buscar
                ORDER BY V.Fecha DESC";

            return ConexionBD.EjecutarConsulta(
                sql,
                ConexionBD.Parametro("@Buscar", "%" + buscar + "%"));
        }

        public DataTable ObtenerDetalles(int idVenta)
        {
            string sql = @"
                SELECT P.Nombre AS Producto,
                       D.Cantidad,
                       D.PrecioUnitario,
                       D.Subtotal
                FROM DetalleVenta D
                INNER JOIN Productos P
                ON D.IdProducto = P.IdProducto
                WHERE D.IdVenta = @IdVenta";

            return ConexionBD.EjecutarConsulta(
                sql,
                ConexionBD.Parametro("@IdVenta", idVenta));
        }

        public void CancelarVenta(int idVenta)
        {
            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (SqlTransaction transaccion =
                    conexion.BeginTransaction())
                {
                    try
                    {
                        string actualizar = @"
                            UPDATE Ventas
                            SET Estado = 'Cancelada'
                            WHERE IdVenta = @IdVenta
                            AND Estado = 'Realizada'";

                        using (SqlCommand comando = new SqlCommand(
                            actualizar, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue(
                                "@IdVenta", idVenta);

                            if (comando.ExecuteNonQuery() == 0)
                            {
                                throw new Exception(
                                    "La venta no existe o ya fue cancelada.");
                            }
                        }

                        string devolverStock = @"
                            UPDATE P
                            SET P.Stock = P.Stock + D.Cantidad
                            FROM Productos P
                            INNER JOIN
                            (
                                SELECT IdProducto,
                                       SUM(Cantidad) AS Cantidad
                                FROM DetalleVenta
                                WHERE IdVenta = @IdVenta
                                GROUP BY IdProducto
                            ) D
                            ON P.IdProducto = D.IdProducto";

                        using (SqlCommand comandoStock = new SqlCommand(
                            devolverStock, conexion, transaccion))
                        {
                            comandoStock.Parameters.AddWithValue(
                                "@IdVenta", idVenta);

                            comandoStock.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }

    public class ReporteRepositorio
    {
        public DataTable ObtenerReporte(
            string tipo, DateTime inicio, DateTime fin)
        {
            string consulta;

            switch (tipo)
            {
                case "Ventas":

                    consulta = @"
                        SELECT V.IdVenta,
                               C.Nombre AS Cliente,
                               V.Fecha,
                               V.Total
                        FROM Ventas V
                        INNER JOIN Clientes C
                        ON V.IdCliente = C.IdCliente
                        WHERE V.Fecha >= @Inicio
                        AND V.Fecha < @Fin
                        AND V.Estado = 'Realizada'
                        ORDER BY V.Fecha DESC";

                    break;

                case "Reparaciones":

                    consulta = @"
                        SELECT R.IdReparacion,
                               V.Placas,
                               M.Nombre AS Mecanico,
                               R.Descripcion,
                               R.FechaIngreso,
                               R.Costo,
                               R.Estado
                        FROM Reparaciones R
                        INNER JOIN Vehiculos V
                        ON R.IdVehiculo = V.IdVehiculo
                        INNER JOIN Mecanicos M
                        ON R.IdMecanico = M.IdMecanico
                        WHERE R.FechaIngreso >= @Inicio
                        AND R.FechaIngreso < @Fin
                        ORDER BY R.FechaIngreso DESC";

                    break;

                case "Inventario":

                    consulta = @"
                        SELECT IdProducto,
                               Nombre,
                               Categoria,
                               Precio,
                               Stock,
                               Precio * Stock AS ValorInventario
                        FROM Productos
                        ORDER BY Nombre";

                    break;

                case "Clientes":

                    consulta = @"
                        SELECT IdCliente,
                               Nombre,
                               Telefono,
                               Correo,
                               Direccion
                        FROM Clientes
                        ORDER BY Nombre";

                    break;

                default:

                    throw new Exception(
                        "Selecciona un reporte válido.");
            }

            return ConexionBD.EjecutarConsulta(
                consulta,
                new SqlParameter("@Inicio", SqlDbType.DateTime)
                {
                    Value = inicio.Date
                },
                new SqlParameter("@Fin", SqlDbType.DateTime)
                {
                    Value = fin.Date.AddDays(1)
                });
        }
    }

    public class ResumenRepositorio
    {
        private async Task<int> ConsultarEntero(string consulta)
        {
            object resultado =
                await ConexionBD.EjecutarEscalarAsync(consulta);

            return Convert.ToInt32(resultado);
        }

        private async Task<decimal> ConsultarDecimal(
            string consulta)
        {
            object resultado =
                await ConexionBD.EjecutarEscalarAsync(consulta);

            return Convert.ToDecimal(resultado);
        }

        public async Task<ResumenTaller> ObtenerResumenAsync()
        {
            Task<int> clientes = ConsultarEntero(
                "SELECT COUNT(*) FROM Clientes");

            Task<int> vehiculos = ConsultarEntero(
                "SELECT COUNT(*) FROM Vehiculos");

            Task<int> mecanicos = ConsultarEntero(
                "SELECT COUNT(*) FROM Mecanicos");

            Task<int> productos = ConsultarEntero(
                "SELECT COUNT(*) FROM Productos");

            Task<int> reparaciones = ConsultarEntero(
                "SELECT COUNT(*) FROM Reparaciones " +
                "WHERE Estado = 'Pendiente'");

            Task<int> ventas = ConsultarEntero(
                "SELECT COUNT(*) FROM Ventas " +
                "WHERE Estado = 'Realizada'");

            Task<decimal> ingresos = ConsultarDecimal(
                "SELECT ISNULL(SUM(Total), 0) FROM Ventas " +
                "WHERE Estado = 'Realizada'");

            Task<int> stockBajo = ConsultarEntero(
                "SELECT COUNT(*) FROM Productos WHERE Stock <= 5");

            await Task.WhenAll(
                clientes,
                vehiculos,
                mecanicos,
                productos,
                reparaciones,
                ventas,
                ingresos,
                stockBajo);

            return new ResumenTaller
            {
                TotalClientes = await clientes,
                TotalVehiculos = await vehiculos,
                TotalMecanicos = await mecanicos,
                TotalProductos = await productos,
                ReparacionesPendientes = await reparaciones,
                TotalVentas = await ventas,
                IngresosTotales = await ingresos,
                ProductosStockBajo = await stockBajo
            };
        }
    }
}