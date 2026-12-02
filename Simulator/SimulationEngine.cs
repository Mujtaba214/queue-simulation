using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace QueueSimulator
{
    public static class SimulationEngine
    {
        private const double LookupIncrement = 0.0001;

        public static double SecondsPer(TimeUnit unit)
        {
            if (unit == TimeUnit.Hour) return 3600;
            if (unit == TimeUnit.Minute) return 60;
            return 1;
        }

        public static SimulationResult Run(SimulationSettings s)
        {
            Random rng = new Random();
            SimulationResult result = new SimulationResult();

            // The number of serial numbers (customers) equals the number of rows
            // needed for the cumulative probability to reach 1.0000.
            bool exponential = s.Arrival.Type == DistributionType.Exponential;
            double lambda = exponential ? s.Arrival.Mean : (s.Arrival.Min + s.Arrival.Max) / 2.0;
            List<LookupRow> table = BuildLookup(lambda);
            if (exponential)
                result.Lookup = table;    // displayed only for Exponential interarrival

            result.Customers = GenerateCustomers(s, table, rng);
            Schedule(s, result);
            return result;
        }

        // P(X = k) = e^(-lambda) * lambda^k / k!   and the table stores the running sum.
        // lambda = mean interarrival time (if a rate is entered, lambda = 1 / rate).
        public static List<LookupRow> BuildLookup(double lambda)
        {
            if (lambda > 500)
                throw new ArgumentException("Mean interarrival time is too large for the Poisson table (maximum 500). Use a bigger time unit.");

            List<LookupRow> rows = new List<LookupRow>();
            double term = Math.Exp(-lambda);   // P(X = 0)
            double sum = 0;
            double previous = 0;

            for (int k = 0; k <= 2000; k++)
            {
                if (k > 0) term *= lambda / k;
                sum += term;
                double cumulative = Math.Min(1.0, Math.Round(sum, 4, MidpointRounding.AwayFromZero));

                rows.Add(new LookupRow
                {
                    Minutes = k,
                    Cumulative = cumulative,
                    LookupLower = k == 0 ? 0 : Math.Round(previous + LookupIncrement, 5)
                });

                previous = cumulative;
                if (cumulative >= 1.0) break;
            }
            return rows;
        }

        // Finds the range in which R falls. Using the upper limits means there are
        // no gaps between ranges.
        private static int LookupMinutes(List<LookupRow> table, double r)
        {
            foreach (LookupRow row in table)
                if (r <= row.Cumulative) return row.Minutes;
            return table[table.Count - 1].Minutes;
        }

        // Random number in (0, 1] with 4 decimals. It is never 0, so ln(R) is always valid.
        private static double NextR(Random rng)
        {
            return rng.Next(1, 10001) / 10000.0;
        }

        private static List<Customer> GenerateCustomers(SimulationSettings s, List<LookupRow> table, Random rng)
        {
            List<Customer> list = new List<Customer>();
            long clock = 0;

            while (list.Count < table.Count)
            {
                long interArrival = 0;           // the first customer arrives at time 0

                if (list.Count > 0)
                {
                    double value;
                    if (s.Arrival.Type == DistributionType.Exponential)
                    {
                        // This random number is used only for the lookup and is not displayed
                        value = LookupMinutes(table, NextR(rng));
                    }
                    else
                    {
                        // a + (b - a) * R
                        value = s.Arrival.Min + (s.Arrival.Max - s.Arrival.Min) * NextR(rng);
                        value = Math.Round(value, MidpointRounding.AwayFromZero);
                    }
                    interArrival = (long)Math.Round(value * SecondsPer(s.Arrival.Unit), MidpointRounding.AwayFromZero);
                }

                clock += interArrival;

                Customer c = new Customer();
                c.Id = list.Count + 1;
                c.InterArrival = interArrival;
                c.Arrival = clock;
                GenerateService(s, c, rng);
                c.Priority = s.UsesPriority ? rng.Next(1, 4) : 0;   // 1, 2 or 3
                list.Add(c);
            }
            return list;
        }

        private static void GenerateService(SimulationSettings s, Customer c, Random rng)
        {
            double r = NextR(rng);
            double raw;
            string formula;

            if (s.Service.Type == DistributionType.Exponential)
            {
                // -mu * ln(R), where mu = mean service time
                raw = -s.Service.Mean * Math.Log(r);
                formula = "-" + F(s.Service.Mean) + " × ln(" + r.ToString("0.0000", CultureInfo.InvariantCulture) + ")";
            }
            else
            {
                // a + (b - a) * R
                raw = s.Service.Min + (s.Service.Max - s.Service.Min) * r;
                formula = F(s.Service.Min) + " + " + F(s.Service.Max - s.Service.Min)
                          + "(" + r.ToString("0.0000", CultureInfo.InvariantCulture) + ")";
            }

            double used = Math.Max(1, Math.Round(raw, MidpointRounding.AwayFromZero));   // at least 1 unit

            c.Service = Math.Max(1L, (long)Math.Round(used * SecondsPer(s.Service.Unit), MidpointRounding.AwayFromZero));
            c.Remaining = c.Service;

            double shown = c.Service / SecondsPer(s.Service.Unit);
            c.ServiceCalculation = formula + " = " + F(raw) + " ≈ " + F(shown);
        }

        private static string F(double v)
        {
            return v.ToString("0.####", CultureInfo.InvariantCulture);
        }

        // Event-driven scheduler. A smaller priority number means a higher priority.
        public static void Schedule(SimulationSettings s, SimulationResult result)
        {
            List<Customer> all = result.Customers;
            Customer[] running = new Customer[s.Servers];
            long[] segmentStart = new long[s.Servers];
            result.BusyTime = new long[s.Servers];

            List<Customer> ready = new List<Customer>();
            int next = 0;
            int completed = 0;
            long time = 0;

            while (completed < all.Count)
            {
                // 1. Add everyone who has arrived
                while (next < all.Count && all[next].Arrival <= time)
                    ready.Add(all[next++]);

                // 2. Fill idle servers (lowest server number first)
                for (int i = 0; i < s.Servers && ready.Count > 0; i++)
                {
                    if (running[i] != null) continue;
                    Customer chosen = PickNext(ready, s.Discipline);
                    ready.Remove(chosen);
                    Assign(running, segmentStart, i, chosen, time);
                }

                // 3. Preemption: only a STRICTLY higher priority can interrupt
                if (s.Discipline == Discipline.PriorityPreemptive)
                {
                    while (ready.Count > 0)
                    {
                        Customer best = PickNext(ready, s.Discipline);
                        int victim = -1;
                        for (int i = 0; i < s.Servers; i++)
                        {
                            if (running[i] == null) continue;
                            if (victim < 0 || IsWorse(running[i], running[victim])) victim = i;
                        }
                        if (victim < 0 || best.Priority >= running[victim].Priority) break;

                        Customer interrupted = running[victim];
                        CloseSegment(result, running, segmentStart, victim, time);
                        ready.Add(interrupted);
                        ready.Remove(best);
                        Assign(running, segmentStart, victim, best, time);
                    }
                }

                // 4. Jump to the next event (an arrival or a completion)
                long nextEvent = long.MaxValue;
                if (next < all.Count) nextEvent = all[next].Arrival;
                foreach (Customer c in running)
                    if (c != null) nextEvent = Math.Min(nextEvent, time + c.Remaining);

                long elapsed = nextEvent - time;
                for (int i = 0; i < s.Servers; i++)
                {
                    if (running[i] == null) continue;
                    running[i].Remaining -= elapsed;
                    result.BusyTime[i] += elapsed;
                }
                time = nextEvent;

                // 5. Release customers who have finished
                for (int i = 0; i < s.Servers; i++)
                {
                    if (running[i] == null || running[i].Remaining > 0) continue;
                    running[i].End = time;
                    CloseSegment(result, running, segmentStart, i, time);
                    completed++;
                }
            }
            result.Makespan = time;
        }

        private static Customer PickNext(List<Customer> ready, Discipline d)
        {
            if (d == Discipline.FCFS)
                return ready.OrderBy(c => c.Arrival).ThenBy(c => c.Id).First();

            return ready.OrderBy(c => c.Priority).ThenBy(c => c.Arrival).ThenBy(c => c.Id).First();
        }

        private static bool IsWorse(Customer a, Customer b)
        {
            if (a.Priority != b.Priority) return a.Priority > b.Priority;
            if (a.Arrival != b.Arrival) return a.Arrival > b.Arrival;
            return a.Id > b.Id;
        }

        private static void Assign(Customer[] running, long[] segmentStart, int server, Customer c, long time)
        {
            running[server] = c;
            segmentStart[server] = time;
            if (c.Start < 0) c.Start = time;
        }

        private static void CloseSegment(SimulationResult result, Customer[] running, long[] segmentStart, int server, long time)
        {
            result.Gantt.Add(new GanttSegment
            {
                Server = server,
                CustomerId = running[server].Id,
                From = segmentStart[server],
                To = time
            });
            running[server] = null;
        }
    }
}