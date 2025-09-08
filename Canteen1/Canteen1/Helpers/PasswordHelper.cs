using System.Text;
using System.Security.Cryptography;

namespace Canteen1.Helpers
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Hashes a plain text password using SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2")); // hex format
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Verifies a password by comparing hash values
        /// </summary>
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(enteredPassword) || string.IsNullOrEmpty(storedHash))
                return false;

            string enteredHash = HashPassword(enteredPassword);
            return storedHash == enteredHash;
        }
    }
}
