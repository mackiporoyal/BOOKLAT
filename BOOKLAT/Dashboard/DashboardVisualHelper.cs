#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Dashboard
{
    internal static class DashboardVisualHelper
    {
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