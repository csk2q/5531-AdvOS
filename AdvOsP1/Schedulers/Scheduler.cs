using System;
using System.Collections.Generic;
using AdvOsP1.Models;

namespace AdvOsP1.Schedulers
{
    /// <summary>
    /// Abstract base class that implements the core simulation loop for a tick.
    /// Concrete schedulers provide the <c>SelectProcess</c> implementation.
    /// </summary>
    public abstract class Scheduler
    {
        /// <summary>
        /// Concrete scheduler must implement this to choose a process from the ready queue.
        /// </summary>
        public abstract int? SelectProcess(List<Process>? newProcesses, bool transientEvent);
    }
}