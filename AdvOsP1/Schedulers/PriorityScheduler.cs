using System;
using System.Collections.Generic;
using System.Linq;
using AdvOsP1.Models;

namespace AdvOsP1.Schedulers
{
    public class PriorityScheduler : Scheduler
    {
        // Internal list of unfinished processes
        private readonly List<Process> _ready = new List<Process>();
        // Map of all processes known to the scheduler
        private readonly Dictionary<int, Process> _processMap = new Dictionary<int, Process>();

        public override int? SelectProcess(List<Process>? newProcesses, bool transientEvent)
        {
            // Remove any processes that have finished
            foreach (var pro in _ready)
            {
                if (pro.IsFinished())
                 Console.WriteLine($"{pro.Id} is done");
            }
            _ready.RemoveAll(p => p.IsFinished());

            // Register any newly spawned processes
            if (newProcesses != null)
            {
                foreach (var p in newProcesses)
                {
                    if (!_processMap.ContainsKey(p.Id))
                    {
                        _processMap[p.Id] = p;
                        _ready.Add(p);
                    }
                }
            }

            if (_ready.Count == 0)
                return null;

            // Select the process with the highest priority
            var best = _ready.OrderByDescending(p => p.Priority).Reverse().First();

            if (transientEvent)
                best = null;

            return best?.Id;
        }
    }
}