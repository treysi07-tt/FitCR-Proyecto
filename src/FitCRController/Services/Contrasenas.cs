using System;
using System.Security.Cryptography;

namespace FitCR.Services
{

    /// <summary>
    /// Se encarga de generar y verificar los hashes
    /// de las contraseñas de los usuarios.
    /// </summary>
    public class Contrasenas
    {
        private const int Iteraciones = 600000;
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;

        /// <summary>
        /// Genera un hash de la contraseña utilizando una sal aleatoria.
        /// </summary>
        /// <param name="contrasena">Contraseña ingresada por el usuario.</param>
        /// <returns>Sal y hash codificados en Base64.</returns>
        public string GenerarHash(string contrasena)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                sal,
                Iteraciones,
                HashAlgorithmName.SHA256,
                TamanoHash
            );

            string salTexto = Convert.ToBase64String(sal);
            string hashTexto = Convert.ToBase64String(hash);
            return salTexto + ":" + hashTexto;
        }

        /// <summary>
        /// Comprueba si la contraseña ingresada coincide con la almacenada.
        /// </summary>
        /// <param name="contrasena">Contraseña ingresada.</param>
        /// <param name="contrasenaGuardada">Sal y hash almacenados.</param>
        /// <returns>Verdadero si la contraseña es correcta.</returns>
        public bool VerificarContrasena(
            string contrasena,
            string contrasenaGuardada)
        {

            if (string.IsNullOrEmpty(contrasenaGuardada))
            {
                return false;
            }

            string[] partes = contrasenaGuardada.Split(':');

            if (partes.Length != 2)
            {
                return false;
            }

            try
            {
                byte[] sal = Convert.FromBase64String(partes[0]);
                byte[] hashGuardado = Convert.FromBase64String(partes[1]);

                if (sal.Length != TamanoSal ||
                    hashGuardado.Length != TamanoHash)
                {
                    return false;
                }

                byte[] hashIngresado = Rfc2898DeriveBytes.Pbkdf2(
                    contrasena,
                    sal,
                    Iteraciones,
                    HashAlgorithmName.SHA256,
                    TamanoHash
                );

                return CryptographicOperations.FixedTimeEquals(
                    hashIngresado,
                    hashGuardado
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}

