using System;
using System.Threading;

namespace Egzamins_OOP_C_
{
    public class CombinationGenerator
    {
        private const string CHAR_POOL = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private readonly HashValidator _validator = new HashValidator();

        // This is the main method called by a thread.
        // It accepts a specific list of starting letters assigned to this thread.
        public string DiscoverPassword(char[] assignedStartingChars, string targetHash, CancellationToken token)
        {
            // Convert pool to array for easy loop access
            char[] pool = CHAR_POOL.ToCharArray();

            // --- LENGTH 1 ---
            foreach (char c1 in assignedStartingChars)
            {
                if (token.IsCancellationRequested) return null;
                string guess = c1.ToString();
                if (_validator.IsMatch(guess, targetHash)) return guess;
            }

            // --- LENGTH 2 ---
            foreach (char c1 in assignedStartingChars)
            {
                foreach (char c2 in pool)
                {
                    if (token.IsCancellationRequested) return null;
                    string guess = $"{c1}{c2}";
                    if (_validator.IsMatch(guess, targetHash)) return guess;
                }
            }

            // --- LENGTH 3 ---
            foreach (char c1 in assignedStartingChars)
            {
                foreach (char c2 in pool)
                {
                    foreach (char c3 in pool)
                    {
                        if (token.IsCancellationRequested) return null;
                        string guess = $"{c1}{c2}{c3}";
                        if (_validator.IsMatch(guess, targetHash)) return guess;
                    }
                }
            }

            // --- LENGTH 4 ---
            foreach (char c1 in assignedStartingChars)
            {
                foreach (char c2 in pool)
                {
                    foreach (char c3 in pool)
                    {
                        foreach (char c4 in pool)
                        {
                            if (token.IsCancellationRequested) return null;
                            string guess = $"{c1}{c2}{c3}{c4}";
                            if (_validator.IsMatch(guess, targetHash)) return guess;
                        }
                    }
                }
            }

            // --- LENGTH 5 ---
            foreach (char c1 in assignedStartingChars)
            {
                foreach (char c2 in pool)
                {
                    foreach (char c3 in pool)
                    {
                        foreach (char c4 in pool)
                        {
                            foreach (char c5 in pool)
                            {
                                if (token.IsCancellationRequested) return null;
                                string guess = $"{c1}{c2}{c3}{c4}{c5}";
                                if (_validator.IsMatch(guess, targetHash)) return guess;
                            }
                        }
                    }
                }
            }

            // --- LENGTH 6 ---
            foreach (char c1 in assignedStartingChars)
            {
                foreach (char c2 in pool)
                {
                    foreach (char c3 in pool)
                    {
                        foreach (char c4 in pool)
                        {
                            foreach (char c5 in pool)
                            {
                                foreach (char c6 in pool)
                                {
                                    if (token.IsCancellationRequested) return null;
                                    string guess = $"{c1}{c2}{c3}{c4}{c5}{c6}";
                                    if (_validator.IsMatch(guess, targetHash)) return guess;
                                }
                            }
                        }
                    }
                }
            }

            return null; // Target password wasn't found in this specific thread's chunk
        }
    }
}