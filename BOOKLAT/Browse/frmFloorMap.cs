#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Common
{
    public partial class frmFloorMap : Form
    {
        private readonly string _bookTitle;
        private readonly string _sectionName;
        private readonly string _detailsText;
        private readonly bool _hideSectionWordInHeader;

        public frmFloorMap(string bookTitle, string sectionName, string detailsText = "")
        {
            InitializeComponent();
            AutoScaleMode = AutoScaleMode.None;
            Text = "BOOKLAT — Library Floor Map";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 760);
            ClientSize = new Size(1080, 920);
            BooklatTheme.ApplyCanvas(this);

            _bookTitle = string.IsNullOrWhiteSpace(bookTitle) ? "Selected Item" : bookTitle.Trim();
            _sectionName = string.IsNullOrWhiteSpace(sectionName) ? "Circulation" : sectionName.Trim();
            _detailsText = (detailsText ?? string.Empty).Trim();

            // Keep _sectionName as "Computer" so the Computer zone is highlighted on the map,
            // while hiding the word "Computer" from the top header/badge for thesis items.
            _hideSectionWordInHeader = string.Equals(_sectionName, "Computer", StringComparison.OrdinalIgnoreCase);

            _lblKicker.Text = "STI COLLEGE BALAGTAS • LIBRARY FLOOR PLAN";
            _lblBookTitle.Text = _bookTitle;

            _lblSectionBadge.Visible = !_hideSectionWordInHeader;
            _lblSectionBadge.Text = _sectionName;

            if (_hideSectionWordInHeader)
            {
                _lblSubtitle.Text = string.IsNullOrWhiteSpace(_detailsText)
                    ? "Digital archive terminal"
                    : _detailsText;
                _lblFooterNote.Text = "Gold highlight marks the archive terminal section on the floor plan.";
            }
            else
            {
                _lblSubtitle.Text = string.IsNullOrWhiteSpace(_detailsText)
                    ? $"Highlighted zone: {_sectionName}"
                    : $"Highlighted zone: {_sectionName} • {_detailsText}";
                _lblFooterNote.Text = "Gold highlight marks the section where this book is shelved.";
            }

            _pnlMapSurface.Paint += PnlMapSurface_Paint;
            _btnClose.Click += (_, _) => Close();
            Resize += (_, _) => LayoutMapDialog();
            Load += (_, _) => LayoutMapDialog();
        }

        private void LayoutMapDialog()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            int footerH = 62;
            int headerH = 104;
            int mapTop = headerH + 8;
            int mapH = Math.Max(360, h - mapTop - footerH - 12);
            int mapW = Math.Max(520, w - 32);

            _pnlHeader.Location = new Point(0, 0);
            _pnlHeader.Size = new Size(w, headerH);

            if (_lblSectionBadge.Visible)
            {
                _lblSectionBadge.Location = new Point(Math.Max(220, w - _lblSectionBadge.Width - 20), 34);
                _lblBookTitle.MaximumSize = new Size(Math.Max(220, _lblSectionBadge.Left - _lblBookTitle.Left - 14), 38);
            }
            else
            {
                _lblBookTitle.MaximumSize = new Size(Math.Max(220, w - _lblBookTitle.Left - 24), 38);
            }

            _lblSubtitle.Location = new Point(20, 74);
            _lblSubtitle.Size = new Size(Math.Max(240, w - 40), 22);

            _pnlMapFrame.Location = new Point(16, mapTop);
            _pnlMapFrame.Size = new Size(mapW, mapH);

            _pnlMapSurface.Location = new Point(12, 12);
            _pnlMapSurface.Size = new Size(Math.Max(300, mapW - 24), Math.Max(260, mapH - 24));
            _pnlMapSurface.Invalidate();

            int footerTop = h - footerH;
            _pnlFooter.Location = new Point(0, footerTop);
            _pnlFooter.Size = new Size(w, footerH);

            _btnClose.Location = new Point(w - _btnClose.Width - 20, 13);
            _lblFooterNote.Location = new Point(20, 20);
            _lblFooterNote.Size = new Size(Math.Max(240, _btnClose.Left - 36), 24);
        }

        private bool IsZoneHighlighted(string zoneKey)
        {
            string s = _sectionName.ToLowerInvariant();
            return zoneKey switch
            {
                "computer" => s.Contains("computer") || s.Contains("thesis") || s.Contains("archive"),
                "filipiniana" => s.Contains("filipiniana"),
                "reserved" => s.Contains("reserved") || s.Contains("reference"),
                _ => s.Contains("circulation") || (!s.Contains("computer") && !s.Contains("filipiniana") && !s.Contains("reserved") && !s.Contains("reference"))
            };
        }

        private void PnlMapSurface_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = _pnlMapSurface.Width;
            int h = _pnlMapSurface.Height;

            Color bgNavy = Color.FromArgb(14, 34, 72);
            Color gridLine = Color.FromArgb(24, 52, 102);
            Color blockNavy = Color.FromArgb(22, 50, 102);
            Color blockBorder = Color.FromArgb(46, 84, 148);
            Color highlightGold = BooklatTheme.AccentGold;
            Color highlightBorder = Color.FromArgb(245, 198, 56);

            g.Clear(bgNavy);

            // Subtle architectural grid
            const int gridStep = 36;
            using var gridPen = new Pen(gridLine, 1f);
            for (int x = 0; x <= w; x += gridStep)
            {
                g.DrawLine(gridPen, x, 0, x, h);
            }
            for (int y = 0; y <= h; y += gridStep)
            {
                g.DrawLine(gridPen, 0, y, w, y);
            }

            int pad = 16;
            int gap = 14;
            int innerW = Math.Max(300, w - pad * 2);
            int innerH = Math.Max(240, h - pad * 2);

            int leftColW = (int)(innerW * 0.25);
            int rightColW = (int)(innerW * 0.22);
            int centerColW = Math.Max(140, innerW - leftColW - rightColW - gap * 2);

            int topRowH = Math.Max(84, (int)(innerH * 0.20));
            int bottomRowH = Math.Max(78, (int)(innerH * 0.16));
            int midRowH = Math.Max(110, innerH - topRowH - bottomRowH - gap * 2);

            int leftX = pad;
            int centerX = leftX + leftColW + gap;
            int rightX = centerX + centerColW + gap;

            int topY = pad;
            int midY = topY + topRowH + gap;
            int botY = midY + midRowH + gap;

            // 1. Left Circulation block
            var rectLeftCirc = new Rectangle(leftX, topY, leftColW, (int)(midRowH * 0.72));
            DrawZoneBlock(g, rectLeftCirc, "Circulation", IsZoneHighlighted("circulation"), blockNavy, blockBorder, highlightGold, highlightBorder);
            DrawShelfTicks(g, new Rectangle(rectLeftCirc.X + 14, rectLeftCirc.Bottom - 20, rectLeftCirc.Width - 28, 10), 5, IsZoneHighlighted("circulation"));

            // 2. Top Circulation block
            var rectTopCirc = new Rectangle(centerX, topY, centerColW + gap + rightColW, topRowH);
            DrawZoneBlock(g, rectTopCirc, "Circulation", IsZoneHighlighted("circulation"), blockNavy, blockBorder, highlightGold, highlightBorder);
            DrawShelfTicks(g, new Rectangle(rectTopCirc.X + 14, rectTopCirc.Bottom - 20, rectTopCirc.Width - 28, 10), 14, IsZoneHighlighted("circulation"));

            // 3. Filipiniana block
            int filTop = rectLeftCirc.Bottom + gap;
            var rectFilipiniana = new Rectangle(leftX, filTop, leftColW, Math.Max(70, (midY + midRowH) - filTop - (int)(bottomRowH * 1.15) - gap));
            DrawZoneBlock(g, rectFilipiniana, "Filipiniana", IsZoneHighlighted("filipiniana"), blockNavy, blockBorder, highlightGold, highlightBorder);
            DrawShelfTicks(g, new Rectangle(rectFilipiniana.X + 14, rectFilipiniana.Bottom - 20, rectFilipiniana.Width - 28, 10), 5, IsZoneHighlighted("filipiniana"));

            // 4. Computer block (bottom-left)
            int compTop = rectFilipiniana.Bottom + gap;
            var rectComputer = new Rectangle(leftX, compTop, leftColW, Math.Max(84, (botY + bottomRowH) - compTop));
            DrawZoneBlock(g, rectComputer, "Computer", IsZoneHighlighted("computer"), blockNavy, blockBorder, highlightGold, highlightBorder);

            // 5. Reading area (center)
            var rectReading = new Rectangle(centerX, midY, centerColW, midRowH);
            using var dashPen = new Pen(Color.FromArgb(72, 118, 196), 1.2f) { DashStyle = DashStyle.Dash };
            g.DrawRectangle(dashPen, rectReading);
            using var lblBrush = new SolidBrush(Color.White);
            using var lblFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            g.DrawString("Reading area", lblFont, lblBrush, rectReading.X + 14, rectReading.Y + 12);
            DrawReadingTables(g, new Rectangle(rectReading.X + 14, rectReading.Y + 40, rectReading.Width - 28, rectReading.Height - 54));

            // 6. Right Reserved block
            var rectRightReserved = new Rectangle(rightX, midY, rightColW, midRowH);
            DrawZoneBlock(g, rectRightReserved, "Reserved", IsZoneHighlighted("reserved"), blockNavy, blockBorder, highlightGold, highlightBorder);

            // 7. Bottom row: Reserved, Librarian, Entrance
            int entranceW = Math.Max(92, (int)(rightColW * 0.85));
            int librarianW = Math.Max(86, (int)(rightColW * 0.72));
            int botGap = 10;
            int botReservedW = Math.Max(120, (centerX + centerColW + gap + rightColW) - centerX - librarianW - entranceW - botGap * 2);

            var rectBotReserved = new Rectangle(centerX, botY, botReservedW, bottomRowH);
            DrawZoneBlock(g, rectBotReserved, "Reserved", IsZoneHighlighted("reserved"), blockNavy, blockBorder, highlightGold, highlightBorder);
            DrawShelfTicks(g, new Rectangle(rectBotReserved.X + 12, rectBotReserved.Bottom - 18, rectBotReserved.Width - 24, 9), 8, IsZoneHighlighted("reserved"));

            var rectLibrarian = new Rectangle(rectBotReserved.Right + botGap, botY, librarianW, bottomRowH);
            using (var libBrush = new SolidBrush(Color.White))
            {
                g.FillRectangle(libBrush, rectLibrarian);
            }
            using var libFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            TextRenderer.DrawText(g, "Librarian", libFont, rectLibrarian, BooklatTheme.Primary, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            var rectEntrance = new Rectangle(rectLibrarian.Right + botGap, botY, entranceW, bottomRowH);
            using (var entBrush = new SolidBrush(Color.FromArgb(18, 42, 86)))
            using (var entPen = new Pen(blockBorder, 1f))
            {
                g.FillRectangle(entBrush, rectEntrance);
                g.DrawRectangle(entPen, rectEntrance);
            }
            TextRenderer.DrawText(g, "▼ Entrance", libFont, rectEntrance, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void DrawZoneBlock(
            Graphics g,
            Rectangle rect,
            string label,
            bool highlighted,
            Color normalFill,
            Color normalBorder,
            Color activeFill,
            Color activeBorder)
        {
            using var fillBrush = new SolidBrush(highlighted ? activeFill : normalFill);
            using var borderPen = new Pen(highlighted ? activeBorder : normalBorder, highlighted ? 2f : 1f);
            g.FillRectangle(fillBrush, rect);
            g.DrawRectangle(borderPen, rect);

            Color textColor = highlighted ? BooklatTheme.Primary : Color.White;
            using var textBrush = new SolidBrush(textColor);
            using var font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            g.DrawString(label, font, textBrush, rect.X + 14, rect.Y + 12);
        }

        private static void DrawShelfTicks(Graphics g, Rectangle area, int count, bool highlighted)
        {
            if (count <= 0 || area.Width <= count * 4) return;
            float step = (float)area.Width / count;
            float tickW = Math.Max(4f, step - 6f);
            using var brush = new SolidBrush(highlighted
                ? Color.FromArgb(170, 25, 42, 84)
                : Color.FromArgb(90, 86, 134, 212));

            for (int i = 0; i < count; i++)
            {
                float x = area.X + i * step;
                g.FillRectangle(brush, x, area.Y, tickW, area.Height);
            }
        }

        private static void DrawReadingTables(Graphics g, Rectangle area)
        {
            const int cols = 7;
            const int rows = 3;
            int hGap = 8;
            int vGap = 10;
            int cellW = Math.Max(14, (area.Width - hGap * (cols - 1)) / cols);
            int cellH = Math.Max(18, (area.Height - vGap * (rows - 1)) / rows);

            using var fill = new SolidBrush(Color.FromArgb(24, 54, 108));
            using var pen = new Pen(Color.FromArgb(52, 94, 164), 1f);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var cell = new Rectangle(area.X + c * (cellW + hGap), area.Y + r * (cellH + vGap), cellW, cellH);
                    g.FillRectangle(fill, cell);
                    g.DrawRectangle(pen, cell);
                }
            }
        }
    }
}