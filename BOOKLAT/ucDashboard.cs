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
    public partial class ucDashboard : UserControl
    {
        private static readonly Color CardSurface = Color.FromArgb(255, 253, 249);
        private static readonly Color CoverFill = Color.FromArgb(232, 237, 246);
        private static readonly Color NavyPrimary = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldBadge = Color.FromArgb(245, 184, 0);
        private static readonly Color DividerWarm = Color.FromArgb(229, 224, 214);
        private static readonly Color TextMuted = Color.FromArgb(95, 108, 128);
        private static readonly Color RankGhost = Color.FromArgb(196, 206, 224);
        private static readonly Color RankSecondary = Color.FromArgb(132, 148, 178);

        private List<(string Title, string LoansLabel, string? CoverPath)> _topTitles = new();
        private List<(string Title, string Meta, string? CoverPath)> _recentBooks = new();

        public ucDashboard()
        {
            InitializeComponent();
            pnlTopListHost.SizeChanged += (_, _) =>
            {
                if (_topTitles.Count > 0)
                    RenderMostBorrowedTitles(_topTitles);
            };
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            displayLibraryStats();
        }

        public void displayLibraryStats()
        {
            // TODO: Wire to DashboardService once BOOKLAT.Core is connected
            lblStatBooksValue.Text = "0";
            lblStatBorrowedValue.Text = "0";
            lblStatThesesValue.Text = "0";
            lblStatStudentsValue.Text = "0";

            var sampleTopTitles = new List<(string Title, string LoansLabel, string? CoverPath)>
            {
                ("Book Title 1", "0 loans", null),
                ("Book Title 2", "0 loans", null),
                ("Book Title 3", "0 loans", null),
                ("Book Title 4", "0 loans", null),
                ("Book Title 5", "0 loans", null)
            };

            var sampleRecentBooks = new List<(string Title, string Meta, string? CoverPath)>
            {
                ("Recent Book 1", "Circulation", null),
                ("Recent Book 2", "Filipiniana", null),
                ("Recent Book 3", "Reference", null)
            };

            RenderMostBorrowedTitles(sampleTopTitles);
            RenderRecentBooks(sampleRecentBooks);
        }

        public void RenderMostBorrowedTitles(IEnumerable<(string Title, string LoansLabel, string? CoverPath)> titles)
        {
            _topTitles = titles.Take(5).ToList();
            pnlTopListHost.SuspendLayout();
            pnlTopListHost.Controls.Clear();

            if (_topTitles.Count == 0)
            {
                pnlTopListHost.Controls.Add(new Label
                {
                    Text = "No borrowed title records yet.",
                    ForeColor = TextMuted,
                    AutoSize = true,
                    Location = new Point(0, 8)
                });
                pnlTopListHost.ResumeLayout(true);
                return;
            }

            int hostWidth = Math.Max(360, pnlTopListHost.ClientSize.Width);
            int y = 0;

            var first = _topTitles[0];
            const int heroRowHeight = 148;
            Panel heroRow = new Panel
            {
                BackColor = CardSurface,
                Location = new Point(0, y),
                Size = new Size(hostWidth, heroRowHeight)
            };

            PictureBox pbHeroCover = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(92, 128),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = CoverFill,
                Image = BuildCoverImage(first.CoverPath, "Cover #1", 92, 128)
            };

            Label lblTopBadge = new Label
            {
                Text = "Most borrowed",
                AutoSize = true,
                BackColor = GoldBadge,
                ForeColor = NavyPrimary,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                Padding = new Padding(7, 2, 7, 2),
                Location = new Point(112, 16)
            };

            Label lblHeroRank = new Label
            {
                Text = "1",
                Font = new Font("Georgia", 28F, FontStyle.Bold),
                ForeColor = RankGhost,
                Size = new Size(48, 48),
                Location = new Point(hostWidth - 52, 34),
                TextAlign = ContentAlignment.MiddleRight
            };

            Label lblHeroTitle = new Label
            {
                Text = first.Title,
                Font = new Font("Georgia", 13.5F, FontStyle.Bold),
                ForeColor = NavyPrimary,
                Location = new Point(112, 46),
                Size = new Size(Math.Max(160, hostWidth - 172), 26),
                AutoEllipsis = true
            };

            Label lblHeroLoans = new Label
            {
                Text = first.LoansLabel,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(112, 78)
            };

            Panel heroDivider = new Panel
            {
                BackColor = DividerWarm,
                Location = new Point(0, heroRowHeight - 1),
                Size = new Size(hostWidth, 1)
            };

            heroRow.Controls.Add(pbHeroCover);
            heroRow.Controls.Add(lblTopBadge);
            heroRow.Controls.Add(lblHeroTitle);
            heroRow.Controls.Add(lblHeroLoans);
            heroRow.Controls.Add(lblHeroRank);
            heroRow.Controls.Add(heroDivider);
            pnlTopListHost.Controls.Add(heroRow);

            y += heroRowHeight;

            const int compactRowHeight = 66;
            for (int i = 1; i < _topTitles.Count; i++)
            {
                var item = _topTitles[i];
                int rank = i + 1;
                bool isLast = i == _topTitles.Count - 1;

                Panel row = new Panel
                {
                    BackColor = CardSurface,
                    Location = new Point(0, y),
                    Size = new Size(hostWidth, compactRowHeight)
                };

                Label lblRank = new Label
                {
                    Text = rank.ToString(),
                    Font = new Font("Georgia", 12F, FontStyle.Bold),
                    ForeColor = RankSecondary,
                    Size = new Size(26, 44),
                    Location = new Point(0, 11),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                PictureBox pbThumb = new PictureBox
                {
                    Location = new Point(36, 11),
                    Size = new Size(34, 44),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = CoverFill,
                    Image = BuildCoverImage(item.CoverPath, string.Empty, 34, 44)
                };

                Label lblLoans = new Label
                {
                    Text = item.LoansLabel,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = TextMuted,
                    Size = new Size(78, 44),
                    Location = new Point(hostWidth - 82, 11),
                    TextAlign = ContentAlignment.MiddleRight
                };

                Label lblTitle = new Label
                {
                    Text = item.Title,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = NavyPrimary,
                    Location = new Point(84, 11),
                    Size = new Size(Math.Max(140, hostWidth - 174), 44),
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };

                row.Controls.Add(lblRank);
                row.Controls.Add(pbThumb);
                row.Controls.Add(lblTitle);
                row.Controls.Add(lblLoans);

                if (!isLast)
                {
                    row.Controls.Add(new Panel
                    {
                        BackColor = DividerWarm,
                        Location = new Point(0, compactRowHeight - 1),
                        Size = new Size(hostWidth, 1)
                    });
                }

                pnlTopListHost.Controls.Add(row);
                y += compactRowHeight;
            }

            pnlTopListHost.ResumeLayout(true);
        }

        public void RenderRecentBooks(IEnumerable<(string Title, string Meta, string? CoverPath)> recentBooks)
        {
            _recentBooks = recentBooks.Take(3).ToList();
            pnlRecentListHost.SuspendLayout();
            pnlRecentListHost.Controls.Clear();

            if (_recentBooks.Count == 0)
            {
                pnlRecentListHost.Controls.Add(new Label
                {
                    Text = "No recently added books.",
                    ForeColor = TextMuted,
                    AutoSize = true,
                    Location = new Point(0, 8)
                });
                pnlRecentListHost.ResumeLayout(true);
                return;
            }

            int hostWidth = Math.Max(220, pnlRecentListHost.ClientSize.Width);
            const int rowHeight = 68;

            for (int i = 0; i < _recentBooks.Count; i++)
            {
                var book = _recentBooks[i];
                bool isLast = i == _recentBooks.Count - 1;

                Panel row = new Panel
                {
                    BackColor = CardSurface,
                    Location = new Point(0, i * rowHeight),
                    Size = new Size(hostWidth, rowHeight)
                };

                PictureBox pbCover = new PictureBox
                {
                    Location = new Point(0, 13),
                    Size = new Size(32, 42),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = CoverFill,
                    Image = BuildCoverImage(book.CoverPath, string.Empty, 32, 42)
                };

                Label lblTitle = new Label
                {
                    Text = book.Title,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = NavyPrimary,
                    Location = new Point(42, 10),
                    Size = new Size(Math.Max(140, hostWidth - 44), 20),
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };

                Label lblMeta = new Label
                {
                    Text = book.Meta,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = TextMuted,
                    Location = new Point(42, 34),
                    Size = new Size(Math.Max(140, hostWidth - 44), 18),
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };

                row.Controls.Add(pbCover);
                row.Controls.Add(lblTitle);
                row.Controls.Add(lblMeta);

                if (!isLast)
                {
                    row.Controls.Add(new Panel
                    {
                        BackColor = DividerWarm,
                        Location = new Point(0, rowHeight - 1),
                        Size = new Size(hostWidth, 1)
                    });
                }

                pnlRecentListHost.Controls.Add(row);
            }

            pnlRecentListHost.ResumeLayout(true);
        }

        private static Image BuildCoverImage(string? coverPath, string fallbackLabel, int width, int height)
        {
            var bmp = new Bitmap(Math.Max(1, width), Math.Max(1, height));
            using var g = Graphics.FromImage(bmp);
            g.Clear(CoverFill);

            if (!string.IsNullOrWhiteSpace(coverPath) && File.Exists(coverPath))
            {
                try
                {
                    using var fs = new FileStream(coverPath, FileMode.Open, FileAccess.Read);
                    using var src = Image.FromStream(fs);

                    double scale = Math.Min((double)width / src.Width, (double)height / src.Height);
                    int drawW = Math.Max(1, (int)Math.Round(src.Width * scale));
                    int drawH = Math.Max(1, (int)Math.Round(src.Height * scale));
                    int drawX = (width - drawW) / 2;
                    int drawY = (height - drawH) / 2;

                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, new Rectangle(drawX, drawY, drawW, drawH));
                }
                catch
                {
                    // Fall back to cover fill
                }
            }
            else if (!string.IsNullOrWhiteSpace(fallbackLabel))
            {
                using var font = new Font("Segoe UI", 8F, FontStyle.Bold);
                using var brush = new SolidBrush(NavyPrimary);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(fallbackLabel, font, brush, new RectangleF(0, 0, width, height), sf);
            }

            using var pen = new Pen(NavyPrimary, 1.25F);
            g.DrawRectangle(pen, 0, 0, width - 1, height - 1);
            return bmp;
        }

        private void btnCheckEligibility_Click(object? sender, EventArgs e)
        {
            string borrowerId = txtEligibilityId.Text.Trim();
            string message = string.IsNullOrWhiteSpace(borrowerId)
                ? "Eligibility check placeholder: enter a borrower ID to verify borrowing eligibility."
                : $"Eligibility check placeholder for Borrower ID: {borrowerId}";

            MessageBox.Show(
                this,
                message,
                "Check eligibility",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnQuickBrowse_Click(object? sender, EventArgs e)
        {
            if (FindForm() is frmMain main)
                main.openBrowse();
        }

        private void btnQuickReturn_Click(object? sender, EventArgs e)
        {
            if (FindForm() is frmMain main)
                main.openReturn();
        }

        private void lnkViewAll_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            if (FindForm() is frmMain main)
                main.openBrowse();
        }
    }
}