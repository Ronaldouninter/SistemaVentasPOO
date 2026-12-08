using System;
using System.Security.Cryptography;

namespace SistemaVentasPOO.Utilidades
{
    public static class Seguridad
    {
        public static string Encriptar(string contrasena)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                contrasena, salt, 600000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }

        public static bool Verificar(
            string contrasena, string almacenada)
        {
            try
            {
                string[] partes = almacenada.Split(':');

                if (partes.Length != 2)
                    return false;

                byte[] salt = Convert.FromBase64String(partes[0]);
                byte[] original = Convert.FromBase64String(partes[1]);

                if (salt.Length != 16 || original.Length != 32)
                    return false;

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    contrasena, salt, 600000, HashAlgorithmName.SHA256))
                {
                    byte[] nuevo = pbkdf2.GetBytes(32);

                    int diferencia = 0;

                    for (int i = 0; i < original.Length; i++)
                    {
                        diferencia |= original[i] ^ nuevo[i];
                    }

                    return diferencia == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}