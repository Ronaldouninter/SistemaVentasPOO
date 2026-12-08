using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO.Repositorios
{
    public class UsuarioRepositorio
    {
        public void Guardar(Usuarios usuario)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"INSERT INTO Usuarios
                    (Nombre, Usuario, Contrasena, Rol, Activo)
                    VALUES
                    (@Nombre, @Usuario, @Contrasena, @Rol, @Activo)";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@Nombre", usuario.Nombre);

                    comando.Parameters.AddWithValue(
                        "@Usuario", usuario.Usuario);

                    comando.Parameters.AddWithValue(
                        "@Contrasena",
                        Seguridad.Encriptar(usuario.Contrasena));

                    comando.Parameters.AddWithValue(
                        "@Rol", usuario.Rol);

                    comando.Parameters.AddWithValue(
                        "@Activo", usuario.Activo);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Usuarios> ObtenerTodos()
        {
            List<Usuarios> lista = new List<Usuarios>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"SELECT IdUsuario, Nombre,
                    Usuario, Rol, Activo FROM Usuarios";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new Usuarios
                        {
                            IdUsuario = Convert.ToInt32(lector["IdUsuario"]),
                            Nombre = lector["Nombre"].ToString(),
                            Usuario = lector["Usuario"].ToString(),
                            Rol = lector["Rol"].ToString(),
                            Activo = Convert.ToBoolean(lector["Activo"])
                        });
                    }
                }
            }

            return lista;
        }

        public void Actualizar(Usuarios usuario)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"UPDATE Usuarios SET
                    Nombre = @Nombre,
                    Usuario = @Usuario,
                    Rol = @Rol,
                    Activo = @Activo";

                if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                {
                    sql += ", Contrasena = @Contrasena";
                }

                sql += " WHERE IdUsuario = @IdUsuario";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@IdUsuario", usuario.IdUsuario);

                    comando.Parameters.AddWithValue(
                        "@Nombre", usuario.Nombre);

                    comando.Parameters.AddWithValue(
                        "@Usuario", usuario.Usuario);

                    comando.Parameters.AddWithValue(
                        "@Rol", usuario.Rol);

                    comando.Parameters.AddWithValue(
                        "@Activo", usuario.Activo);

                    if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                    {
                        comando.Parameters.AddWithValue(
                            "@Contrasena",
                            Seguridad.Encriptar(usuario.Contrasena));
                    }

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"UPDATE Usuarios SET Activo = 0
                    WHERE IdUsuario = @IdUsuario";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@IdUsuario", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public Usuarios IniciarSesion(
            string usuario, string contrasena)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"SELECT * FROM Usuarios
                    WHERE Usuario = @Usuario AND Activo = 1";

                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Usuario", usuario);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            string hash = lector["Contrasena"].ToString();

                            if (Seguridad.Verificar(contrasena, hash))
                            {
                                return new Usuarios
                                {
                                    IdUsuario = Convert.ToInt32(
                                        lector["IdUsuario"]),

                                    Nombre = lector["Nombre"].ToString(),
                                    Usuario = lector["Usuario"].ToString(),
                                    Rol = lector["Rol"].ToString(),
                                    Activo = true
                                };
                            }
                        }
                    }
                }
            }

            return null;
        }
    }
}