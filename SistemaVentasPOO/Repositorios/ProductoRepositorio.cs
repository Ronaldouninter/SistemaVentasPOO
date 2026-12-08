using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;

namespace SistemaVentasPOO.Repositorios
{
    public class ProductoRepositorio
    {
        public void Guardar(Productos producto)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"INSERT INTO Productos
                    (Nombre, Descripcion, Categoria, Precio, Stock)
                    VALUES
                    (@Nombre, @Descripcion, @Categoria, @Precio, @Stock)";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    AgregarParametros(comando, producto);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Productos> ObtenerTodos()
        {
            List<Productos> lista = new List<Productos>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT * FROM Productos ORDER BY IdProducto";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new Productos
                        {
                            IdProducto = Convert.ToInt32(lector["IdProducto"]),
                            Nombre = lector["Nombre"].ToString(),
                            Descripcion = lector["Descripcion"].ToString(),
                            Categoria = lector["Categoria"].ToString(),
                            Precio = Convert.ToDecimal(lector["Precio"]),
                            Stock = Convert.ToInt32(lector["Stock"])
                        });
                    }
                }
            }

            return lista;
        }

        public void Actualizar(Productos producto)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"UPDATE Productos SET
                    Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    Categoria = @Categoria,
                    Precio = @Precio,
                    Stock = @Stock
                    WHERE IdProducto = @IdProducto";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    AgregarParametros(comando, producto);

                    comando.Parameters.AddWithValue(
                        "@IdProducto", producto.IdProducto);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = "DELETE FROM Productos WHERE IdProducto = @Id";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        private void AgregarParametros(
            SqlCommand comando, Productos producto)
        {
            comando.Parameters.AddWithValue(
                "@Nombre", producto.Nombre);

            comando.Parameters.AddWithValue(
                "@Descripcion", producto.Descripcion);

            comando.Parameters.AddWithValue(
                "@Categoria", producto.Categoria);

            comando.Parameters.AddWithValue(
                "@Precio", producto.Precio);

            comando.Parameters.AddWithValue(
                "@Stock", producto.Stock);
        }
    }
}