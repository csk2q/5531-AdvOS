using System;

namespace AdvOsP1.Models
{
    public class Process
    {
        public int Id { get; }
        public int StartTime { get; }
        public int Priority { get; }
        public int TotalDuration { get; }
        public int ExecutedDuration { get; private set; }
        public int TotalWaitingTime { get; private set; }
        public int TimesQueued { get; private set; }
        public int? FinishTime { get; private set; }

        public Process(int id, int startTime, int priority, int totalDuration)
        {
            Id = id;
            StartTime = startTime;
            Priority = priority;
            TotalDuration = totalDuration;
            ExecutedDuration = 0;
            TotalWaitingTime = 0;
            TimesQueued = 0;
            FinishTime = null;
        }

        public int RemainingDuration => TotalDuration - ExecutedDuration;

        public bool IsFinished() => ExecutedDuration >= TotalDuration;

        public void RunOneTick(int currentTick)
        {
            if (IsFinished())
                throw new Exception($"Ran process {Id} that is already done!");

            ExecutedDuration++;

            if (IsFinished())
                FinishTime = currentTick;
        }

        public void OnEnqueued() => TimesQueued++;

        public void WaitForOneTick() => TotalWaitingTime++;
    }
}
