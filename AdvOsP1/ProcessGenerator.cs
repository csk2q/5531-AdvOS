using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdvOsP1
{
    /// <summary>
    /// Helper to create a random but reproducible set of processes.
    /// </summary>
    public static class ProcessGenerator
    {
        /// <summary>
        /// Generates a list of processes and writes them to a JSON file.
        /// </summary>
        /// <param name="count">Number of processes to generate.</param>
        /// <param name="seed">Random seed for reproducibility.</param>
        /// <param name="outputPath">Full path where the JSON file will be written.</param>
        /// <param name="maxPriority">
        /// Maximum priority value for normal processes (default 10).  
        /// If <paramref name="makeTransient"/> is true, a single process will be upgraded to
        /// <see cref="int.MaxValue"/> regardless of this value.
        /// </param>
        /// <param name="maxSpawnTime">Maximum spawn time (default 20).</param>
        /// <param name="maxTotalDuration">Maximum total duration (default 15).</param>
        /// <param name="makeTransient">
        /// If true, one randomly chosen process will have its priority set to <see cref="int.MaxValue"/>.
        /// </param>
        public static void GenerateRandomProcesses(
            int count,
            string outputPath,
            int seed = 42,
            int maxPriority = 12,
            int maxSpawnTime = 20,
            int maxTotalDuration = 15,
            bool makeTransient = true)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Must be > 0");
            if (maxPriority < 1)
                throw new ArgumentOutOfRangeException(nameof(maxPriority), "Must be >= 1");
            if (maxSpawnTime < 0)
                throw new ArgumentOutOfRangeException(nameof(maxSpawnTime), "Must be >= 0");
            if (maxTotalDuration < 1)
                throw new ArgumentOutOfRangeException(nameof(maxTotalDuration), "Must be >= 1");

            var rand = new Random(seed);
            var processes = new List<ProcessDto>(count);

            for (int i = 1; i <= count; i++)
            {
                processes.Add(new ProcessDto
                {
                    Id = i,
                    Priority = rand.Next(1, maxPriority + 1),            // 1 to maxPriority inclusive
                    SpawnTime = rand.Next(0, maxSpawnTime + 1),          // 0 to maxSpawnTime inclusive
                    TotalDuration = rand.Next(1, maxTotalDuration + 1)   // 1 to maxTotalDuration inclusive
                });
            }

            if (makeTransient)
            {
                int transientIndex = rand.Next(0, count); // 0‑based
                processes[transientIndex].Priority = int.MaxValue;
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(processes, options);
            File.WriteAllText(outputPath, json);
        }

        /// <summary>
        /// DTO used only for JSON serialization.
        /// </summary>
        private sealed class ProcessDto
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("priority")]
            public int Priority { get; set; }

            [JsonPropertyName("spawnTime")]
            public int SpawnTime { get; set; }

            [JsonPropertyName("totalDuration")]
            public int TotalDuration { get; set; }
        }
    }
}
