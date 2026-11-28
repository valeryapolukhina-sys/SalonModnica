using System;
using System.Security.Cryptography;

namespace SalonModnica
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;

        public static string HashPassword(string password, out string saltBase64)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(KeySize);
                saltBase64 = Convert.ToBase64String(salt);
                return Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string password, string storedHashBase64, string storedSaltBase64)
        {
            try
            {
                byte[] salt = Convert.FromBase64String(storedSaltBase64);
                byte[] expectedHash = Convert.FromBase64String(storedHashBase64);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
                {
                    byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                    for (int i = 0; i < actualHash.Length; i++)
                    {
                        if (actualHash[i] != expectedHash[i]) return false;
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}