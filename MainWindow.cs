using System;
using System.Drawing;
using System.Windows.Forms;

namespace QueueSuite
{
    public class MainWindow : Form
    {
        private readonly TabControl tabs = new TabControl();
        private readonly MultiServerCalculator.Form1 calculator = new MultiServerCalculator.Form1();
        private readonly QueueSimulator.MainForm simulator = new QueueSimulator.MainForm();

        public MainWindow()
        {
            Text = "Queue Calculator & Simulator";
            Width = 1300;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            tabs.Dock = DockStyle.Fill;

            TabPage calcPage = new TabPage("Queue Calculator");
            calculator.Dock = DockStyle.Fill;
            calcPage.Controls.Add(calculator);

            TabPage simPage = new TabPage("Queue Simulation");
            simulator.Dock = DockStyle.Fill;
            simPage.Controls.Add(simulator);

            tabs.TabPages.Add(calcPage);
            tabs.TabPages.Add(simPage);
            tabs.SelectedIndexChanged += delegate { UpdateAcceptButton(); };

            Controls.Add(tabs);
            UpdateAcceptButton();
        }

        // Enter runs the simulation only while the simulation tab is showing
        private void UpdateAcceptButton()
        {
            AcceptButton = tabs.SelectedIndex == 1 ? simulator.RunButton : null;
        }
    }
}
