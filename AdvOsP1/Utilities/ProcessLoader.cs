using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AdvOsP1.Models;

namespace AdvOsP1.Utilities
{
    public static class ProcessLoader
    {
        /// <summary>
        /// Loads a JSON file describing processes and builds a spawn schedule.
        /// The JSON should be an array of objects each containing
        /// {\"id\":int,\"priority\":int,\"spawnTime\":int,\"totalDuration\":int}
        /// </summary>
        public static List<List<Process>> LoadSpawnSchedule(string jsonPath)
        {
            var json = File.ReadAllText(jsonPath);
            var raw = JsonSerializer.Deserialize<List<ProcessJson>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (raw == null) throw new InvalidOperationException("Failed to deserialize processes JSON.");

            int maxTick = 0;
            foreach (var p in raw) maxTick = Math.Max(maxTick, p.SpawnTime);

            // We need schedule length to accommodate last spawn tick
            var schedule = new List<List<Process>>();
            for (int i = 0; i <= maxTick; i++) schedule.Add(new List<Process>());

            foreach (var p in raw)
            {
                var proc = new Process(p.Id, p.SpawnTime, p.Priority, p.TotalDuration);
                schedule[p.SpawnTime].Add(proc);
            }

            return schedule;
        }

        private record ProcessJson(int Id, int Priority, int SpawnTime, int TotalDuration);
    }
}