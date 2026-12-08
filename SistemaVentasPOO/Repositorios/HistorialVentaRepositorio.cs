using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;

namespace SistemaVentasPOO.Repositorios
{
    public class HistorialVentaRepositorio
    {
        public DataTable ObtenerVentas(string buscar)
        {
            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                string consulta = @"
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

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue(
                    "@Buscar", "%" + buscar + "%");

                SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando);

                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                return tabla;
            }
        }

        public DataTable ObtenerDetalles(int idVenta)
        {
            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT P.Nombre AS Producto,
                           D.Cantidad,
                           D.PrecioUnitario,
                           D.Subtotal
                    FROM DetalleVenta D
                    INNER JOIN Productos P
                    ON D.IdProducto = P.IdProducto
                    WHERE D.IdVenta = @IdVenta";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue(
                    "@IdVenta", idVenta);

                SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando);

                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                return tabla;
            }
        }

        public void CancelarVenta(int idVenta)
        {
            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                SqlTransaction transaccion =
                    conexion.BeginTransaction();

                try
                {
                    string actualizar = @"
                        UPDATE Ventas
                        SET Estado = 'Cancelada'
                        WHERE IdVenta = @IdVenta
                        AND Estado = 'Realizada'";

                    SqlCommand comando =
                        new SqlCommand(
                            actualizar,
                            conexion,
                            transaccion);

                    comando.Parameters.AddWithValue(
                        "@IdVenta", idVenta);

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        throw new Exception(
                            "La venta no existe o ya fue cancelada.");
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

                    SqlCommand comandoStock =
                        new SqlCommand(
                            devolverStock,
                            conexion,
                            transaccion);

                    comandoStock.Parameters.AddWithValue(
                        "@IdVenta", idVenta);

                    comandoStock.ExecuteNonQuery();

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