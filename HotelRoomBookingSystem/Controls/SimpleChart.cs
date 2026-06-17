using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HotelRoomBookingSystem.Controls
{
    public enum ChartType { Bar, Pie }

    /// <summary>
    /// A self-contained chart control drawn with GDI+ (System.Drawing).
    /// It needs no external charting library, which keeps the project portable
    /// and makes every line easy to explain in the viva (Criterion 6: Charting).
    /// Set Title, Type and Data, then call Invalidate()/Refresh() to redraw.
    /// </summary>
    public class SimpleChart : UserControl
    {
        private readonly Color[] _palette =
        {
            Color.FromArgb(54, 122, 220),   // blue
            Color.FromArgb(67, 181, 129),   // green
            Color.FromArgb(240, 173, 78),   // amber
            Color.FromArgb(217, 83, 79),    // red
            Color.FromArgb(150, 111, 214),  // purple
            Color.FromArgb(91, 192, 222)    // cyan
        };

        public string Title { get; set; } = "Chart";
        public ChartType Type { get; set; } = ChartType.Bar;
        public Dictionary<string, double> Data { get; set; } = new Dictionary<string, double>();

        public SimpleChart()
        {
            // Reduce flicker for custom-painted controls.
            DoubleBuffered = true;
            BackColor = Color.White;
            Padding = new Padding(10);
        }

        public void SetData(string title, ChartType type, Dictionary<string, double> data)
        {
            Title = title;
            Type = type;
            Data = data ?? new Dictionary<string, double>();
            Invalidate(); // triggers a repaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var border = new Pen(Color.FromArgb(225, 225, 225)))
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

            // Title
            using (var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                g.DrawString(Title, titleFont, titleBrush, 12, 8);

            if (Data == null || Data.Count == 0)
            {
                using (var f = new Font("Segoe UI", 9f))
                    g.DrawString("No data to display", f, Brushes.Gray, 14, 36);
                return;
            }

            if (Type == ChartType.Bar)
                DrawBars(g);
            else
                DrawPie(g);
        }

        private void DrawBars(Graphics g)
        {
            int top = 40;
            int bottom = Height - 40;
            int left = 50;
            int right = Width - 20;
            int plotHeight = bottom - top;
            int plotWidth = right - left;
            if (plotHeight <= 0 || plotWidth <= 0) return;

            double max = 0;
            foreach (var v in Data.Values) if (v > max) max = v;
            if (max <= 0) max = 1;

            // Axes
            using (var axis = new Pen(Color.FromArgb(200, 200, 200)))
            {
                g.DrawLine(axis, left, top, left, bottom);
                g.DrawLine(axis, left, bottom, right, bottom);
            }

            int count = Data.Count;
            float slot = (float)plotWidth / count;
            float barWidth = slot * 0.6f;
            int i = 0;

            using (var labelFont = new Font("Segoe UI", 8f))
            using (var valueFont = new Font("Segoe UI", 8f, FontStyle.Bold))
            {
                foreach (var pair in Data)
                {
                    float barHeight = (float)(pair.Value / max) * (plotHeight - 10);
                    float x = left + i * slot + (slot - barWidth) / 2f;
                    float y = bottom - barHeight;

                    using (var brush = new SolidBrush(_palette[i % _palette.Length]))
                        g.FillRectangle(brush, x, y, barWidth, barHeight);

                    // value on top of the bar
                    string valueText = pair.Value.ToString("0.##");
                    SizeF vs = g.MeasureString(valueText, valueFont);
                    g.DrawString(valueText, valueFont, Brushes.DimGray,
                        x + barWidth / 2f - vs.Width / 2f, y - vs.Height - 1);

                    // category label under the axis
                    SizeF ls = g.MeasureString(pair.Key, labelFont);
                    g.DrawString(pair.Key, labelFont, Brushes.Black,
                        x + barWidth / 2f - ls.Width / 2f, bottom + 4);
                    i++;
                }
            }
        }

        private void DrawPie(Graphics g)
        {
            double total = 0;
            foreach (var v in Data.Values) total += v;
            if (total <= 0) return;

            int top = 45;
            int size = Math.Min(Width - 160, Height - top - 20);
            if (size < 20) size = 20;
            var rect = new Rectangle(20, top, size, size);

            float startAngle = 0f;
            int i = 0;
            int legendX = rect.Right + 20;
            int legendY = top;

            using (var legendFont = new Font("Segoe UI", 8.5f))
            {
                foreach (var pair in Data)
                {
                    float sweep = (float)(pair.Value / total) * 360f;
                    Color color = _palette[i % _palette.Length];

                    using (var brush = new SolidBrush(color))
                        g.FillPie(brush, rect, startAngle, sweep);
                    g.DrawPie(Pens.White, rect, startAngle, sweep);

                    // legend entry
                    using (var lb = new SolidBrush(color))
                        g.FillRectangle(lb, legendX, legendY, 12, 12);
                    double pct = pair.Value / total * 100.0;
                    g.DrawString(pair.Key + " (" + pct.ToString("0") + "%)",
                        legendFont, Brushes.Black, legendX + 18, legendY - 1);

                    startAngle += sweep;
                    legendY += 22;
                    i++;
                }
            }
        }
    }
}
