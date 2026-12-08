using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;

namespace SistemaVentasPOO.Repositorios
{
    public class MecanicoRepositorio
    {
        public void Guardar(Mecanicos mecanico)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string consulta = @"INSERT INTO Mecanicos
                    (Nombre, Telefono, Especialidad, Correo)
                    VALUES
                    (@Nombre, @Telefono, @Especialidad, @Correo)";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", mecanico.Nombre);
                    comando.Parameters.AddWithValue("@Telefono", mecanico.Telefono);
                    comando.Parameters.AddWithValue("@Especialidad", mecanico.Especialidad);
                    comando.Parameters.AddWithValue("@Correo", mecanico.Correo);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Mecanicos> ObtenerTodos()
        {
            List<Mecanicos> mecanicos = new List<Mecanicos>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string consulta = "SELECT * FROM Mecanicos ORDER BY IdMecanico";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        mecanicos.Add(new Mecanicos
                        {
                            IdMecanico = Convert.ToInt32(lector["IdMecanico"]),
                            Nombre = lector["Nombre"].ToString(),
                            Telefono = lector["Telefono"].ToString(),
                            Especialidad = lector["Especialidad"].ToString(),
                            Correo = lector["Correo"].ToString()
                        });
                    }
                }
            }

            return mecanicos;
        }

        public void Actualizar(Mecanicos mecanico)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string consulta = @"UPDATE Mecanicos SET
                    Nombre = @Nombre,
                    Telefono = @Telefono,
                    Especialidad = @Especialidad,
                    Correo = @Correo
                    WHERE IdMecanico = @IdMecanico";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@IdMecanico", mecanico.IdMecanico);
                    comando.Parameters.AddWithValue("@Nombre", mecanico.Nombre);
                    comando.Parameters.AddWithValue("@Telefono", mecanico.Telefono);
                    comando.Parameters.AddWithValue("@Especialidad", mecanico.Especialidad);
                    comando.Parameters.AddWithValue("@Correo", mecanico.Correo);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string consulta = "DELETE FROM Mecanicos WHERE IdMecanico = @Id";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}