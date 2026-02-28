# Scheduling Algorithm comparison

## High‑level overview

The goal of this project is to compare five scheduling algorithms. C# will be used to run the algorithms across a static set of processes and compare their performance across various metrics. This is an extremely simple and bare‑bones simulation so real‑time and CPU‑related concepts are not relevant. Each tick of the simulation represents an arbitrary unit of time; a process is always run for exactly one tick.

A single *transient* event may appear during the simulation. When it is present it must be executed immediately for its full duration, pre‑empting any other algorithm.

## Processes

Each process is represented by the following data:

- `id` – unique identifier  
- `startTime` – tick at which the process first appears in the simulation  
- `priority` – larger values mean higher priority; the transient has `int.MaxValue`  
- `totalDuration` – how many ticks the process needs to finish  
- `executedDuration` – ticks already spent running (updated each tick)  
- **Runtime statistics** (initialized when the process is created from JSON):  
  - `timesRan` – how many ticks the process has been selected  
  - `totalWaitingTime` – cumulative number of ticks the process has waited since spawning  
  - `timesQueued` – how many times the process was placed into the ready queue  
  - `finishTime` – tick at which the process finished (set when `executedDuration == totalDuration`)

The process class will expose helper methods such as `IsFinished()`, `RunOneTick()`, and `UpdateWaiting()`.

### Process queue

The simulation maintains two queues:

1. **Spawn schedule** – a list of lists (`List<List<Process>>`) where the outer index is the tick. At each tick, all processes in `spawnSchedule[tick]` are enqueued into the ready queue.
2. **Ready queue** – a dynamic queue (`Queue<Process>`) holding processes that are ready to run but have not yet completed.

The ready queue is passed to the chosen scheduler each tick to select the next process to run.

### Creating the process list

The initial process list will be loaded from a **JSON** file. The JSON contains only the fields required at start (`id`, `priority`, `spawnTime`, `totalDuration`). All statistics are instantiated when the process object is created.

```json
[
  {"id":1,"priority":5,"spawnTime":0,"totalDuration":12},
  {"id":2,"priority":3,"spawnTime":2,"totalDuration":8},
  ...
]
```

The JSON file is parsed once at simulation start; the resulting processes are stored in the spawn schedule.

## The base scheduler

All scheduling algorithms inherit from an abstract base class `Scheduler`. It implements:

- `RunProcess(Process p, int tick)` – runs the process for one tick, updates its statistics, and returns whether it finished.
- `HandleTransient(Process transient, int tick)` – if a transient is present, it is always selected regardless of the algorithm.
- `RecordTick(Process? p, int tick)` – appends the process id (or `-1` for idle) to a global list of executed process ids for later export.

Concrete schedulers override the method `SelectProcess(Queue<Process> ready, int tick)` which returns the process chosen for the current tick.

## Scheduling algorithms

| Algorithm | Selection rule | Tie‑breaker (if applicable) |
|-----------|----------------|------------------------------|
| Priority | Highest `priority` | N/A |
| Round‑Robin | FIFO; after running, re‑enqueue if not finished | N/A |
| Shortest Job First (SJF) | Smallest `totalDuration` | N/A |
| Shortest Remaining Time First (SRTF) | Smallest `remainingDuration` (`totalDuration - executedDuration`) | If equal, process that has waited the longest (`startTime`) |
| Longest Remaining Time First (LRFT) | Largest `remainingDuration` | If equal, process that has waited the shortest (`startTime`) |

The transient event is handled by the base scheduler: if a transient is present, it overrides the algorithm’s selection.

## Metrics and output

During the simulation the following statistics are recorded:

- **Per‑process**:
  - `timesRan`
  - `totalWaitingTime` (sum of ticks not running after spawn)
  - `timesQueued`
  - `finishTime`
- **Global**:
  - `totalWaitingTimeAll` – sum of `totalWaitingTime` across all processes
  - `timeToCompletion` – `finishTime - spawnTime` for each process
  - **Executed process list** – a chronological list of process ids run at each tick; use `-1` or `null` to indicate idle. This list can be exported to a CSV or JSON for external analysis.

## Next steps

1. Design the `Process` class with the properties and helper methods described above.  
2. Implement the JSON loader that builds the spawn schedule.  
3. Implement the `Scheduler` base class and the five concrete schedulers.  
4. Create a simulation loop that ticks through time, enqueues new processes, selects a process via the scheduler, runs it, updates statistics, and records the executed id.  
5. After the simulation finishes, output the collected metrics.

Feel free to refine the names and structure as you proceed. This plan aims to keep the implementation straightforward while covering all required metrics.