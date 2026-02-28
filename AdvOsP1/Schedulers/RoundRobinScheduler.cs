using System.Collections.Generic;
using AdvOsP1.Models;

namespace AdvOsP1.Schedulers
{
    public class RoundRobinScheduler : Scheduler
    {

        private List<Process> queue = [];

        public override int? SelectProcess(List<Process>? newProcesses, bool transientEvent)
        {
            // FIFO: always take the process at the front of the queue

            if(newProcesses is not null)
                queue.AddRange(newProcesses);

            if (queue.Count == 0)
                return null;

            Process? process = null;
            if (!transientEvent)
            {
                process = queue[0];
                queue.RemoveAt(0);
            }

            if(!transientEvent && process is not null && process.RemainingDuration > 1)
                queue.Add(process);

            return process?.Id;
        }
    }
}
