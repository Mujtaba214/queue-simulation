using System;
using System.Drawing;
using System.Windows.Forms;

namespace MultiServerCalculator
{
    public partial class Form1 : UserControl
    {
        // Main controls
        private ComboBox cmbServerType = new ComboBox();
        private ComboBox cmbModel = new ComboBox();

        private ComboBox cmbArrivalDist = new ComboBox();
        private ComboBox cmbServiceDist = new ComboBox();

        private ComboBox cmbArrivalExpMode = new ComboBox();
        private ComboBox cmbServiceExpMode = new ComboBox();

        private ComboBox cmbArrivalUnit = new ComboBox();
        private ComboBox cmbServiceUnit = new ComboBox();
        private ComboBox cmbOutputUnit = new ComboBox();

        private TextBox txtServers = new TextBox();

        private TextBox txtArrivalValue = new TextBox();
        private TextBox txtArrivalVariance = new TextBox();
        private TextBox txtArrivalMin = new TextBox();
        private TextBox txtArrivalMax = new TextBox();

        private TextBox txtServiceValue = new TextBox();
        private TextBox txtServiceVariance = new TextBox();
        private TextBox txtServiceMin = new TextBox();
        private TextBox txtServiceMax = new TextBox();

        private TextBox txtResults = new TextBox();

        private Button btnCalculate = new Button();

        // Rows that will be shown or hidden
        private FlowLayoutPanel rowServers;

        private FlowLayoutPanel rowArrivalExpMode;
        private FlowLayoutPanel rowArrivalValue;
        private FlowLayoutPanel rowArrivalVariance;
        private FlowLayoutPanel rowArrivalMin;
        private FlowLayoutPanel rowArrivalMax;

        private FlowLayoutPanel rowServiceExpMode;
        private FlowLayoutPanel rowServiceValue;
        private FlowLayoutPanel rowServiceVariance;
        private FlowLayoutPanel rowServiceMin;
        private FlowLayoutPanel rowServiceMax;

        public Form1()
        {
            InitializeComponent();

            BuildInterface();
            UpdateFields();
        }

