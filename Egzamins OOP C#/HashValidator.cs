using System;

namespace Egzamins_OOP_C_
{
    public class HashValidator
    {
        public bool IsMatch(string plainTextGuess, string targetHash)
        {

            string guessHash = PasswordHasher.HashPassword(plainTextGuess);

            return string.Equals(guessHash, targetHash, StringComparison.Ordinal);
        }
    }
}