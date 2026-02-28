using System;
using System.Collections.Generic;
using System.Linq;
using AdvOsP1.Models;

namespace AdvOsP1.Schedulers
{
    public class SJF : Scheduler
    {
        // Internal list of processes that have spawned but not yet started
        private readonly List<Process> _ready = new List<Process>();
        // Map of all processes known to the scheduler
        private readonly Dictionary<int, Process> _processMap = new Dictionary<int, Process>();
        // The process that is currently running (non‑preemptive)
        private Process? _currentJob;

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

            if (_currentJob != null)
            {
                if (_currentJob.IsFinished())
                {
                    _currentJob = null;
                }
                else
                {

                    return _currentJob.Id;
                }
            }

            // Clean finished processes from the ready list
            _ready.RemoveAll(p => p.IsFinished());

            if (_ready.Count == 0)
                return null;

            // Pick the job with the smallest total duration
            _currentJob = _ready.OrderBy(p => p.TotalDuration).First();
            _ready.Remove(_currentJob);

            // Tick the newly selected job
            // _currentJob.RunOneTick(0);
            // Increment waiting on all remaining ready processes
            // foreach (var p in _ready)
            //     p.WaitForOneTick();

            return _currentJob.Id;
        }
    }
}