        private void BuildInterface()
        {
            Text = "Queue Calculator";
            Size = new Size(900, 900);

            FlowLayoutPanel mainPanel = new FlowLayoutPanel();

            mainPanel.Dock = DockStyle.Fill;
            mainPanel.FlowDirection = FlowDirection.TopDown;
            mainPanel.WrapContents = false;
            mainPanel.AutoScroll = true;
            mainPanel.Padding = new Padding(15);

            Controls.Add(mainPanel);

            Label heading = new Label();

            heading.Text = "QUEUE CALCULATOR";
            heading.Font = new Font("Arial", 18, FontStyle.Bold);
            heading.AutoSize = true;
            heading.Margin = new Padding(5, 5, 5, 15);

            mainPanel.Controls.Add(heading);

            // Server type
            cmbServerType.Items.AddRange(new object[]
            {
                "Single Server",
                "Multi Server"
            });

            cmbServerType.SelectedIndex = 0;

            AddRow(mainPanel, "Server Type:", cmbServerType);

            // Queue model
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;

            UpdateModelOptions();

            AddRow(mainPanel, "Queue Model:", cmbModel);

            // Number of servers
            txtServers.Text = "2";

            rowServers = AddRow(mainPanel, "Number of Servers:", txtServers);

            // Arrival distribution
            Label arrivalHeading = new Label();

            arrivalHeading.Text = "INTER-ARRIVAL TIME DISTRIBUTION";
            arrivalHeading.Font = new Font("Arial", 11, FontStyle.Bold);
            arrivalHeading.AutoSize = true;
            arrivalHeading.Margin = new Padding(5, 15, 5, 5);

            mainPanel.Controls.Add(arrivalHeading);

            cmbArrivalDist.Items.AddRange(new object[]
            {
                "Exponential",
                "Uniform",
                "Normal",
                "Gamma"
            });

            cmbArrivalDist.SelectedIndex = 0;

            AddRow(mainPanel, "Distribution:", cmbArrivalDist);

            cmbArrivalExpMode.Items.AddRange(new object[]
            {
                "Mean",
                "Rate"
            });

            cmbArrivalExpMode.SelectedIndex = 0;

            rowArrivalExpMode = AddRow(
                mainPanel,
                "Exponential Input:",
                cmbArrivalExpMode
            );

            txtArrivalValue.Text = "5";

            rowArrivalValue = AddRow(
                mainPanel,
                "Mean:",
                txtArrivalValue
            );

            txtArrivalVariance.Text = "1";

            rowArrivalVariance = AddRow(
                mainPanel,
                "Variance:",
                txtArrivalVariance
            );

            txtArrivalMin.Text = "2";

            rowArrivalMin = AddRow(
                mainPanel,
                "Minimum:",
                txtArrivalMin
            );

            txtArrivalMax.Text = "8";

            rowArrivalMax = AddRow(
                mainPanel,
                "Maximum:",
                txtArrivalMax
            );

            cmbArrivalUnit.Items.AddRange(new object[]
            {
                "Hour",
                "Minute",
                "Second"
            });

            cmbArrivalUnit.SelectedIndex = 0;

            AddRow(mainPanel, "Arrival Time Unit:", cmbArrivalUnit);

            // Service distribution
            Label serviceHeading = new Label();

            serviceHeading.Text = "SERVICE TIME DISTRIBUTION";
            serviceHeading.Font = new Font("Arial", 11, FontStyle.Bold);
            serviceHeading.AutoSize = true;
            serviceHeading.Margin = new Padding(5, 15, 5, 5);

            mainPanel.Controls.Add(serviceHeading);

            cmbServiceDist.Items.AddRange(new object[]
            {
                "Exponential",
                "Uniform",
                "Normal",
                "Gamma"
            });

            cmbServiceDist.SelectedIndex = 0;

            AddRow(mainPanel, "Distribution:", cmbServiceDist);

            cmbServiceExpMode.Items.AddRange(new object[]
            {
                "Mean",
                "Rate"
            });

            cmbServiceExpMode.SelectedIndex = 0;

            rowServiceExpMode = AddRow(
                mainPanel,
                "Exponential Input:",
                cmbServiceExpMode
            );

            txtServiceValue.Text = "3";

            rowServiceValue = AddRow(
                mainPanel,
                "Mean:",
                txtServiceValue
            );

            txtServiceVariance.Text = "1";

            rowServiceVariance = AddRow(
                mainPanel,
                "Variance:",
                txtServiceVariance
            );

            txtServiceMin.Text = "1";

            rowServiceMin = AddRow(
                mainPanel,
                "Minimum:",
                txtServiceMin
            );

            txtServiceMax.Text = "5";

            rowServiceMax = AddRow(
                mainPanel,
                "Maximum:",
                txtServiceMax
            );

            cmbServiceUnit.Items.AddRange(new object[]
            {
                "Hour",
                "Minute",
                "Second"
            });

            cmbServiceUnit.SelectedIndex = 0;

            AddRow(mainPanel, "Service Time Unit:", cmbServiceUnit);

            // Output unit
            cmbOutputUnit.Items.AddRange(new object[]
            {
                "Hour",
                "Minute",
                "Second"
            });

            cmbOutputUnit.SelectedIndex = 0;

            AddRow(mainPanel, "Output Time Unit:", cmbOutputUnit);

            // Calculate button
            btnCalculate.Text = "CALCULATE";
            btnCalculate.Width = 150;
            btnCalculate.Height = 40;
            btnCalculate.Font = new Font("Arial", 10, FontStyle.Bold);
            btnCalculate.Margin = new Padding(5, 15, 5, 15);

            btnCalculate.Click += BtnCalculate_Click;

            mainPanel.Controls.Add(btnCalculate);

            // Results
            Label resultsHeading = new Label();

            resultsHeading.Text = "RESULTS";
            resultsHeading.Font = new Font("Arial", 12, FontStyle.Bold);
            resultsHeading.AutoSize = true;
            resultsHeading.Margin = new Padding(5, 5, 5, 5);

            mainPanel.Controls.Add(resultsHeading);

            txtResults.Multiline = true;
            txtResults.ReadOnly = true;
            txtResults.WordWrap = true;
            txtResults.AcceptsReturn = true;
            txtResults.ScrollBars = ScrollBars.Vertical;
            txtResults.Width = 760;
            txtResults.Height = 350;
            txtResults.Font = new Font("Consolas", 10);
            txtResults.Margin = new Padding(5);

            mainPanel.Controls.Add(txtResults);

            // Events
            cmbServerType.SelectedIndexChanged += (s, e) =>
            {
                UpdateModelOptions();
                UpdateFields();
            };

            cmbArrivalDist.SelectedIndexChanged += (s, e) =>
            {
                UpdateFields();
            };

            cmbServiceDist.SelectedIndexChanged += (s, e) =>
            {
                UpdateFields();
            };

            cmbArrivalExpMode.SelectedIndexChanged += (s, e) =>
            {
                UpdateFields();
            };

            cmbServiceExpMode.SelectedIndexChanged += (s, e) =>
            {
                UpdateFields();
            };
        }

