using AdvOsP1.Models;
using AdvOsP1.Schedulers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdvOsP1
{
    /// <summary>
    /// Drives the simulation, orchestrating process spawning, scheduling, and bookkeeping.
    /// </summary>
    public class SimulationEngine
    {
        private readonly Scheduler _scheduler;
        private readonly List<List<Process>> _spawnSchedule;
        private List<Process> processes = [];
        private int currentTick = 0;

        // Log of which process ran on each tick (-1 indicates idle)
        public List<int?> ExecutionLog { get; private set; } = [];

        /// <summary>
        /// All processes that exist in this simulation (across all spawn times).
        /// </summary>
        public IReadOnlyCollection<Process> AllProcesses { get; }

        /// <summary>
        /// Total number of ticks the simulation ran.
        /// </summary>
        public int TotalTicks { get; private set; }

        public SimulationEngine(Scheduler scheduler, List<List<Process>> spawnSchedule)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _spawnSchedule = spawnSchedule ?? throw new ArgumentNullException(nameof(spawnSchedule));

            AllProcesses = _spawnSchedule.SelectMany(l => l).ToList();
        }

        /// <summary>
        /// Runs the simulation to completion.
        /// </summary>
        public void Run()
        {
            ExecutionLog.Clear();
            currentTick = 0;
            int lastSpawnTick = _spawnSchedule.SelectMany(ps => ps).Sum(p => p.TotalDuration) - 1;
            int? transientEventId = null;

            while (currentTick <= lastSpawnTick)
            {
                // Enqueue any processes that spawn at this tick
                List<Process> newProcesses = [];
                if (currentTick < _spawnSchedule.Count)
                {
                    processes.AddRange(_spawnSchedule[currentTick]);
                    foreach (var proc in _spawnSchedule[currentTick])
                    {
                        // Check for transient event
                        if (proc.Priority == int.MaxValue)
                        {
                            transientEventId = proc.Id;
                        }
                        else
                        {
                            newProcesses.Add(proc);
                        }
                    }
                }

                // Pass new process to scheduler (except transient event) and get process for this tick
                int? chosenId = _scheduler.SelectProcess(newProcesses, transientEventId is not null);

                if (transientEventId is not null)
                    chosenId = transientEventId;

                ExecuteProcess(chosenId);

                if (transientEventId is not null && processes.Where(p => p.Id == transientEventId).First().IsFinished())
                    transientEventId = null;

                currentTick++;
            }

            TotalTicks = currentTick;
        }


        private void ExecuteProcess(int? processId)
        {
            for (int i = 0; i < processes.Count; i++)
            {
                if (processId is not null && processes[i].Id == processId)
                    processes[i].RunOneTick(currentTick);
                else if (!processes[i].IsFinished())
                    processes[i].WaitForOneTick();
            }

            ExecutionLog.Add(processId);
            Console.Write($"tick: {currentTick}, id: {processId}");
            if (processId is not null)
                Console.Write($", remaining: {processes.Where(p => p.Id == processId).First().RemainingDuration}");
            Console.WriteLine();
        }
    }
}
