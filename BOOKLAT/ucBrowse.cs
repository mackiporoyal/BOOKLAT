#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    public partial class ucBrowse : UserControl
    {
        private static readonly Color CreamCanvas = Color.FromArgb(250, 246, 238);
        private static readonly Color CardSurface = Color.FromArgb(255, 253, 249);
        private static readonly Color CoverPlaceholderBg = Color.FromArgb(232, 237, 246);
        private static readonly Color NavyPrimary = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldAccent = Color.FromArgb(245, 184, 0);
        private static readonly Color BorderWarm = Color.FromArgb(224, 219, 208);
        private static readonly Color TextMuted = Color.FromArgb(95, 108, 128);

        private record CatalogEntry(
            string CallNumber,
            string Title,
            string Author,
            string Section,
            string Status,
            int Copies,
            string? CoverPath = null);

        private List<CatalogEntry> _items = new();
        private List<CatalogEntry> _currentFiltered = new();
        private Panel? _selectedTile;

        public ucBrowse()
        {
            InitializeComponent();
            flpCatalogGrid.SizeChanged += (_, _) => RenderCoverGrid(_currentFiltered);
        }

        private void ucBrowse_Load(object? sender, EventArgs e)
        {
            cmbSectionFilter.SelectedIndex = 0;
            cmbAvailabilityFilter.SelectedIndex = 0;
            LoadSampleCatalog();
            ApplyFilters();
        }

        public void LoadSampleCatalog()
        {
            // TODO: Replace with catalog service query from BOOKLAT.Core
            _items = new List<CatalogEntry>
            {
                new("CIR-001", "Clean Code", "Robert C. Martin", "Circulation", "Available", 3),
                new("CIR-014", "Design Patterns", "Gamma et al.", "Circulation", "Borrowed", 0),
                new("CIR-022", "Operating System Concepts", "Silberschatz", "Circulation", "Available", 2),
                new("FIL-004", "Noli Me Tangere", "José Rizal", "Filipiniana", "Available", 2),
                new("FIL-009", "Florante at Laura", "Francisco Balagtas", "Filipiniana", "Available", 4),
                new("REF-012", "IEEE Software Glossary", "IEEE", "Reference", "Room Use Only", 1),
                new("RES-008", "Database System Concepts", "Silberschatz et al.", "Reserved", "Borrowed", 0),
                new("THS-2026-01", "BOOKLAT Campus Archive", "BSCS 2-A Team", "Thesis Archive", "Available", 1)
            };
        }

        private void FilterControls_Changed(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnResetFilters_Click(object? sender, EventArgs e)
        {
            txtSearchCatalog.Clear();
            cmbSectionFilter.SelectedIndex = 0;
            cmbAvailabilityFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string query = txtSearchCatalog.Text.Trim();
            string selectedSection = cmbSectionFilter.SelectedItem?.ToString() ?? "All Sections";
            string selectedStatus = cmbAvailabilityFilter.SelectedItem?.ToString() ?? "All Status";

            _currentFiltered = _items.Where(item =>
            {
                bool matchesSection = selectedSection == "All Sections" ||
                    string.Equals(item.Section, selectedSection, StringComparison.OrdinalIgnoreCase);

                bool matchesStatus = selectedStatus == "All Status" ||
                    string.Equals(item.Status, selectedStatus, StringComparison.OrdinalIgnoreCase);

                bool matchesSearch = string.IsNullOrWhiteSpace(query) ||
                    item.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    item.Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    item.CallNumber.Contains(query, StringComparison.OrdinalIgnoreCase);

                return matchesSection && matchesStatus && matchesSearch;
            }).ToList();

            lblResultsCount.Text = _currentFiltered.Count == 1
                ? "1 title"
                : $"{_currentFiltered.Count} titles";

            RenderCoverGrid(_currentFiltered);
        }

        private void RenderCoverGrid(List<CatalogEntry> items)
        {
            _selectedTile = null;
            flpCatalogGrid.SuspendLayout();
            flpCatalogGrid.Controls.Clear();

            int shelfWidth = Math.Max(420, flpCatalogGrid.ClientSize.Width - 24);

            if (items.Count == 0)
            {
                Panel emptyCard = new Panel
                {
                    BackColor = CardSurface,
                    Size = new Size(shelfWidth, 120),
                    Margin = new Padding(0, 0, 0, 16)
                };
                emptyCard.Paint += WarmBorder_Paint;
                emptyCard.Controls.Add(new Label
                {
                    Text = "No matching titles found in the catalog.",
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = TextMuted,
                    AutoSize = true,
                    Location = new Point(22, 48)
                });
                flpCatalogGrid.Controls.Add(emptyCard);
                flpCatalogGrid.ResumeLayout(true);
                return;
            }

            var groupedSections = items
                .GroupBy(x => x.Section)
                .OrderBy(g => g.Key);

            foreach (var group in groupedSections)
            {
                Panel shelfPanel = BuildShelfRow(group.Key, group.ToList(), shelfWidth);
                flpCatalogGrid.Controls.Add(shelfPanel);
            }

            flpCatalogGrid.ResumeLayout(true);
        }

        private Panel BuildShelfRow(string sectionName, List<CatalogEntry> sectionItems, int shelfWidth)
        {
            const int headerHeight = 42;
            const int tileHeight = 252;
            const int bottomPad = 18;

            Panel shelf = new Panel
            {
                BackColor = CardSurface,
                Size = new Size(shelfWidth, headerHeight + tileHeight + bottomPad),
                Margin = new Padding(0, 0, 0, 18)
            };
            shelf.Paint += WarmBorder_Paint;

            Label lblShelfTitle = new Label
            {
                Text = sectionName,
                Font = new Font("Georgia", 12F, FontStyle.Bold),
                ForeColor = NavyPrimary,
                AutoSize = true,
                Location = new Point(18, 12)
            };

            Label lblShelfBadge = new Label
            {
                Text = $"{sectionItems.Count} {(sectionItems.Count == 1 ? "title" : "titles")}",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(Math.Max(140, shelfWidth - 88), 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            FlowLayoutPanel rowFlow = new FlowLayoutPanel
            {
                BackColor = CardSurface,
                FlowDirection = FlowDirection.LeftToRight,
                Location = new Point(14, headerHeight),
                Size = new Size(Math.Max(200, shelfWidth - 28), tileHeight),
                WrapContents = false,
                AutoScroll = true
            };

            foreach (CatalogEntry entry in sectionItems)
            {
                rowFlow.Controls.Add(BuildCoverTile(entry));
            }

            shelf.Controls.Add(lblShelfTitle);
            shelf.Controls.Add(lblShelfBadge);
            shelf.Controls.Add(rowFlow);
            return shelf;
        }

        private Panel BuildCoverTile(CatalogEntry entry)
        {
            const int tileWidth = 148;
            const int tileHeight = 236;
            const int coverWidth = 124;
            const int coverHeight = 164;

            Panel tile = new Panel
            {
                BackColor = CardSurface,
                Size = new Size(tileWidth, tileHeight),
                Margin = new Padding(6, 4, 10, 4),
                Cursor = Cursors.Hand,
                Tag = false
            };

            tile.Paint += (_, e) =>
            {
                bool active = tile.Tag is bool b && b;
                Color borderCol = active ? GoldAccent : BorderWarm;
                float thickness = active ? 2.5F : 1F;
                using Pen pen = new Pen(borderCol, thickness);
                e.Graphics.DrawRectangle(pen, 1, 1, tile.Width - 2, tile.Height - 2);
            };

            PictureBox pbCover = new PictureBox
            {
                Location = new Point((tileWidth - coverWidth) / 2, 10),
                Size = new Size(coverWidth, coverHeight),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = CoverPlaceholderBg,
                Image = RenderUnstretchedCover(entry, coverWidth, coverHeight)
            };

            Label lblTitle = new Label
            {
                Text = entry.Title,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                ForeColor = NavyPrimary,
                Location = new Point(12, 180),
                Size = new Size(tileWidth - 24, 20),
                AutoEllipsis = true
            };

            Label lblMeta = new Label
            {
                Text = $"{entry.CallNumber} • {entry.Status}",
                Font = new Font("Segoe UI", 7.75F),
                ForeColor = TextMuted,
                Location = new Point(12, 202),
                Size = new Size(tileWidth - 24, 18),
                AutoEllipsis = true
            };

            void SetHovered(bool hovered)
            {
                if (ReferenceEquals(_selectedTile, tile))
                    return;

                tile.Tag = hovered;
                tile.BackColor = hovered ? CreamCanvas : CardSurface;
                tile.Invalidate();
            }

            void SelectTile()
            {
                if (_selectedTile != null && !ReferenceEquals(_selectedTile, tile))
                {
                    _selectedTile.Tag = false;
                    _selectedTile.BackColor = CardSurface;
                    _selectedTile.Invalidate();
                }

                _selectedTile = tile;
                tile.Tag = true;
                tile.BackColor = CreamCanvas;
                tile.Invalidate();
            }

            Control[] interactiveParts = { tile, pbCover, lblTitle, lblMeta };
            foreach (Control ctrl in interactiveParts)
            {
                ctrl.MouseEnter += (_, _) => SetHovered(true);
                ctrl.MouseLeave += (_, _) =>
                {
                    if (!tile.ClientRectangle.Contains(tile.PointToClient(Cursor.Position)))
                        SetHovered(false);
                };
                ctrl.Click += (_, _) => SelectTile();
            }

            tile.Controls.Add(pbCover);
            tile.Controls.Add(lblTitle);
            tile.Controls.Add(lblMeta);
            return tile;
        }

        private static Image RenderUnstretchedCover(CatalogEntry entry, int targetWidth, int targetHeight)
        {
            var bmp = new Bitmap(Math.Max(1, targetWidth), Math.Max(1, targetHeight));
            using var g = Graphics.FromImage(bmp);
            g.Clear(CoverPlaceholderBg);

            if (!string.IsNullOrWhiteSpace(entry.CoverPath) && File.Exists(entry.CoverPath))
            {
                try
                {
                    using var fs = new FileStream(entry.CoverPath, FileMode.Open, FileAccess.Read);
                    using var src = Image.FromStream(fs);

                    double scale = Math.Min((double)targetWidth / src.Width, (double)targetHeight / src.Height);
                    int drawW = Math.Max(1, (int)Math.Round(src.Width * scale));
                    int drawH = Math.Max(1, (int)Math.Round(src.Height * scale));
                    int drawX = (targetWidth - drawW) / 2;
                    int drawY = (targetHeight - drawH) / 2;

                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, new Rectangle(drawX, drawY, drawW, drawH));
                }
                catch
                {
                    // Fall back to styled placeholder cover
                }
            }
            else
            {
                using var headerBrush = new SolidBrush(NavyPrimary);
                g.FillRectangle(headerBrush, 0, 0, targetWidth, 24);

                using var secFont = new Font("Segoe UI", 6.75F, FontStyle.Bold);
                using var secBrush = new SolidBrush(GoldAccent);
                using var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(entry.Section.ToUpperInvariant(), secFont, secBrush, new RectangleF(4, 0, targetWidth - 8, 24), sf);

                using var titleFont = new Font("Georgia", 9F, FontStyle.Bold);
                using var titleBrush = new SolidBrush(NavyPrimary);
                g.DrawString(entry.Title, titleFont, titleBrush, new RectangleF(10, 36, targetWidth - 20, 88), sf);

                using var authorFont = new Font("Segoe UI", 7.25F);
                using var authorBrush = new SolidBrush(TextMuted);
                g.DrawString(entry.Author, authorFont, authorBrush, new RectangleF(10, 128, targetWidth - 20, 28), sf);
            }

            using var borderPen = new Pen(NavyPrimary, 1.25F);
            g.DrawRectangle(borderPen, 0, 0, targetWidth - 1, targetHeight - 1);
            return bmp;
        }
    }
}