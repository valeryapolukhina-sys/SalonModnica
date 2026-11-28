using System;
using System.Security.Cryptography;
using System.Text;

namespace SalonModnica
{
    public static class SecurityHelper
    {
        // Генерация случайной "соли" (добавки к паролю)
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        // Хэширование пароля (SHA-256)
        public static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                // Склеиваем пароль и соль, чтобы усложнить взлом
                byte[] bytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}