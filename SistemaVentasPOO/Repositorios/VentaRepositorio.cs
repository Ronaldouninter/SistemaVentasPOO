using System;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Repositorios
{
    public class VentaRepositorio
    {
        public int Guardar(Ventas venta)
        {
            if (venta.Detalles.Count == 0)
                throw new DatosInvalidosException("La venta no tiene productos.");

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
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
                                throw new DatosInvalidosException("Cantidad inválida.");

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
                                    throw new StockInsuficienteException("Stock insuficiente o precio actualizado: "+ detalle.NombreProducto);
                                    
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
}