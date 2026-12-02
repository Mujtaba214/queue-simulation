using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QueueSimulator
{
    public class MainForm : UserControl
    {
        // Controls for one distribution (used for both arrival and service)
        private class DistributionInputs
        {
            public GroupBox Box;
            public ComboBox Type, Parameter, Unit;
            public TextBox Mean, Rate, Min, Max;
            public Label ParameterLabel, MeanLabel, RateLabel, MinLabel, MaxLabel;

            public void UpdateVisibility()
            {
                bool exponential = Type.SelectedIndex == 0;
                bool mean = Parameter.SelectedIndex == 0;

                ParameterLabel.Visible = Parameter.Visible = exponential;
                MeanLabel.Visible = Mean.Visible = exponential && mean;
                RateLabel.Visible = Rate.Visible = exponential && !mean;
                MinLabel.Visible = Min.Visible = !exponential;
                MaxLabel.Visible = Max.Visible = !exponential;
            }
        }

        private ComboBox serverType, outputUnit, discipline;
        private TextBox serverCount;
        private Label serverCountLabel;
        private DistributionInputs arrival, service;
        private FlowLayoutPanel output;

        // Exposed so the host window can make Enter run the simulation while this tab is active
        public Button RunButton { get; private set; }

        public MainForm()
        {
            Text = "Queuing Simulator";
            Font = new Font("Segoe UI", 9F);
            Width = 1300;
            Height = 800;

            FlowLayoutPanel inputs = new FlowLayoutPanel
            {
                Dock = DockStyle.Left, Width = 425, AutoScroll = true,
                FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Padding = new Padding(8), BackColor = Color.WhiteSmoke
            };

            output = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true,
                FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Padding = new Padding(10), BackColor = Color.White
            };
            output.SizeChanged += delegate { ResizeOutput(); };

            // Server
            TableLayoutPanel serverTable = NewTable();
            serverType = AddCombo(serverTable, "Server Type", "Single Server", "MultiServer");
            serverCount = AddText(serverTable, "Number of Servers", "2", out serverCountLabel);
            inputs.Controls.Add(NewGroup("Server", serverTable));
            serverCountLabel.Visible = serverCount.Visible = false;
            serverType.SelectedIndexChanged += delegate
            {
                serverCountLabel.Visible = serverCount.Visible = serverType.SelectedIndex == 1;
            };

            // Distributions
            arrival = BuildDistribution("Interarrival Distribution", "Arrival Time Unit", "1.8", "0.5556", "1", "5");
            service = BuildDistribution("Service Time Distribution", "Service Time Unit", "10", "0.1", "9", "16");
            inputs.Controls.Add(arrival.Box);
            inputs.Controls.Add(service.Box);

            // General settings
            TableLayoutPanel general = NewTable();
            outputUnit = AddCombo(general, "Output Time Unit", "Hour", "Minute", "Second");
            outputUnit.SelectedIndex = 1;
            discipline = AddCombo(general, "Queue Discipline",
                "FCFS (First Come First Served)", "Priority-Preemptive", "Priority-NonPreemptive");
            inputs.Controls.Add(NewGroup("Simulation", general));

            // Run button comes last
            Button run = new Button
            {
                Text = "Run Simulation", Width = 390, Height = 40,
                BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            run.Click += RunClicked;
            inputs.Controls.Add(run);
            RunButton = run;

            Controls.Add(output);
            Controls.Add(inputs);
        }

        // ---------------- Input panel helpers ----------------

        private static TableLayoutPanel NewTable()
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 0, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(8, 22)
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 215));
            return t;
        }

        private static GroupBox NewGroup(string title, Control content)
        {
            GroupBox g = new GroupBox
            {
                Text = title, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(390, 0)
            };
            g.Controls.Add(content);
            return g;
        }

        private static Label AddRow(TableLayoutPanel t, string text, Control control)
        {
            Label label = new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };
            control.Width = 205;
            int row = t.RowCount++;
            t.Controls.Add(label, 0, row);
            t.Controls.Add(control, 1, row);
            return label;
        }

        private static ComboBox AddCombo(TableLayoutPanel t, string text, params string[] items)
        {
            ComboBox combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 220 };
            combo.Items.AddRange(items);
            combo.SelectedIndex = 0;
            AddRow(t, text, combo);
            return combo;
        }

        private static TextBox AddText(TableLayoutPanel t, string text, string value, out Label label)
        {
            TextBox box = new TextBox { Text = value };
            label = AddRow(t, text, box);
            return box;
        }

        private DistributionInputs BuildDistribution(string title, string unitTitle,
            string mean, string rate, string min, string max)
        {
            DistributionInputs d = new DistributionInputs();
            TableLayoutPanel t = NewTable();

            d.Type = AddCombo(t, "Distribution", "Exponential", "Uniform");

            d.Parameter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            d.Parameter.Items.AddRange(new object[] { "Mean", "Rate" });
            d.Parameter.SelectedIndex = 0;
            d.ParameterLabel = AddRow(t, "Input", d.Parameter);

            d.Mean = AddText(t, "Mean", mean, out d.MeanLabel);
            d.Rate = AddText(t, "Rate", rate, out d.RateLabel);
            d.Min = AddText(t, "Minimum", min, out d.MinLabel);
            d.Max = AddText(t, "Maximum", max, out d.MaxLabel);
            d.Unit = AddCombo(t, unitTitle, "Hour", "Minute", "Second");
            d.Unit.SelectedIndex = 1;

            d.Box = NewGroup(title, t);
            d.UpdateVisibility();
            d.Type.SelectedIndexChanged += delegate { d.UpdateVisibility(); };
            d.Parameter.SelectedIndexChanged += delegate { d.UpdateVisibility(); };
            return d;
        }

        // ---------------- Reading and validating input ----------------

        private static double ReadNumber(TextBox box, string name)
        {
            double value;
            string text = box.Text.Trim();
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException(name + " must be a number (use a dot for decimals).");
            return value;
        }

        private static DistributionSettings ReadDistribution(DistributionInputs d, string name)
        {
            DistributionSettings s = new DistributionSettings
            {
                Type = (DistributionType)d.Type.SelectedIndex,
                Parameter = (ParameterType)d.Parameter.SelectedIndex,
                Unit = (TimeUnit)d.Unit.SelectedIndex
            };

            if (s.Type == DistributionType.Exponential)
            {
                bool useMean = s.Parameter == ParameterType.Mean;
                s.Value = ReadNumber(useMean ? d.Mean : d.Rate, name + (useMean ? " mean" : " rate"));
                if (s.Value <= 0) throw new ArgumentException(name + " mean/rate must be greater than 0.");
            }
            else
            {
                s.Min = ReadNumber(d.Min, name + " minimum");
                s.Max = ReadNumber(d.Max, name + " maximum");
                if (s.Min < 0 || s.Max <= 0 || s.Max < s.Min)
                    throw new ArgumentException(name + ": need 0 ≤ minimum ≤ maximum, and maximum > 0.");
            }
            return s;
        }

        private SimulationSettings ReadSettings()
        {
            SimulationSettings s = new SimulationSettings();
            s.Servers = 1;
            if (serverType.SelectedIndex == 1)
            {
                int n;
                if (!int.TryParse(serverCount.Text.Trim(), out n) || n < 2 || n > 20)
                    throw new ArgumentException("Number of servers must be a whole number from 2 to 20.");
                s.Servers = n;
            }

            s.Arrival = ReadDistribution(arrival, "Interarrival");
            s.Service = ReadDistribution(service, "Service");
            s.OutputUnit = (TimeUnit)outputUnit.SelectedIndex;
            s.Discipline = (Discipline)discipline.SelectedIndex;
            return s;
        }

        private void RunClicked(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                SimulationSettings s = ReadSettings();
                ShowResults(s, SimulationEngine.Run(s));
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // ---------------- Output ----------------

        private static string N(double value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private void ShowResults(SimulationSettings s, SimulationResult r)
        {
            output.SuspendLayout();
            while (output.Controls.Count > 0) output.Controls[0].Dispose();
            output.AutoScrollPosition = new Point(0, 0);

            ShowArrivalTable(s, r);
            ShowScheduleTable(s, r);

            AddHeading("Gantt Chart (time in " + s.OutputUnit + "s)");
            GanttPanel chart = new GanttPanel(r, s.OutputUnit) { Font = Font };
            Panel scroller = new Panel
            {
                AutoScroll = true, Height = Math.Min(chart.Height + 25, 400),
                Tag = "stretch", BorderStyle = BorderStyle.FixedSingle
            };
            scroller.Controls.Add(chart);
            output.Controls.Add(scroller);

            AddHeading("Queue Length Graph (customers waiting)");
            output.Controls.Add(new QueueLengthChart(r, s.OutputUnit)
            {
                Font = Font, Tag = "stretch", BorderStyle = BorderStyle.FixedSingle
            });

            ShowUtilization(s, r);
            ShowAverages(s, r);
            if (s.UsesPriority) ShowPriorityAverages(s, r);

            output.ResumeLayout();
            ResizeOutput();
        }

        private void ShowArrivalTable(SimulationSettings s, SimulationResult r)
        {
            bool exponentialArrival = s.Arrival.Type == DistributionType.Exponential;
            string serviceName = "Random " + s.Service.Type + " Service Time (" + s.Service.Unit + "s)";
            double arrivalFactor = SimulationEngine.SecondsPer(s.Arrival.Unit);

            List<string> headers = new List<string> { "S.No" };
            if (exponentialArrival)
            {
                headers.Add("Cumulative Probability");
                headers.Add("Cumulative Probability Lookup");
                headers.Add("No. of " + s.Arrival.Unit + "s Between Arrivals");
                headers.Add("Random Exponential Interarrival");
                headers.Add("Poisson Random Arrival");
            }
            else
            {
                headers.Add("Random Uniform Interarrival (" + s.Arrival.Unit + "s)");
                headers.Add("Arrival (" + s.Arrival.Unit + "s)");
            }
            headers.Add(serviceName);

            AddHeading(exponentialArrival
                ? "Table 1: Arrivals and Service Times   (Poisson λ = " + N(s.Arrival.Mean) + ")"
                : "Table 1: Arrivals and Service Times");

            DataGridView grid = NewGrid(headers.ToArray());
            // With Exponential interarrival, there is one lookup row for each customer
            for (int i = 0; i < r.Customers.Count; i++)
            {
                List<object> cells = new List<object> { i + 1 };
                if (exponentialArrival)
                {
                    LookupRow l = r.Lookup[i];
                    cells.Add(l.Cumulative.ToString("0.0000", CultureInfo.InvariantCulture));
                    cells.Add(i == 0 ? "0" : l.LookupLower.ToString("0.0000", CultureInfo.InvariantCulture));
                    cells.Add(l.Minutes);
                }

                Customer c = r.Customers[i];
                cells.Add(N(c.InterArrival / arrivalFactor));
                cells.Add(N(c.Arrival / arrivalFactor));
                cells.Add(c.ServiceCalculation);
                grid.Rows.Add(cells.ToArray());
            }
            FinishGrid(grid);
            grid.Columns[grid.Columns.Count - 1].FillWeight = 220;
        }

        private void ShowScheduleTable(SimulationSettings s, SimulationResult r)
        {
            double f = SimulationEngine.SecondsPer(s.OutputUnit);
            AddHeading("Table 2: Simulation Results (time in " + s.OutputUnit + "s)");

            DataGridView grid = NewGrid("P#", "Arrival Time", "Service Time", "Priority", "Start Time",
                "End Time", "Turnaround Time", "Wait Time", "Response Time");

            foreach (Customer c in r.Customers)
                grid.Rows.Add("P" + c.Id, N(c.Arrival / f), N(c.Service / f), c.Priority,
                    N(c.Start / f), N(c.End / f), N(c.Turnaround / f), N(c.Wait / f), N(c.Response / f));

            int total = grid.Rows.Add("Total", "", N(r.Customers.Sum(c => c.Service) / f), "", "", "",
                N(r.Customers.Sum(c => c.Turnaround) / f),
                N(r.Customers.Sum(c => c.Wait) / f),
                N(r.Customers.Sum(c => c.Response) / f));
            grid.Rows[total].DefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
            grid.Columns[3].Visible = s.UsesPriority;
            FinishGrid(grid);
        }

        private void ShowUtilization(SimulationSettings s, SimulationResult r)
        {
            double f = SimulationEngine.SecondsPer(s.OutputUnit);
            long totalService = r.Customers.Sum(c => c.Service);

            AddHeading("Server Utilization");
            DataGridView grid = NewGrid("Server", "Busy Time",
                "Workload Share % (Busy / Total Service Time)");

            for (int i = 0; i < r.BusyTime.Length; i++)
                grid.Rows.Add("Server " + (i + 1), N(r.BusyTime[i] / f),
                    (100.0 * r.BusyTime[i] / totalService).ToString("0.00", CultureInfo.InvariantCulture) + " %");
            FinishGrid(grid);

            double overall = 100.0 * totalService / ((double)r.Makespan * s.Servers);
            AddText("Overall Server Utilization = " + overall.ToString("0.00", CultureInfo.InvariantCulture) + " %    (Total Simulation Time = "
                    + N(r.Makespan / f) + " " + s.OutputUnit + "s)");

            AddHeading("Server Utilization Graph (Busy / Total Service Time)");
            output.Controls.Add(new UtilizationChart(r)
            {
                Font = Font, Tag = "stretch", BorderStyle = BorderStyle.FixedSingle
            });
        }

        private void ShowAverages(SimulationSettings s, SimulationResult r)
        {
            double f = SimulationEngine.SecondsPer(s.OutputUnit);
            List<Customer> list = r.Customers;

            AddHeading("Averages (" + s.OutputUnit + "s, " + list.Count + " customers)");
            DataGridView grid = NewGrid("Measure", "Average");
            grid.Rows.Add("Average Turnaround Time", N(list.Average(c => c.Turnaround) / f));
            grid.Rows.Add("Average Response Time", N(list.Average(c => c.Response) / f));
            grid.Rows.Add("Average Wait Time", N(list.Average(c => c.Wait) / f));
            grid.Rows.Add("Average Interarrival Time", N(list.Average(c => c.InterArrival) / f));
            grid.Rows.Add("Average Service Time", N(list.Average(c => c.Service) / f));
            FinishGrid(grid);
        }

        private void ShowPriorityAverages(SimulationSettings s, SimulationResult r)
        {
            double f = SimulationEngine.SecondsPer(s.OutputUnit);
            AddHeading("Priority-wise Averages (" + s.OutputUnit + "s)   1 = highest priority");

            DataGridView grid = NewGrid("Priority", "Customers", "Avg Turnaround Time", "Avg Wait Time",
                "Avg Response Time", "Avg Service Time", "Avg Interarrival Time");

            for (int p = 1; p <= 3; p++)
            {
                List<Customer> group = r.Customers.Where(c => c.Priority == p).ToList();
                if (group.Count == 0)
                {
                    grid.Rows.Add(p, 0, "-", "-", "-", "-", "-");
                    continue;
                }
                grid.Rows.Add(p, group.Count,
                    N(group.Average(c => c.Turnaround) / f),
                    N(group.Average(c => c.Wait) / f),
                    N(group.Average(c => c.Response) / f),
                    N(group.Average(c => c.Service) / f),
                    N(group.Average(c => c.InterArrival) / f));
            }
            FinishGrid(grid);
        }

        // ---------------- Output helpers ----------------

        private void AddHeading(string text)
        {
            output.Controls.Add(new Label
            {
                Text = text, AutoSize = true, Margin = new Padding(3, 16, 3, 6),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            });
        }

        private void AddText(string text)
        {
            output.Controls.Add(new Label
            {
                Text = text, AutoSize = true, Margin = new Padding(3, 6, 3, 3),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });
        }

        private DataGridView NewGrid(params string[] headers)
        {
            DataGridView grid = new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, BackgroundColor = Color.White, Tag = "stretch",
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 52
            };
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (string h in headers)
            {
                int index = grid.Columns.Add("col" + grid.Columns.Count, h);
                grid.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            output.Controls.Add(grid);
            return grid;
        }

        private static void FinishGrid(DataGridView grid)
        {
            int height = grid.ColumnHeadersHeight + grid.Rows.Count * grid.RowTemplate.Height + 3;
            grid.Height = Math.Min(height, 450);   // long tables scroll inside the grid
            grid.ClearSelection();
        }

        private void ResizeOutput()
        {
            int width = Math.Max(600, output.ClientSize.Width - 40);
            foreach (Control c in output.Controls)
                if ((c.Tag as string) == "stretch") c.Width = width;
        }
    }
}