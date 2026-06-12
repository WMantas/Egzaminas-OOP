using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Egzamins_OOP_C_
{

    public class PasswordHasher
    {
        // Constant static salt defined in the application
        private const string STATIC_SALT = "ExamSalt2026!";

        public static string HashPassword(string password)
        {
            string saltedText = password + STATIC_SALT;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedText));
                return Convert.ToHexString(hashBytes).ToLower(); // Returns clean hex string
            }
        }
    }
}
