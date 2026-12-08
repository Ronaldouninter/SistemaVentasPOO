using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;

namespace SistemaVentasPOO.Repositorios
{
    public class ReparacionRepositorio
    {
        public void Guardar(Reparaciones reparacion)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"INSERT INTO Reparaciones
                    (IdVehiculo, IdMecanico, Descripcion,
                    FechaIngreso, Costo, Estado)
                    VALUES
                    (@IdVehiculo, @IdMecanico, @Descripcion,
                    @FechaIngreso, @Costo, @Estado)";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    AgregarParametros(comando, reparacion);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Reparaciones> ObtenerTodos()
        {
            List<Reparaciones> lista = new List<Reparaciones>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT * FROM Reparaciones ORDER BY IdReparacion";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new Reparaciones
                        {
                            IdReparacion = Convert.ToInt32(lector["IdReparacion"]),
                            IdVehiculo = Convert.ToInt32(lector["IdVehiculo"]),
                            IdMecanico = Convert.ToInt32(lector["IdMecanico"]),
                            Descripcion = lector["Descripcion"].ToString(),
                            FechaIngreso = Convert.ToDateTime(lector["FechaIngreso"]),
                            Costo = Convert.ToDecimal(lector["Costo"]),
                            Estado = lector["Estado"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public void Actualizar(Reparaciones reparacion)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"UPDATE Reparaciones SET
                    IdVehiculo = @IdVehiculo,
                    IdMecanico = @IdMecanico,
                    Descripcion = @Descripcion,
                    FechaIngreso = @FechaIngreso,
                    Costo = @Costo,
                    Estado = @Estado
                    WHERE IdReparacion = @IdReparacion";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    AgregarParametros(comando, reparacion);

                    comando.Parameters.AddWithValue(
                        "@IdReparacion", reparacion.IdReparacion);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"DELETE FROM Reparaciones
                               WHERE IdReparacion = @Id";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        private void AgregarParametros(
            SqlCommand comando, Reparaciones reparacion)
        {
            comando.Parameters.AddWithValue(
                "@IdVehiculo", reparacion.IdVehiculo);

            comando.Parameters.AddWithValue(
                "@IdMecanico", reparacion.IdMecanico);

            comando.Parameters.AddWithValue(
                "@Descripcion", reparacion.Descripcion);

            comando.Parameters.AddWithValue(
                "@FechaIngreso", reparacion.FechaIngreso.Date);

            comando.Parameters.AddWithValue(
                "@Costo", reparacion.Costo);

            comando.Parameters.AddWithValue(
                "@Estado", reparacion.Estado);
        }
    }
}