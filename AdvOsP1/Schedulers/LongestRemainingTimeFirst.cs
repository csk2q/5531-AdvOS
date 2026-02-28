using System.Collections.Generic;
using System.Linq;
using AdvOsP1.Models;

namespace AdvOsP1.Schedulers
{
    public class LongestRemainingTimeFirst : Scheduler
    {
        // Processes that have spawned but are not yet finished
        private readonly List<Process> _ready = new List<Process>();
        // Map of all processes known to the scheduler
        private readonly Dictionary<int, Process> _processMap = new Dictionary<int, Process>();

        public override int? SelectProcess(List<Process>? newProcesses, bool transientEvent)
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

            if (_ready.Count == 0 || transientEvent)
                return null;

            // Find the process with the largest remaining duration
            var best = _ready
                .OrderByDescending(p => p.RemainingDuration)
                .ThenBy(p => p.TotalWaitingTime)
                .First();

            return best.Id;
        }
    }
}
