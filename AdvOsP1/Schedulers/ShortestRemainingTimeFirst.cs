using System.Collections.Generic;
using System.Linq;
using AdvOsP1.Models;

namespace AdvOsP1.Schedulers
{
    public class ShortestRemainingTimeFirst : Scheduler
    {
        // Processes that have spawned but are not yet finished
        private readonly List<Process> _ready = new List<Process>();
        // Map of all processes known to the scheduler
        private readonly Dictionary<int, Process> _processMap = new Dictionary<int, Process>();

        public override int? SelectProcess(List<Process>? newProcesses, bool trainsientEvent)
        {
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

            // Remove finished processes from the ready list
            _ready.RemoveAll(p => p.IsFinished());

            if (_ready.Count == 0 || trainsientEvent)
                return null;

            // Find the process with the smallest remaining duration
            var best = _ready
                .OrderBy(p => p.RemainingDuration)
                .ThenByDescending(p => p.TotalWaitingTime)
                .First();

            return best.Id;
        }
    }
}
