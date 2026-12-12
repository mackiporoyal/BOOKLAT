#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Dashboard
{
    internal sealed class DashboardVisualHelper
    {
        private readonly Dictionary<Control, (Color Color, float Thickness)> _cardOutlines = new();

        public void ApplyCardOutline(Control target, Color borderColor, float thickness)
        {
            _cardOutlines[target] = (borderColor, thickness);
            target.Paint -= CardOutline_Paint;
            target.Paint += CardOutline_Paint;
            target.Invalidate();
        }

        private void CardOutline_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control c || !_cardOutlines.TryGetValue(c, out var outline)) return;

            float inset = outline.Thickness / 2F;
            using Pen pen = new(outline.Color, outline.Thickness);
            e.Graphics.DrawRectangle(
                pen,
                inset,
                inset,
                Math.Max(1F, c.Width - outline.Thickness),
                Math.Max(1F, c.Height - outline.Thickness));
        }

        public static PictureBox CreateCoverBox(string? coverPath, string text, Point location, Size size)
        {
            PictureBox box = new()
            {
                Location = location,
                Size = size,
                BackColor = BooklatTheme.Canvas,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            if (!string.IsNullOrWhiteSpace(coverPath) && File.Exists(coverPath))
            {
                box.ImageLocation = coverPath;
            }
            else if (!string.IsNullOrWhiteSpace(text))
            {
                box.Controls.Add(new Label
                {
                    Text = text,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = BooklatTheme.Primary,
                    BackColor = Color.Transparent
                });
            }

            return box;
        }

        public static Panel CreateDivider(int width, int y) => new()
        {
            BackColor = BooklatTheme.BorderWarm,
            Location = new Point(0, Math.Max(0, y)),
            Size = new Size(Math.Max(80, width), 2),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };

        public static void ClearChildren(Control host)
        {
            for (int i = host.Controls.Count - 1; i >= 0; i--)
            {
                Control c = host.Controls[i];
                host.Controls.RemoveAt(i);
                DisposeControlTree(c);
            }
        }

        public static void DisposeControlTree(Control control)
        {
            foreach (Control child in control.Controls.Cast<Control>().ToList())
            {
                DisposeControlTree(child);
            }

            if (control is PictureBox pb && pb.Image != null)
            {
                Image img = pb.Image;
                pb.Image = null;
                img.Dispose();
            }

            control.Dispose();
        }
    }
}