using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Egzamins_OOP_C_
{
    public class BruteForceEngine
    {
        private const string CHAR_POOL = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private readonly CombinationGenerator _generator = new CombinationGenerator();

        // 1. SINGLE THREAD RUN
        public string RunSingleThread(string targetHash, CancellationToken token, out TimeSpan elapsed)
        {
            Stopwatch sw = Stopwatch.StartNew();

            // Single thread processes the entire character pool sequentially
            char[] allChars = CHAR_POOL.ToCharArray();
            string result = _generator.DiscoverPassword(allChars, targetHash, token);

            sw.Stop();
            elapsed = sw.Elapsed;
            return result;
        }

        // 2. MULTI-THREAD RUN
        public async Task<(string password, TimeSpan elapsed)> RunMultiThreadAsync(string targetHash, CancellationTokenSource cts)
        {
            Stopwatch sw = Stopwatch.StartNew();

            // Requirement 4e: Maximum of (CPU cores - 1)
            int threadCount = Environment.ProcessorCount - 1;
            if (threadCount < 1) threadCount = 1;

            // Simple distribution: Assign specific letters to specific threads
            // Initialize an array of lists (one list of characters per thread)
            List<char>[] threadAssignments = new List<char>[threadCount];
            for (int i = 0; i < threadCount; i++)
            {
                threadAssignments[i] = new List<char>();
            }

            // Distribute characters from the pool evenly among the threads
            for (int i = 0; i < CHAR_POOL.Length; i++)
            {
                int targetThreadIndex = i % threadCount; // Cycle through thread indexes (0, 1, 2...)
                threadAssignments[targetThreadIndex].Add(CHAR_POOL[i]);
            }

            // Create and launch the tracking list of tasks
            List<Task<string>> tasks = new List<Task<string>>();
            string foundPassword = null;

            for (int i = 0; i < threadCount; i++)
            {
                char[] assignedChars = threadAssignments[i].ToArray();

                // Requirement 4d: Spawning Tasks for parallel execution
                tasks.Add(Task.Run(() =>
                {
                    string result = _generator.DiscoverPassword(assignedChars, targetHash, cts.Token);

                    if (result != null)
                    {
                        foundPassword = result;
                        cts.Cancel(); // Requirement 6: Stop all other threads immediately
                    }
                    return result;
                }, cts.Token));
            }

            try
            {
                // Wait for all worker threads to complete or cancel
                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException)
            {
                // Handle normal cancellation behavior gracefully
            }

            sw.Stop();
            return (foundPassword, sw.Elapsed);
        }
    }
}