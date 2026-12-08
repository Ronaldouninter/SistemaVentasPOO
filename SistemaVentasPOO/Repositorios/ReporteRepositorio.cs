using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;

namespace SistemaVentasPOO.Repositorios
{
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

            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.Add(
                        "@Inicio", SqlDbType.DateTime)
                        .Value = inicio.Date;

                    comando.Parameters.Add(
                        "@Fin", SqlDbType.DateTime)
                        .Value = fin.Date.AddDays(1);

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
        }
    }
}