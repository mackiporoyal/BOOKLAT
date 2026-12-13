#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Common
{
    public static class LibraryFloorMapRenderer
    {
        public static void Draw(Graphics g, Rectangle bounds, string? activeSection)
        {
            if (bounds.Width <= 40 || bounds.Height <= 40)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;

            string section = (activeSection ?? "Circulation").Trim();

            Color outerNavy = Color.FromArgb(14, 29, 63);
            Color gridLine = Color.FromArgb(24, 43, 86);
            Color zoneFill = Color.FromArgb(23, 42, 82);
            Color zoneStroke = Color.FromArgb(115, 136, 178);
            Color shelfTick = Color.FromArgb(95, 113, 148);
            Color goldFill = Color.FromArgb(235, 178, 12);
            Color goldTick = Color.FromArgb(166, 122, 4);
            Color navyText = Color.FromArgb(14, 29, 63);

            g.Clear(outerNavy);

            using (Pen gridPen = new(gridLine, 1F))
            {
                const int step = 20;
                for (int gx = bounds.Left; gx <= bounds.Right; gx += step)
                {
                    g.DrawLine(gridPen, gx, bounds.Top, gx, bounds.Bottom);
                }
                for (int gy = bounds.Top; gy <= bounds.Bottom; gy += step)
                {
                    g.DrawLine(gridPen, bounds.Left, gy, bounds.Right, gy);
                }
            }

            int pad = 14;
            int gap = 10;
            int x0 = bounds.X + pad;
            int y0 = bounds.Y + pad;
            int totalW = bounds.Width - pad * 2;
            int totalH = bounds.Height - pad * 2;

            int leftW = Math.Max(92, (int)(totalW * 0.21));
            int rightW = Math.Max(96, (int)(totalW * 0.19));
            int centerX = x0 + leftW + gap;
            int rightX = x0 + totalW - rightW;
            int centerW = Math.Max(150, rightX - gap - centerX);

            int topBarH = Math.Max(42, (int)(totalH * 0.13));
            int bottomBarH = Math.Max(46, (int)(totalH * 0.13));
            int readingY = y0 + topBarH + gap;
            int readingH = Math.Max(120, totalH - topBarH - bottomBarH - gap * 2);

            // Top: Circulation bar
            DrawBlueprintZone(
                g,
                new Rectangle(centerX, y0, (rightX + rightW) - centerX, topBarH),
                "Circulation",
                dashed: false,
                isTarget: section.Contains("Circulation", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: true);

            // Left column: Circulation (top), Filipiniana (middle), Computer (bottom)
            int leftBlockGap = 10;
            int leftBlockH = Math.Max(54, (totalH - leftBlockGap * 2) / 3);
            int compY = y0 + (leftBlockH + leftBlockGap) * 2;
            int compH = Math.Max(54, (y0 + totalH) - compY);

            DrawBlueprintZone(
                g,
                new Rectangle(x0, y0, leftW, leftBlockH),
                "Circulation",
                dashed: false,
                isTarget: section.Contains("Circulation", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: true);

            DrawBlueprintZone(
                g,
                new Rectangle(x0, y0 + leftBlockH + leftBlockGap, leftW, leftBlockH),
                "Filipiniana",
                dashed: false,
                isTarget: section.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: true);

            DrawBlueprintZone(
                g,
                new Rectangle(x0, compY, leftW, compH),
                "Computer",
                dashed: false,
                isTarget: section.Contains("Computer", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: false);

            // Center: Reading area + desk grid
            Rectangle readingRect = new(centerX, readingY, centerW, readingH);
            DrawBlueprintZone(
                g,
                readingRect,
                "Reading area",
                dashed: true,
                isTarget: section.Contains("Reading", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: false);
            DrawReadingTables(g, readingRect, zoneStroke);

            // Right column: Tall Reserved block
            int rightH = Math.Max(120, (y0 + totalH - bottomBarH - gap) - readingY);
            DrawBlueprintZone(
                g,
                new Rectangle(rightX, readingY, rightW, rightH),
                "Reserved",
                dashed: false,
                isTarget: section.Contains("Reserved", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: false);

            // Bottom row: compressed Reserved + Librarian inside its prior footprint + full ▼ Entrance on the right
            int bottomY = y0 + totalH - bottomBarH;
            int priorReservedSpan = (centerX + centerW) - centerX;
            int libW = Math.Max(82, (int)(priorReservedSpan * 0.24));
            int compressedResW = Math.Max(96, priorReservedSpan - libW - gap);

            DrawBlueprintZone(
                g,
                new Rectangle(centerX, bottomY, compressedResW, bottomBarH),
                "Reserved",
                dashed: false,
                isTarget: section.Contains("Reserved", StringComparison.OrdinalIgnoreCase),
                zoneFill, zoneStroke, shelfTick, goldFill, goldTick, navyText,
                showBottomTicks: true);

            int libX = centerX + compressedResW + gap;
            Rectangle libRect = new(libX, bottomY, libW, bottomBarH);
            using (Pen dashPen = new(Color.White, 1.25F) { DashStyle = DashStyle.Dash })
            using (SolidBrush whiteBox = new(Color.White))
            using (SolidBrush darkText = new(navyText))
            {
                g.DrawRectangle(dashPen, libRect);
                int padBox = 5;
                Rectangle innerWhite = new(
                    libRect.X + padBox,
                    libRect.Y + padBox,
                    Math.Max(20, libRect.Width - padBox * 2),
                    Math.Max(18, libRect.Height - padBox * 2));
                g.FillRectangle(whiteBox, innerWhite);

                StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Librarian", BooklatTheme.SmallBoldFont, darkText, innerWhite, sf);
            }

            int entX = libX + libW + gap;
            int entW = Math.Max(96, (x0 + totalW) - entX);
            Rectangle entRect = new(entX, bottomY, entW, bottomBarH);
            using (Pen goldBorder = new(goldFill, 2.5F))
            using (SolidBrush entFill = new(Color.FromArgb(46, 52, 64)))
            {
                g.FillRectangle(entFill, entRect);
                g.DrawRectangle(goldBorder, entRect);

                StringFormat sf = new()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.None
                };
                g.DrawString("▼ Entrance", BooklatTheme.MapZoneFont, Brushes.White, entRect, sf);
            }
        }

        private static void DrawBlueprintZone(
            Graphics g,
            Rectangle rect,
            string label,
            bool dashed,
            bool isTarget,
            Color zoneFill,
            Color zoneStroke,
            Color shelfTick,
            Color goldFill,
            Color goldTick,
            Color navyText,
            bool showBottomTicks)
        {
            using SolidBrush bgBrush = new(isTarget ? goldFill : zoneFill);
            using Pen borderPen = new(isTarget ? goldFill : zoneStroke, dashed ? 1.5F : 1.25F);
            if (dashed && !isTarget)
            {
                borderPen.DashStyle = DashStyle.Dash;
            }

            g.FillRectangle(bgBrush, rect);
            g.DrawRectangle(borderPen, rect);

            using SolidBrush textBrush = new(isTarget ? navyText : Color.White);
            g.DrawString(label, BooklatTheme.MapZoneFont, textBrush, rect.Left + 10, rect.Top + 8);

            if (isTarget)
            {
                int badgeW = 54;
                int badgeH = 22;
                int badgeX = rect.Left + 10;
                int badgeY = rect.Top + 32;
                if (badgeY + badgeH <= rect.Bottom - 6)
                {
                    using SolidBrush badgeBg = new(navyText);
                    g.FillRectangle(badgeBg, badgeX, badgeY, badgeW, badgeH);
                    g.DrawString("Here", BooklatTheme.SmallBoldFont, Brushes.White, badgeX + 10, badgeY + 2);
                }
            }

            if (showBottomTicks && rect.Width >= 60 && rect.Height >= 36)
            {
                int tickH = 7;
                int tickW = 12;
                int tickGap = 5;
                int ty = rect.Bottom - tickH - 6;
                int tx = rect.Left + 10;
                using SolidBrush tickBrush = new(isTarget ? goldTick : shelfTick);

                while (tx + tickW <= rect.Right - 10)
                {
                    g.FillRectangle(tickBrush, tx, ty, tickW, tickH);
                    tx += tickW + tickGap;
                }
            }
        }

        private static void DrawReadingTables(Graphics g, Rectangle readingRect, Color strokeColor)
        {
            int topReserve = 34;
            int availW = readingRect.Width - 28;
            int availH = readingRect.Height - topReserve - 16;
            if (availW < 90 || availH < 50)
            {
                return;
            }

            const int cols = 7;
            const int rows = 3;
            int gapX = 8;
            int gapY = 8;

            int tableW = Math.Max(14, (availW - gapX * (cols - 1)) / cols);
            int tableH = Math.Max(10, (availH - gapY * (rows - 1)) / rows);

            int gridW = cols * tableW + (cols - 1) * gapX;
            int gridH = rows * tableH + (rows - 1) * gapY;
            int startX = readingRect.X + (readingRect.Width - gridW) / 2;
            int startY = readingRect.Y + topReserve + Math.Max(0, (availH - gridH) / 2);

            using Pen tablePen = new(strokeColor, 1.25F);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int x = startX + c * (tableW + gapX);
                    int y = startY + r * (tableH + gapY);
                    g.DrawRectangle(tablePen, x, y, tableW, tableH);
                }
            }
        }
    }
}