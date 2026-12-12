using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CarWashManagementSystem
{
    internal sealed class ReportChartControl : Control
    {
        private readonly string heading;
        private List<KeyValuePair<string, decimal>> values = new List<KeyValuePair<string, decimal>>();

        internal ReportChartControl(string heading)
        {
            this.heading = heading;
            BackColor = Color.White;
            ForeColor = Color.FromArgb(50, 61, 71);
            Font = new Font("Century Gothic", 8.25F, FontStyle.Regular);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        internal void SetData(IEnumerable<KeyValuePair<string, decimal>> data)
        {
            values = data == null
                ? new List<KeyValuePair<string, decimal>>()
                : data.Where(item => item.Value >= 0m).OrderByDescending(item => item.Value).Take(8).ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (Brush textBrush = new SolidBrush(ForeColor))
            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 236)))
            using (Brush barBrush = new SolidBrush(Color.FromArgb(17, 170, 200)))
            using (Brush valueBrush = new SolidBrush(Color.FromArgb(75, 85, 95)))
            using (Font titleFont = new Font(Font, FontStyle.Bold))
            {
                graphics.DrawString(heading, titleFont, textBrush, 12, 8);
                if (values.Count == 0)
                {
                    graphics.DrawString("No data for the selected date range.", Font, valueBrush, 12, 38);
                    return;
                }

                const int left = 48;
                const int right = 14;
                const int top = 32;
                const int bottom = 30;
                int chartWidth = Math.Max(1, ClientSize.Width - left - right);
                int chartHeight = Math.Max(1, ClientSize.Height - top - bottom);
                float baseline = top + chartHeight;
                graphics.DrawLine(gridPen, left, baseline, ClientSize.Width - right, baseline);
                decimal max = Math.Max(1m, values.Max(item => item.Value));
                int slot = Math.Max(1, chartWidth / values.Count);
                int barWidth = Math.Max(8, Math.Min(42, slot * 2 / 3));

                for (int i = 0; i < values.Count; i++)
                {
                    KeyValuePair<string, decimal> item = values[i];
                    float barHeight = (float)(item.Value / max) * Math.Max(1, chartHeight - 20);
                    int x = left + i * slot + (slot - barWidth) / 2;
                    float y = baseline - barHeight;
                    graphics.FillRectangle(barBrush, x, y, barWidth, barHeight);
                    string amount = item.Value.ToString("0.##");
                    SizeF amountSize = graphics.MeasureString(amount, Font);
                    graphics.DrawString(amount, Font, valueBrush, x + (barWidth - amountSize.Width) / 2, Math.Max(top, y - amountSize.Height - 1));

                    string label = item.Key ?? String.Empty;
                    int labelWidth = Math.Max(slot - 4, 1);
                    if (label.Length > 12) label = label.Substring(0, 11) + "…";
                    using (StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                        graphics.DrawString(label, Font, textBrush, new RectangleF(left + i * slot, baseline + 4, labelWidth, bottom - 4), centered);
                }
            }
        }
    }
}
