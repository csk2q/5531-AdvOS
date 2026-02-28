using System;
using System.IO;
using AdvOsP1.Utilities;
using AdvOsP1.Schedulers;

namespace AdvOsP1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Generate process JSON
            //ProcessGenerator.GenerateRandomProcesses(30, "./processes.json", maxSpawnTime: 100);


            // Path to the JSON file with process definitions
            var jsonPath = Path.Combine("processes.json");
            if (!File.Exists(jsonPath))
            {
                Console.WriteLine($"Process file not found: {jsonPath}");
                return;
            }

            var spawnSchedule = ProcessLoader.LoadSpawnSchedule(jsonPath);

            // Uncomment to run
            // Scheduler scheduler = new PriorityScheduler();
            //Scheduler scheduler = new RoundRobinScheduler();
            //Scheduler scheduler = new ShortestJobFirst();
            //Scheduler scheduler = new ShortestRemainingTimeFirst();
            Scheduler scheduler = new LongestRemainingTimeFirst();

            var engine = new SimulationEngine(scheduler, spawnSchedule);
            engine.Run();

            Console.WriteLine("Simulation complete.");
            Console.WriteLine($"Total ticks: {engine.TotalTicks}");
            Console.WriteLine($"Execution log length: {engine.ExecutionLog.Count}");
            Console.WriteLine($"Total time spent waiting: {engine.AllProcesses.Select(p => p.TotalWaitingTime).Sum()}");
            Console.WriteLine($"Avrage time spent waiting: {engine.AllProcesses.Select(p => p.TotalWaitingTime).Sum()/engine.AllProcesses.Count}");
            Console.WriteLine($"Max time spent waiting: {engine.AllProcesses.Select(p => p.TotalWaitingTime).Max()}");
            Console.WriteLine($"Min time spent waiting: {engine.AllProcesses.Select(p => p.TotalWaitingTime).Min()}");

            Console.WriteLine("Executed process IDs per tick: ");
            Console.WriteLine(string.Join(", ", engine.ExecutionLog));

            Console.WriteLine("Per-process statistics:");
            foreach (var p in engine.AllProcesses.OrderBy(p => p.Id))
            {
                Console.WriteLine($"ID {p.Id}: TotalWaiting={p.TotalWaitingTime}, FinishTick={p.FinishTime}");
            }
        }
    }
}