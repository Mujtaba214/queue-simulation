using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QueueSimulator
{
    // Step graph: number of customers waiting (not being served) over time
    public class QueueLengthChart : Panel
    {
        private const int LeftMargin = 65;
        private const int RightMargin = 30;
        private const int TopMargin = 15;
        private const int BottomMargin = 50;

        // Key = time in seconds, Value = queue length from that time until the next key
        private readonly SortedDictionary<long, int> points = new SortedDictionary<long, int>();
        private readonly long makespan;
        private readonly double secondsPerUnit;
        private readonly string unitName;

        public QueueLengthChart(SimulationResult result, TimeUnit outputUnit)
        {
            makespan = Math.Max(1L, result.Makespan);
            secondsPerUnit = SimulationEngine.SecondsPer(outputUnit);
            unitName = outputUnit + "s";
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Height = 280;

            SortedDictionary<long, int> changes = new SortedDictionary<long, int>();
            foreach (Customer c in result.Customers)
            {
                AddChange(changes, c.Arrival, 1);     // joins the system
                AddChange(changes, c.End, -1);        // leaves the system
            }
            foreach (GanttSegment g in result.Gantt)
            {
                AddChange(changes, g.From, -1);       // leaves the queue for a server
                AddChange(changes, g.To, 1);          // leaves the server (cancels out if finished)
            }

            int length = 0;
            foreach (KeyValuePair<long, int> change in changes)
            {
                length += change.Value;
                points[change.Key] = length;
            }
        }

        private static void AddChange(SortedDictionary<long, int> changes, long time, int amount)
        {
            int current;
            changes.TryGetValue(time, out current);
            changes[time] = current + amount;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            float width = Width - LeftMargin - RightMargin;
            float height = Height - TopMargin - BottomMargin;
            if (width <= 0 || height <= 0) return;
            float bottom = TopMargin + height;

            int highest = Math.Max(1, points.Count > 0 ? points.Values.Max() : 0);
            int yStep = (int)Math.Ceiling(highest / 5.0);
            int yTop = yStep * (int)Math.Ceiling(highest / (double)yStep);

            using (StringFormat center = new StringFormat())
            using (StringFormat right = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                right.Alignment = StringAlignment.Far;
                right.LineAlignment = StringAlignment.Center;

                // Horizontal grid lines and queue length labels
                for (int v = 0; v <= yTop; v += yStep)
                {
                    float y = bottom - height * v / yTop;
                    g.DrawLine(Pens.Gainsboro, LeftMargin, y, LeftMargin + width, y);
                    g.DrawString(v.ToString(), Font, Brushes.Black,
                                 new RectangleF(0, y - 10, LeftMargin - 8, 20), right);
                }

                // Time labels
                for (int i = 0; i <= 10; i++)
                {
                    float x = LeftMargin + width * i / 10;
                    string text = (makespan * i / 10.0 / secondsPerUnit).ToString("0.##", CultureInfo.InvariantCulture);
                    g.DrawLine(Pens.Black, x, bottom, x, bottom + 4);
                    g.DrawString(text, Font, Brushes.Black, new RectangleF(x - 35, bottom + 6, 70, 18), center);
                }

                // Step line
                List<PointF> line = new List<PointF>();
                float previousY = bottom;
                line.Add(new PointF(LeftMargin, bottom));
                foreach (KeyValuePair<long, int> p in points)
                {
                    float x = LeftMargin + (float)((double)p.Key / makespan * width);
                    float y = bottom - height * p.Value / yTop;
                    line.Add(new PointF(x, previousY));
                    line.Add(new PointF(x, y));
                    previousY = y;
                }
                using (Pen pen = new Pen(Color.SteelBlue, 2))
                {
                    pen.LineJoin = LineJoin.Round;
                    g.DrawLines(pen, line.ToArray());
                }

                g.DrawLine(Pens.Black, LeftMargin, TopMargin, LeftMargin, bottom);
                g.DrawLine(Pens.Black, LeftMargin, bottom, LeftMargin + width, bottom);

                g.DrawString("Time (" + unitName + ")", Font, Brushes.Black,
                             new RectangleF(LeftMargin, bottom + 26, width, 20), center);

                // Vertical axis title
                GraphicsState state = g.Save();
                g.TranslateTransform(8, TopMargin + height / 2);
                g.RotateTransform(-90);
                g.DrawString("Queue Length", Font, Brushes.Black, new RectangleF(-height / 2, 0, height, 20), center);
                g.Restore(state);
            }
        }
    }

    // Bar graph of the utilization percentage shown in the Server Utilization table
    public class UtilizationChart : Panel
    {
        private const int LeftMargin = 80;
        private const int RightMargin = 80;
        private const int RowHeight = 34;

        private readonly double[] percentages;

        public UtilizationChart(SimulationResult result)
        {
            double totalService = result.Customers.Sum(c => c.Service);
            percentages = result.BusyTime.Select(busy => 100.0 * busy / totalService).ToArray();
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Height = percentages.Length * RowHeight + 40;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            float width = Width - LeftMargin - RightMargin;
            if (width <= 0) return;
            float bottom = 8 + percentages.Length * RowHeight;

            using (StringFormat center = new StringFormat())
            using (StringFormat middle = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                middle.LineAlignment = StringAlignment.Center;

                for (int p = 0; p <= 100; p += 20)
                {
                    float x = LeftMargin + width * p / 100;
                    g.DrawLine(Pens.Gainsboro, x, 8, x, bottom);
                    g.DrawString(p.ToString(), Font, Brushes.Black, new RectangleF(x - 30, bottom + 5, 60, 18), center);
                }

                for (int i = 0; i < percentages.Length; i++)
                {
                    float top = 8 + i * RowHeight + 5;
                    float barWidth = (float)(width * percentages[i] / 100.0);

                    g.DrawString("Server " + (i + 1), Font, Brushes.Black,
                                 new RectangleF(8, top, LeftMargin - 8, 24), middle);
                    g.FillRectangle(Brushes.SteelBlue, LeftMargin, top, barWidth, 24);
                    g.DrawString(percentages[i].ToString("0.00", CultureInfo.InvariantCulture) + " %", Font,
                                 Brushes.Black, new RectangleF(LeftMargin + barWidth + 5, top, 75, 24), middle);
                }

                g.DrawLine(Pens.Black, LeftMargin, 8, LeftMargin, bottom);
                g.DrawLine(Pens.Black, LeftMargin, bottom, LeftMargin + width, bottom);
            }
        }
    }
}