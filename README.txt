# Queue Calculator & Simulator

A Windows desktop app (C# / Windows Forms) that combines two queueing-theory tools in a single window, one per tab:

| Tab | What it does |
|---|---|
| **Queue Calculator** | Computes analytical performance measures for single- and multi-server queues. |
| **Queue Simulation** | Runs a discrete simulation and shows the customer table, a Gantt chart, and charts of queue length and server utilization. |

## Features

### Queue Calculator
- Server type: **Single Server** or **Multi Server** (with a number-of-servers field)
- Queue models: **M/M/1, M/G/1, G/G/1** (single) and **M/M/c, M/G/c, G/G/c** (multi)
- Inter-arrival and service-time distributions: **Exponential** (by mean or rate), **Uniform**, **Normal**, **Gamma**
- Selectable arrival, service and output time units
- Calculated results shown in a results box

### Queue Simulation
- Single server or multi-server (configurable number of servers)
- Exponential or Uniform inter-arrival and service-time distributions (mean/rate or min/max)
- Queue disciplines: **FCFS**, **Priority-Preemptive**, **Priority-NonPreemptive**
- Time units: Hour, Minute, Second
- Poisson cumulative probability lookup table, per-customer results, Gantt chart, queue-length chart and utilization chart

## Requirements
- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (the project targets `net10.0-windows`)
- Visual Studio 2022 or newer with the **.NET desktop development** workload (optional)

## Build & Run

**Visual Studio:** open `QueueSimulator.csproj` and press **F5**.

**Command line:**
```bash
git clone <your-repo-url>
cd QueueSimulator
dotnet run
```

## Project Structure

```
QueueSimulator/
├── QueueSimulator.csproj
├── Program.cs              # Entry point
├── MainWindow.cs           # Host window with the two tabs
├── Calculator/
│   ├── Form1.cs            # Queue calculator UI + formulas
│   └── Form1.Designer.cs
└── Simulator/
    ├── MainForm.cs         # Simulation UI
    ├── SimulationEngine.cs # Simulation logic
    ├── Models.cs           # Settings, customers, results
    ├── Charts.cs           # Queue-length and utilization charts
    └── GanttPanel.cs       # Gantt chart
```

## Usage
1. Launch the app.
2. Use the **Queue Calculator** tab for analytical results: choose the server type and model, set the arrival and service distributions, then click Calculate.
3. Use the **Queue Simulation** tab to simulate: set the distributions, output unit and queue discipline, then click **Run Simulation** (or press Enter).

## Notes
- This project merges two earlier standalone apps (MultiServerCalculator and QueueSimulator). Their logic is unchanged; only the window wiring was adapted to host both in tabs.

## License
Add a license of your choice (e.g. MIT) before publishing.