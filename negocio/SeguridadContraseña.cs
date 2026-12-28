using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace negocio
{
    internal class SeguridadContraseña
    {
        public static string GenerarHash(string password)
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            int iteraciones = 600000;

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iteraciones, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return iteraciones + ":" +
                       Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }
        public static bool VerificarContraseña(string password, string hashGuardado)
        {
            if (string.IsNullOrEmpty(password) ||
        string.IsNullOrEmpty(hashGuardado))
            {
                return false;
            }

            string[] partes = hashGuardado.Split(':');

            if (partes.Length != 3)
            {
                return false;
            }

            if (!int.TryParse(partes[0], out int iteraciones) ||
                iteraciones < 600000 || iteraciones > 2000000)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(partes[1]);
                byte[] hashOriginal = Convert.FromBase64String(partes[2]);

                if (salt.Length != 16 || hashOriginal.Length != 32)
                {
                    return false;
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, iteraciones, HashAlgorithmName.SHA256))
                {
                    byte[] hashNuevo = pbkdf2.GetBytes(32);

                    int diferencia = 0;

                    for (int i = 0; i < hashOriginal.Length; i++)
                    {
                        diferencia |= hashOriginal[i] ^ hashNuevo[i];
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
