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
        private static readonly Color CardBg = Color.FromArgb(255, 255, 255);
        private static readonly Color SubtleBg = Color.FromArgb(248, 250, 252);
        private static readonly Color SoftBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color InkDark = Color.FromArgb(30, 41, 59);
        private static readonly Color InkMuted = Color.FromArgb(100, 116, 139);

        private List<(string Title, string AuthorCall, string LoansLabel, string? CoverPath)> _currentTitles = new();
        private bool _isRenderingTitles;

        public ucDashboard()
        {
            InitializeComponent();
            flpMostBorrowed.SizeChanged += flpMostBorrowed_SizeChanged;
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            displayLibraryStats();
        }

        private void flpMostBorrowed_SizeChanged(object? sender, EventArgs e)
        {
            if (!_isRenderingTitles && _currentTitles.Count > 0)
            {
                RenderMostBorrowedTitles(_currentTitles);
            }
        }

        public void displayLibraryStats()
        {
            // TODO: Wire to DashboardService once BOOKLAT.Core is connected
            lblStatBooksValue.Text = "0";
            lblStatBorrowedValue.Text = "0";
            lblStatThesesValue.Text = "0";
            lblStatStudentsValue.Text = "0";

            var sampleTopTitles = new List<(string Title, string AuthorCall, string LoansLabel, string? CoverPath)>
            {
                ("Book Title 1", "Author • Call No.", "0 loans", null),
                ("Book Title 2", "Author • Call No.", "0 loans", null),
                ("Book Title 3", "Author • Call No.", "0 loans", null),
                ("Book Title 4", "Author • Call No.", "0 loans", null),
                ("Book Title 5", "Author • Call No.", "0 loans", null)
            };

            RenderMostBorrowedTitles(sampleTopTitles);
        }

        public void RenderMostBorrowedTitles(IEnumerable<(string Title, string AuthorCall, string LoansLabel, string? CoverPath)> titles)
        {
            _currentTitles = titles.Take(5).ToList();
            _isRenderingTitles = true;

            try
            {
                flpMostBorrowed.SuspendLayout();
                flpMostBorrowed.Controls.Clear();

                if (_currentTitles.Count == 0)
                {
                    flpMostBorrowed.Controls.Add(new Label
                    {
                        Text = "No borrowed title items yet.",
                        ForeColor = InkMuted,
                        AutoSize = true,
                        Padding = new Padding(8)
                    });
                    return;
                }

                int columns = _currentTitles.Count;
                const int gap = 10;

                int innerWidth = Math.Max(250, flpMostBorrowed.ClientSize.Width - flpMostBorrowed.Padding.Horizontal);
                int innerHeight = Math.Max(190, flpMostBorrowed.ClientSize.Height - flpMostBorrowed.Padding.Vertical);

                int cardWidth = Math.Max(140, (innerWidth - gap * (columns - 1)) / columns);
                int cardHeight = innerHeight;

                const int badgeHeight = 20;
                const int titleHeight = 20;
                const int verticalSpacing = 6;
                const int topBottomPadding = 8;

                int availableCoverAreaHeight = Math.Max(110, cardHeight - (topBottomPadding * 2) - titleHeight - badgeHeight - (verticalSpacing * 2));
                int availableCoverAreaWidth = Math.Max(84, cardWidth - 16);

                const double bookAspect = 3.0 / 4.0;
                int coverHeight = availableCoverAreaHeight;
                int coverWidth = (int)Math.Round(coverHeight * bookAspect);

                if (coverWidth > availableCoverAreaWidth)
                {
                    coverWidth = availableCoverAreaWidth;
                    coverHeight = (int)Math.Round(coverWidth / bookAspect);
                }

                int rank = 1;
                foreach (var item in _currentTitles)
                {
                    bool isLast = rank == columns;

                    Panel card = new Panel
                    {
                        BackColor = CardBg,
                        BorderStyle = BorderStyle.FixedSingle,
                        Size = new Size(cardWidth, cardHeight),
                        Margin = new Padding(0, 0, isLast ? 0 : gap, 0)
                    };

                    Label lblRank = new Label
                    {
                        Text = $"#{rank}",
                        BackColor = SubtleBg,
                        BorderStyle = BorderStyle.FixedSingle,
                        ForeColor = InkMuted,
                        Font = new Font(Font.FontFamily, 7.5F, FontStyle.Bold),
                        Size = new Size(28, 20),
                        Location = new Point(topBottomPadding, topBottomPadding),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    int coverLeft = (cardWidth - coverWidth) / 2;
                    int coverTop = topBottomPadding + Math.Max(0, (availableCoverAreaHeight - coverHeight) / 2);

                    PictureBox pbCover = new PictureBox
                    {
                        Size = new Size(coverWidth, coverHeight),
                        Location = new Point(coverLeft, coverTop),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = SubtleBg,
                        BorderStyle = BorderStyle.FixedSingle,
                        Image = LoadBookCover(item.CoverPath, rank, coverWidth, coverHeight)
                    };

                    int titleTop = topBottomPadding + availableCoverAreaHeight + verticalSpacing;
                    Label lblTitle = new Label
                    {
                        Text = item.Title,
                        ForeColor = InkDark,
                        Font = new Font(Font.FontFamily, 8.5F, FontStyle.Bold),
                        Location = new Point(8, titleTop),
                        Size = new Size(cardWidth - 16, titleHeight),
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoEllipsis = true
                    };

                    int badgeWidth = Math.Min(96, cardWidth - 20);
                    int badgeTop = titleTop + titleHeight + verticalSpacing;

                    Label lblLoans = new Label
                    {
                        Text = item.LoansLabel,
                        BackColor = SubtleBg,
                        BorderStyle = BorderStyle.FixedSingle,
                        ForeColor = InkMuted,
                        Font = new Font(Font.FontFamily, 7.5F),
                        Location = new Point((cardWidth - badgeWidth) / 2, badgeTop),
                        Size = new Size(badgeWidth, badgeHeight),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    card.Controls.Add(lblRank);
                    card.Controls.Add(pbCover);
                    card.Controls.Add(lblTitle);
                    card.Controls.Add(lblLoans);
                    lblRank.BringToFront();

                    flpMostBorrowed.Controls.Add(card);
                    rank++;
                }
            }
            finally
            {
                flpMostBorrowed.ResumeLayout(true);
                _isRenderingTitles = false;
            }
        }

        private static Image LoadBookCover(string? coverPath, int rank, int targetWidth, int targetHeight)
        {
            targetWidth = Math.Max(1, targetWidth);
            targetHeight = Math.Max(1, targetHeight);

            if (!string.IsNullOrWhiteSpace(coverPath) && File.Exists(coverPath))
            {
                try
                {
                    using var fs = new FileStream(coverPath, FileMode.Open, FileAccess.Read);
                    using var src = Image.FromStream(fs);

                    double scale = Math.Min((double)targetWidth / src.Width, (double)targetHeight / src.Height);
                    int drawW = Math.Max(1, (int)Math.Round(src.Width * scale));
                    int drawH = Math.Max(1, (int)Math.Round(src.Height * scale));
                    int drawX = (targetWidth - drawW) / 2;
                    int drawY = (targetHeight - drawH) / 2;

                    var canvas = new Bitmap(targetWidth, targetHeight);
                    using var g = Graphics.FromImage(canvas);
                    g.Clear(SubtleBg);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, new Rectangle(drawX, drawY, drawW, drawH));
                    return canvas;
                }
                catch
                {

                }
            }

            var bmp = new Bitmap(targetWidth, targetHeight);
            using var gWire = Graphics.FromImage(bmp);
            gWire.Clear(SubtleBg);
            using var pen = new Pen(SoftBorder, 1F);
            gWire.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);
            gWire.DrawLine(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);
            gWire.DrawLine(pen, bmp.Width - 1, 0, 0, bmp.Height - 1);
            using var font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var brush = new SolidBrush(InkMuted);
            gWire.DrawString($"Cover #{rank}", font, brush, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
            return bmp;
        }

        private void btnHeroBrowse_Click(object sender, EventArgs e)
        {
            if (FindForm() is frmMain main)
                main.openBrowse();
        }

        private void btnHeroEligibility_Click(object sender, EventArgs e)
        {
            // TODO: Open frmEligibility modal dialog when ready
            MessageBox.Show(
                this,
                "Check Eligibility pop-up placeholder.",
                "Check Eligibility",
                MessageBoxButtons.OK,
                MessageBoxIcon.None);
        }

        private void lnkViewAll_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (FindForm() is frmMain main)
                main.openBrowse();
        }

        private void flpMostBorrowed_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}