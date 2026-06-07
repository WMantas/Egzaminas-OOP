using System;
using System.Collections.Generic;
using System.Text;

namespace Egzamins_OOP_C_
{

    public class PasswordGenerator
    {
        private static readonly Random _random = new Random();
        private const string CHAR_POOL = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public string GenerateRandomPassword()
        {
            // [4-6) means inclusive of 4, exclusive of 6 -> so length is either 4 or 5
            int length = _random.Next(4, 6);
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                sb.Append(ALPHABET[_random.Next(ALPHABET.Length)]);
            }

            return sb.ToString();
        }
    }
}