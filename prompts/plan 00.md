# Scheduling Algorithm comparison

## High-level overview

The goal of this project is to compare five scheduling algorithms.
C# will be used to run the algorithms across a static set of processes and compare their performance across various metrics. This is an extremely simple and bare bones simulation so real time and things related to the CPU don't matter.
There will be a single special transient event that when it is present it must be run immediately for its full durration of timeslicces regardless of what scheduling algorithm is being run.


## Processes

Processes will contain at minimum:
- id
- the time it is started
- priority (bigger number is higher priority)
  - the transient has max int priority
  - only used for a few algorithms
- total duration
- duration executed
  - Used with total duration to calculate the remaining duration.
- statistics for tracking algorithm performance such as
  - times ran
  - total time spent waiting
  - number of times queued
  - global time when finished
  - etc


### The process queue

The set of process will be in the form of a list of lists. Each index will represent a time-slice of a single second.
On that second/index zero or more new process may be spawned and added to the queue as controlled by the algorithm.

### Creating the process list

The list of process will be generated once using a fixed seed then edited manually.
The resulting list will be printed out so I can copy and paste it back into the code and edit it manually.


## The base algorithm

Scheduling simulation will happen on a list of process where each index represents a discrete time-slice of one second. (See section on the process queue.)
Due to the overlap of the algorithms there will be a base scheduling algorithm class that the other algorithms will inherit.
This base class will provide helper functions along with virtual functions to be implemented.

For example helper functions to "run" a process for that timeslice and update its statistics, or check if a process is finished executing.



# The scheduling algorithms

# 1. Priority Scheduling

The process with the highest priority will be run for this timeslice.

# 2. Round Robbin

A queue of proccess will be maintained.
Each timeslice the algorithm will put new process at the back of the queue,
then pull a process from the front to run and put it at the back of the queue if it is not finished.


# 3. (SJF) Shortest Job First

Of the process currently waiting run the one with the smallest total duration.

# 4. Shortest Remaining Time First

At each timeslice run the process with the lowest remaining time (total duration - duration executed).
In case of a tie run the process that has waited the longest.

# 5. Longest Remaining Time First

At each timeslice run the process with the highest remaining time (total duration - duration executed).
In case of a tie run the process that has waited the shortest.