        private FlowLayoutPanel AddRow(
            FlowLayoutPanel parent,
            string labelText,
            Control input)
        {
            FlowLayoutPanel row = new FlowLayoutPanel();

            row.FlowDirection = FlowDirection.LeftToRight;
            row.WrapContents = false;
            row.AutoSize = true;
            row.Margin = new Padding(5);
            row.Padding = new Padding(0);

            Label label = new Label();

            label.Text = labelText;
            label.Width = 180;
            label.Height = 28;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Arial", 9);

            input.Width = 200;
            input.Height = 28;

            if (input is ComboBox combo)
            {
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            row.Controls.Add(label);
            row.Controls.Add(input);

            parent.Controls.Add(row);

            return row;
        }

        private void UpdateModelOptions()
        {
            cmbModel.Items.Clear();

            if (cmbServerType.Text == "Single Server")
            {
                cmbModel.Items.AddRange(new object[]
                {
                    "M/M/1",
                    "M/G/1",
                    "G/G/1"
                });

                rowServers?.Hide();
            }
            else
            {
                cmbModel.Items.AddRange(new object[]
                {
                    "M/M/c",
                    "M/G/c",
                    "G/G/c"
                });

                rowServers?.Show();
            }

            if (cmbModel.Items.Count > 0)
            {
                cmbModel.SelectedIndex = 0;
            }
        }

        private void UpdateFields()
        {
            string arrival = cmbArrivalDist.Text;
            string service = cmbServiceDist.Text;

            // Arrival distribution fields
            bool arrivalExponential = arrival == "Exponential";
            bool arrivalUniform = arrival == "Uniform";
            bool arrivalNormalOrGamma =
                arrival == "Normal" || arrival == "Gamma";

            rowArrivalExpMode.Visible = arrivalExponential;

            // FIX: Mean is shown for Exponential, Normal and Gamma.
            rowArrivalValue.Visible =
                arrivalExponential || arrivalNormalOrGamma;

            rowArrivalVariance.Visible = arrivalNormalOrGamma;

            rowArrivalMin.Visible = arrivalUniform;
            rowArrivalMax.Visible = arrivalUniform;

            if (arrivalExponential)
            {
                rowArrivalValue.Controls[0].Text =
                    cmbArrivalExpMode.Text + ":";
            }
            else
            {
                rowArrivalValue.Controls[0].Text = "Mean:";
            }

            // Service distribution fields
            bool serviceExponential = service == "Exponential";
            bool serviceUniform = service == "Uniform";
            bool serviceNormalOrGamma =
                service == "Normal" || service == "Gamma";

            rowServiceExpMode.Visible = serviceExponential;

            // FIX: Mean is shown for Exponential, Normal and Gamma.
            rowServiceValue.Visible =
                serviceExponential || serviceNormalOrGamma;

            rowServiceVariance.Visible = serviceNormalOrGamma;

            rowServiceMin.Visible = serviceUniform;
            rowServiceMax.Visible = serviceUniform;

            if (serviceExponential)
            {
                rowServiceValue.Controls[0].Text =
                    cmbServiceExpMode.Text + ":";
            }
            else
            {
                rowServiceValue.Controls[0].Text = "Mean:";
            }

            // Server count
            rowServers.Visible = cmbServerType.Text == "Multi Server";
        }

        private double ReadNumber(TextBox box, string fieldName)
        {
            if (!double.TryParse(box.Text, out double value) ||
                double.IsNaN(value) ||
                double.IsInfinity(value) ||
                value <= 0)
            {
                throw new Exception(
                    fieldName + " must be a positive number."
                );
            }

            return value;
        }

        private double GetSecondsPerUnit(string unit)
        {
            switch (unit)
            {
                case "Hour":
                    return 3600;

                case "Minute":
                    return 60;

                default:
                    return 1;
            }
        }

        private double ConvertTime(
            double value,
            string fromUnit,
            string toUnit)
        {
            return value *
                   GetSecondsPerUnit(fromUnit) /
                   GetSecondsPerUnit(toUnit);
        }

        private double ConvertVariance(
            double variance,
            string fromUnit,
            string toUnit)
        {
            double factor =
                GetSecondsPerUnit(fromUnit) /
                GetSecondsPerUnit(toUnit);

            return variance * factor * factor;
        }

        private (double mean, double variance) GetDistribution(
            string distribution,
            ComboBox exponentialMode,
            TextBox valueBox,
            TextBox varianceBox,
            TextBox minBox,
            TextBox maxBox,
            string unit,
            string outputUnit)
        {
            double mean;
            double variance;

            if (distribution == "Exponential")
            {
                double value = ReadNumber(
                    valueBox,
                    exponentialMode.Text
                );

                if (exponentialMode.Text == "Rate")
                {
                    mean = 1.0 / value;
                }
                else
                {
                    mean = value;
                }

                variance = mean * mean;
            }
            else if (distribution == "Uniform")
            {
                double minimum = ReadNumber(minBox, "Minimum");
                double maximum = ReadNumber(maxBox, "Maximum");

                if (maximum <= minimum)
                {
                    throw new Exception(
                        "Maximum must be greater than Minimum."
                    );
                }

                mean = (minimum + maximum) / 2.0;

                variance =
                    Math.Pow(maximum - minimum, 2) / 12.0;
            }
            else if (distribution == "Normal" ||
                     distribution == "Gamma")
            {
                // Both Normal and Gamma require Mean and Variance.
                mean = ReadNumber(valueBox, "Mean");

                variance = ReadNumber(
                    varianceBox,
                    "Variance"
                );
            }
            else
            {
                throw new Exception("Invalid distribution.");
            }

            mean = ConvertTime(mean, unit, outputUnit);

            variance = ConvertVariance(
                variance,
                unit,
                outputUnit
            );

            return (mean, variance);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                txtResults.Clear();

                string outputUnit = cmbOutputUnit.Text;

                var arrival = GetDistribution(
                    cmbArrivalDist.Text,
                    cmbArrivalExpMode,
                    txtArrivalValue,
                    txtArrivalVariance,
                    txtArrivalMin,
                    txtArrivalMax,
                    cmbArrivalUnit.Text,
                    outputUnit
                );

                var service = GetDistribution(
                    cmbServiceDist.Text,
                    cmbServiceExpMode,
                    txtServiceValue,
                    txtServiceVariance,
                    txtServiceMin,
                    txtServiceMax,
                    cmbServiceUnit.Text,
                    outputUnit
                );

                double meanA = arrival.mean;
                double varA = arrival.variance;

                double meanS = service.mean;
                double varS = service.variance;

                double lambda = 1.0 / meanA;
                double mu = 1.0 / meanS;

                double ca2 = varA / (meanA * meanA);
                double cs2 = varS / (meanS * meanS);

                // M/M models have exponential arrival and service times.
                if (cmbModel.Text.StartsWith("M/"))
                {
                    ca2 = 1.0;
                }

                if (cmbModel.Text.Contains("/M"))
                {
                    cs2 = 1.0;
                }

                string output = "";

                output += "QUEUE MODEL: " + cmbModel.Text;
                output += "\r\n\r\n";

                output += "OUTPUT TIME UNIT: " + outputUnit;
                output += "\r\n\r\n";

                output += "Arrival Rate (Lambda): " +
                    lambda.ToString("F4") + " per " + outputUnit;

                output += "\r\n\r\n";

                output += "Service Rate (Mu): " +
                    mu.ToString("F4") + " per " + outputUnit;

                output += "\r\n\r\n";

                output += "Mean Inter-arrival Time: " +
                    meanA.ToString("F4") + " " + outputUnit;

                output += "\r\n\r\n";

                output += "Mean Service Time: " +
                    meanS.ToString("F4") + " " + outputUnit;

                output += "\r\n\r\n";

                output += "Arrival Squared Coefficient of Variation: " +
                    ca2.ToString("F4");

                output += "\r\n\r\n";

                output += "Service Squared Coefficient of Variation: " +
                    cs2.ToString("F4");

                output += "\r\n\r\n";

                if (cmbServerType.Text == "Single Server")
                {
                    CalculateSingleServer(
                        lambda,
                        mu,
                        meanS,
                        ca2,
                        cs2,
                        ref output
                    );
                }
                else
                {
                    int servers = (int)ReadNumber(
                        txtServers,
                        "Number of Servers"
                    );

                    CalculateMultiServer(
                        lambda,
                        mu,
                        meanS,
                        ca2,
                        cs2,
                        servers,
                        ref output
                    );
                }

                txtResults.Text = output;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void CalculateSingleServer(
            double lambda,
            double mu,
            double meanS,
            double ca2,
            double cs2,
            ref string output)
        {
            double rho = lambda / mu;

            if (rho >= 1)
            {
                throw new Exception(
                    "The queue is unstable. Arrival rate must be less than service rate."
                );
            }

            double lq;

            if (cmbModel.Text == "M/M/1")
            {
                lq = (rho * rho) / (1.0 - rho);
            }
            else if (cmbModel.Text == "M/G/1")
            {
                lq =
                    (rho * rho * (1.0 + cs2)) /
                    (2.0 * (1.0 - rho));
            }
            else
            {
                // G/G/1 approximation
                lq =
                    (rho * rho *
                    (1.0 + cs2) *
                    (ca2 + rho * rho * cs2)) /
                    (2.0 * (1.0 - rho) *
                    (1.0 + rho * rho * cs2));
            }

            double wq = lq / lambda;
            double w = wq + meanS;
            double l = lambda * w;

            double idle = 1.0 - rho;

            output += "\r\n\r\n";
            output += "----- QUEUE RESULTS -----";

            output += "\r\n\r\n";
            output += "Server Utilization: " +
                (rho * 100).ToString("F2") + "%";

            output += "\r\n\r\n";
            output += "Server Idle Fraction: " +
                (idle * 100).ToString("F2") + "%";

            output += "\r\n\r\n";
            output += "Average Number in Queue (Lq): " +
                lq.ToString("F4");

            output += "\r\n\r\n";
            output += "Average Number in System (L): " +
                l.ToString("F4");

            output += "\r\n\r\n";
            output += "Average Waiting Time (Wq): " +
                wq.ToString("F4") + " " + cmbOutputUnit.Text;

            output += "\r\n\r\n";
            output += "Average Time in System (W): " +
                w.ToString("F4") + " " + cmbOutputUnit.Text;
        }

        private void CalculateMultiServer(
            double lambda,
            double mu,
            double meanS,
            double ca2,
            double cs2,
            int servers,
            ref string output)
        {
            if (servers < 1)
            {
                throw new Exception(
                    "Number of servers must be at least 1."
                );
            }

            double offeredLoad = lambda / mu;

            double rho = lambda / (servers * mu);

            if (rho >= 1)
            {
                throw new Exception(
                    "The queue is unstable. Arrival rate must be less than total service capacity."
                );
            }

            // Erlang C calculation for M/M/c
            double sum = 0;
            double term = 1;

            for (int n = 0; n < servers; n++)
            {
                if (n > 0)
                {
                    term *= offeredLoad / n;
                }

                sum += term;
            }

            double lastTerm =
                term * offeredLoad / servers;

            double p0 =
                1.0 /
                (sum + lastTerm / (1.0 - rho));

            double pWaitMMC =
                p0 * lastTerm / (1.0 - rho);

            double lqMMC =
                pWaitMMC * rho / (1.0 - rho);

            double wqMMC = lqMMC / lambda;

            double wq;
            double lq;
            double pWait;

            if (cmbModel.Text == "M/M/c")
            {
                wq = wqMMC;
                lq = lqMMC;
                pWait = pWaitMMC;
            }
            else
            {
                // Approximation for M/G/c and G/G/c
                double variabilityFactor =
                    (ca2 + cs2) / 2.0;

                wq = wqMMC * variabilityFactor;

                lq = lambda * wq;

                pWait = pWaitMMC;
            }

            double w = wq + meanS;
            double l = lambda * w;

            double idleCapacity = 1.0 - rho;

            double probabilityServerFree = 1.0 - pWait;

            output += "\r\n\r\n";
            output += "----- MULTI-SERVER QUEUE RESULTS -----";

            output += "\r\n\r\n";
            output += "Number of Servers: " + servers;

            output += "\r\n\r\n";
            output += "Server Utilization: " +
                (rho * 100).ToString("F2") + "%";

            output += "\r\n\r\n";
            output += "Fraction of Total Server Capacity Idle: " +
                (idleCapacity * 100).ToString("F2") + "%";

            output += "\r\n\r\n";
            output += "Probability of Zero Customers in System (P0): " +
                p0.ToString("F4");

            output += "\r\n\r\n";
            output += "Probability an Arrival Must Wait: " +
                pWait.ToString("F4");

            output += "\r\n\r\n";
            output += "Probability At Least One Server is Free: " +
                probabilityServerFree.ToString("F4");

            output += "\r\n\r\n";
            output += "Average Number in Queue (Lq): " +
                lq.ToString("F4");

            output += "\r\n\r\n";
            output += "Average Number in System (L): " +
                l.ToString("F4");

            output += "\r\n\r\n";
            output += "Average Waiting Time (Wq): " +
                wq.ToString("F4") + " " + cmbOutputUnit.Text;

            output += "\r\n\r\n";
            output += "Average Time in System (W): " +
                w.ToString("F4") + " " + cmbOutputUnit.Text;
        }
    }
}