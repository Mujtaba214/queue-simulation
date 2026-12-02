using System.Collections.Generic;

namespace QueueSimulator
{
    public enum DistributionType { Exponential, Uniform }
    public enum ParameterType { Mean, Rate }
    public enum TimeUnit { Hour, Minute, Second }
    public enum Discipline { FCFS, PriorityPreemptive, PriorityNonPreemptive }

    public class DistributionSettings
    {
        public DistributionType Type;
        public ParameterType Parameter;
        public double Value;      // mean or rate (Exponential)
        public double Min;        // a (Uniform)
        public double Max;        // b (Uniform)
        public TimeUnit Unit;

        // Mean = 1 / Rate
        public double Mean
        {
            get { return Parameter == ParameterType.Mean ? Value : 1.0 / Value; }
        }
    }

    public class SimulationSettings
    {
        public int Servers;
        public DistributionSettings Arrival;
        public DistributionSettings Service;
        public TimeUnit OutputUnit;
        public Discipline Discipline;

        public bool UsesPriority
        {
            get { return Discipline != Discipline.FCFS; }
        }
    }

    // One row of the Poisson cumulative probability table
    public class LookupRow
    {
        public int Minutes;           // x = 0, 1, 2, 3, ...
        public double Cumulative;     // P(X <= x), 4 decimals
        public double LookupLower;    // 0, then previous cumulative + 0.0001
    }

    // All internal times are whole seconds, so unit conversion never causes drift.
    public class Customer
    {
        public int Id;
        public long InterArrival;
        public long Arrival;
        public long Service;
        public int Priority;
        public string ServiceCalculation;

        public long Remaining;
        public long Start = -1;       // first time on a server
        public long End;

        public long Turnaround { get { return End - Arrival; } }
        public long Wait { get { return Turnaround - Service; } }
        public long Response { get { return Start - Arrival; } }
    }

    public class GanttSegment
    {
        public int Server;            // 0-based
        public int CustomerId;
        public long From;
        public long To;
    }

    public class SimulationResult
    {
        public List<LookupRow> Lookup = new List<LookupRow>();
        public List<Customer> Customers = new List<Customer>();
        public List<GanttSegment> Gantt = new List<GanttSegment>();
        public long[] BusyTime;
        public long Makespan;         // time at which the last customer leaves
    }
}