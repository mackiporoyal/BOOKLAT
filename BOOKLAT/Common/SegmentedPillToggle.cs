#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Common
{
    public sealed class SegmentedPillToggle : Control
    {
        private string[] _segments = { "All", "Books", "Theses" };
        private int _selectedIndex;
        private int _hoveredIndex = -1;

        public event EventHandler? SelectedIndexChanged;

        public SegmentedPillToggle()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            Font = BooklatTheme.SmallBoldFont;
            Size = new Size(340, 36);
            Cursor = Cursors.Hand;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<string> Segments
        {
            get => _segments;
            set
            {
                _segments = value is { Count: > 0 } ? new List<string>(value).ToArray() : new[] { "All" };
                if (_selectedIndex >= _segments.Length) _selectedIndex = 0;
                Invalidate();
            }
        }

        [DefaultValue(0)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value < 0 || value >= _segments.Length || value == _selectedIndex)
                    return;

                _selectedIndex = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string SelectedText =>
            _segments.Length > 0 && _selectedIndex >= 0 && _selectedIndex < _segments.Length
                ? _segments[_selectedIndex]
                : string.Empty;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = GetSegmentAt(e.Location);
            if (idx != _hoveredIndex)
            {
                _hoveredIndex = idx;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            int idx = GetSegmentAt(e.Location);
            if (idx >= 0)
            {
                SelectedIndex = idx;
            }
        }

        private int GetSegmentAt(Point pt)
        {
            if (_segments.Length == 0 || !ClientRectangle.Contains(pt))
                return -1;

            float segWidth = (float)ClientSize.Width / _segments.Length;
            int idx = (int)(pt.X / segWidth);
            return Math.Clamp(idx, 0, _segments.Length - 1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color borderColor = Color.FromArgb(208, 215, 226);
            var bounds = new RectangleF(0.5f, 0.5f, ClientSize.Width - 1f, ClientSize.Height - 1f);
            float radius = bounds.Height;

            using GraphicsPath pillPath = CreatePillPath(bounds, radius);

            using (var bgBrush = new SolidBrush(BooklatTheme.Surface))
            {
                g.FillPath(bgBrush, pillPath);
            }

            g.SetClip(pillPath);

            float segWidth = bounds.Width / _segments.Length;
            for (int i = 0; i < _segments.Length; i++)
            {
                var segRect = new RectangleF(bounds.X + i * segWidth, bounds.Y, segWidth, bounds.Height);
                bool isSelected = i == _selectedIndex;
                bool isHovered = i == _hoveredIndex && !isSelected;

                if (isSelected)
                {
                    using var activeBrush = new SolidBrush(BooklatTheme.Primary);
                    g.FillRectangle(activeBrush, segRect);
                }
                else if (isHovered)
                {
                    using var hoverBrush = new SolidBrush(BooklatTheme.SurfaceSubtle);
                    g.FillRectangle(hoverBrush, segRect);
                }

                if (i > 0)
                {
                    using var divPen = new Pen(borderColor, 1f);
                    g.DrawLine(divPen, segRect.Left, bounds.Top, segRect.Left, bounds.Bottom);
                }

                Color textColor = isSelected ? Color.White : BooklatTheme.Primary;
                TextRenderer.DrawText(
                    g,
                    _segments[i],
                    Font,
                    Rectangle.Round(segRect),
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            g.ResetClip();

            using var borderPen = new Pen(borderColor, 1f);
            g.DrawPath(borderPen, pillPath);
        }

        private static GraphicsPath CreatePillPath(RectangleF rect, float diameter)
        {
            var path = new GraphicsPath();
            float d = Math.Min(diameter, Math.Min(rect.Width, rect.Height));
            var arc = new RectangleF(rect.Location, new SizeF(d, d));

            path.AddArc(arc, 90, 180);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 180);
            path.CloseFigure();
            return path;
        }
    }
}