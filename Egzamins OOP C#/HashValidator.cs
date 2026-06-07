using System;
using System.Collections.Generic;
using System.Text;


namespace Egzamins_OOP_C_
{
    public class HashValidator
    {
        // The validator uses our shared Hasher class to generate a comparison string
        private readonly PasswordHasher _hasher = new PasswordHasher();

        public bool IsMatch(string plainTextGuess, string targetHash)
        {
            // 1. Hash the current brute-force guess
            string guessHash = _hasher.HashPassword(plainTextGuess);

            // 2. Compare it to the generated target hash
            // (Ordinal comparison ensures a fast, exact, case-sensitive character match)
            return string.Equals(guessHash, targetHash, StringComparison.Ordinal);
        }
    }
}