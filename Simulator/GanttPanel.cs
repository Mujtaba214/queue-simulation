using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QueueSimulator
{
    public class GanttPanel : Panel
    {
        private const int LeftMargin = 80;
        private const int LaneHeight = 70;
        private const int BoxHeight = 38;

        private readonly SimulationResult result;
        private readonly double secondsPerUnit;
        private readonly double pixelsPerSecond;

        private static readonly Color[] Palette =
        {
            Color.LightSkyBlue, Color.LightGreen, Color.Khaki, Color.LightSalmon,
            Color.Plum, Color.PaleTurquoise, Color.LightPink, Color.Wheat
        };

        public GanttPanel(SimulationResult result, TimeUnit outputUnit)
        {
            this.result = result;
            secondsPerUnit = SimulationEngine.SecondsPer(outputUnit);
            DoubleBuffered = true;
            BackColor = Color.White;

            long makespan = Math.Max(1L, result.Makespan);
            long shortest = result.Gantt.Count > 0 ? result.Gantt.Min(g => g.To - g.From) : makespan;

            // Wide enough to label short blocks, but within the Windows control size limit
            double scale = Math.Max(900.0 / makespan, 34.0 / Math.Max(1L, shortest));
            pixelsPerSecond = Math.Min(scale, 30000.0 / makespan);

            Width = LeftMargin + (int)Math.Ceiling(makespan * pixelsPerSecond) + 80;
            Height = result.BusyTime.Length * LaneHeight + 10;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);

            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;
                center.FormatFlags = StringFormatFlags.NoWrap;

                for (int server = 0; server < result.BusyTime.Length; server++)
                {
                    int top = 8 + server * LaneHeight;
                    g.DrawString("Server " + (server + 1), Font, Brushes.Black,
                                 new RectangleF(0, top, LeftMargin, BoxHeight), center);

                    long cursor = 0;
                    float lastLabelRight = -1000;
                    DrawTime(g, 0, top, ref lastLabelRight);

                    List<GanttSegment> lane = result.Gantt.Where(x => x.Server == server)
                                                          .OrderBy(x => x.From).ToList();
                    foreach (GanttSegment seg in lane)
                    {
                        if (seg.From > cursor)
                        {
                            DrawBox(g, center, cursor, seg.From, top, "Idle", Color.Gainsboro);
                            DrawTime(g, seg.From, top, ref lastLabelRight);
                        }
                        DrawBox(g, center, seg.From, seg.To, top, "P" + seg.CustomerId,
                                Palette[(seg.CustomerId - 1) % Palette.Length]);
                        DrawTime(g, seg.To, top, ref lastLabelRight);
                        cursor = seg.To;
                    }

                    if (cursor < result.Makespan)
                    {
                        DrawBox(g, center, cursor, result.Makespan, top, "Idle", Color.Gainsboro);
                        DrawTime(g, result.Makespan, top, ref lastLabelRight);
                    }
                }
            }
        }

        private float X(long seconds)
        {
            return LeftMargin + (float)(seconds * pixelsPerSecond);
        }

        private void DrawBox(Graphics g, StringFormat center, long from, long to, int top, string text, Color color)
        {
            RectangleF box = new RectangleF(X(from), top, X(to) - X(from), BoxHeight);
            using (SolidBrush brush = new SolidBrush(color))
                g.FillRectangle(brush, box);
            g.DrawRectangle(Pens.Black, box.X, box.Y, box.Width, box.Height);
            if (box.Width >= g.MeasureString(text, Font).Width)
                g.DrawString(text, Font, Brushes.Black, box, center);
        }

        // Time labels that would overlap the previous one are skipped
        private void DrawTime(Graphics g, long seconds, int top, ref float lastRight)
        {
            string text = (seconds / secondsPerUnit).ToString("0.##", CultureInfo.InvariantCulture);
            float width = g.MeasureString(text, Font).Width;
            float left = X(seconds) - width / 2;
            if (left < lastRight) return;
            g.DrawString(text, Font, Brushes.Black, left, top + BoxHeight + 3);
            lastRight = left + width;
        }
    }
}
