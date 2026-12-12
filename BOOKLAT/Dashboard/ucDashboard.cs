#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Dashboard;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI
{
    public partial class ucDashboard : UserControl
    {
        private const string EligibilityPlaceholder = "Enter borrower ID to check eligibility";

        private static readonly Color HeroTint = Color.FromArgb(236, 240, 249);
        private static readonly Color RankFirstAccent = Color.FromArgb(24, 72, 168);
        private static readonly Color RankOtherAccent = Color.FromArgb(16, 35, 72);
        private static readonly Color TealAccent = Color.FromArgb(14, 116, 144);
        private static readonly Color SlateAccent = Color.FromArgb(43, 66, 108);
        private static readonly Color CardOutlineColor = Color.FromArgb(168, 178, 198);

        private readonly DashboardVisualHelper _visualHelper = new();

        public ucDashboard()
        {
            InitializeComponent();
            ApplyTheme();
            SetupEligibilityInput();
            AddStatTopBars();
        }

        private void ucDashboard_Load(object? sender, EventArgs e) => displayLibraryStats();

        private void ApplyTheme()
        {
            BooklatTheme.ApplyCanvas(this);

            Control[] surfaces =
            {
                pnlEligibilityInput, txtEligibilityId,
                pnlStatBooks, pnlStatBorrowed, pnlStatTheses, pnlStatStudents,
                pnlMostBorrowed, pnlTopListHost,
                pnlRecentAdditions, pnlRecentListHost
            };
            foreach (Control c in surfaces) BooklatTheme.ApplySurface(c);

            _visualHelper.ApplyCardOutline(pnlMostBorrowed, CardOutlineColor, 2F);
            _visualHelper.ApplyCardOutline(pnlRecentAdditions, CardOutlineColor, 2F);

            BooklatTheme.ApplyButtonStyle(btnCheckEligibility, ButtonRole.Secondary);
            BooklatTheme.ApplyButtonStyle(btnQuickBrowse, ButtonRole.Primary);
            btnQuickBrowse.BackColor = BooklatTheme.AccentGold;
            btnQuickBrowse.ForeColor = BooklatTheme.Primary;
            btnQuickBrowse.FlatAppearance.BorderColor = BooklatTheme.AccentGold;
            BooklatTheme.ApplyButtonStyle(btnQuickReturn, ButtonRole.Ghost);
        }

        private void AddStatTopBars()
        {
            (Panel Card, Color Accent)[] cards =
            {
                (pnlStatBooks, BooklatTheme.Primary),
                (pnlStatBorrowed, BooklatTheme.AccentGold),
                (pnlStatTheses, TealAccent),
                (pnlStatStudents, SlateAccent)
            };

            foreach (var (card, accent) in cards)
            {
                foreach (Control old in card.Controls.OfType<Control>().Where(c => Equals(c.Tag, "TopBar")).ToList())
                {
                    card.Controls.Remove(old);
                    DashboardVisualHelper.DisposeControlTree(old);
                }

                Panel bar = new() { Tag = "TopBar", BackColor = accent, Dock = DockStyle.Top, Height = 3 };
                card.Controls.Add(bar);
                bar.BringToFront();
            }
        }

        private void SetupEligibilityInput()
        {
            txtEligibilityId.PlaceholderText = EligibilityPlaceholder;
            if (string.IsNullOrWhiteSpace(txtEligibilityId.Text))
            {
                txtEligibilityId.Text = EligibilityPlaceholder;
                txtEligibilityId.ForeColor = BooklatTheme.TextSecondary;
            }

            txtEligibilityId.Enter -= TxtEligibilityId_Enter;
            txtEligibilityId.Enter += TxtEligibilityId_Enter;
            txtEligibilityId.Leave -= TxtEligibilityId_Leave;
            txtEligibilityId.Leave += TxtEligibilityId_Leave;
        }

        private void TxtEligibilityId_Enter(object? sender, EventArgs e)
        {
            if (string.Equals(txtEligibilityId.Text, EligibilityPlaceholder, StringComparison.OrdinalIgnoreCase))
            {
                txtEligibilityId.Text = string.Empty;
                txtEligibilityId.ForeColor = BooklatTheme.Primary;
            }
        }

        private void TxtEligibilityId_Leave(object? sender, EventArgs e)
        {
            bool empty = string.IsNullOrWhiteSpace(txtEligibilityId.Text);
            txtEligibilityId.Text = empty ? EligibilityPlaceholder : txtEligibilityId.Text;
            txtEligibilityId.ForeColor = empty ? BooklatTheme.TextSecondary : BooklatTheme.Primary;
        }

        public void displayLibraryStats()
        {
            IReadOnlyList<BookDisplayItem> catalog = SampleUiData.GetCatalogBooks();

            lblStatBooksValue.Text = catalog.Sum(b => b.TotalCopies).ToString();
            lblStatBorrowedValue.Text = catalog.Sum(b => Math.Max(0, b.TotalCopies - b.AvailableCopies)).ToString();
            lblStatThesesValue.Text = "0";
            lblStatStudentsValue.Text = "0";

            RenderMostBorrowedTitles(catalog.Take(5).Select(b =>
            {
                int loans = Math.Max(0, b.TotalCopies - b.AvailableCopies);
                return (b.Title, $"{b.Author} • {b.SectionName}", loans == 1 ? "1 loan" : $"{loans} loans", (string?)null);
            }));

            RenderRecentBooks(catalog.Take(3).Select(b => (b.Title, b.SectionName, (string?)null)));
        }

        public void RenderMostBorrowedTitles(IEnumerable<(string Title, string Subtitle, string LoansLabel, string? CoverPath)> titles)
        {
            var list = titles.Take(5).ToList();
            DashboardVisualHelper.ClearChildren(pnlTopListHost);

            int width = Math.Max(360, pnlTopListHost.ClientSize.Width > 0 ? pnlTopListHost.ClientSize.Width : pnlMostBorrowed.ClientSize.Width - 44);
            if (list.Count == 0)
            {
                Label empty = new() { Text = "No borrowed title records yet.", AutoSize = true, Location = new Point(0, 8) };
                BooklatTheme.StyleMutedLabel(empty);
                pnlTopListHost.Controls.Add(empty);
                return;
            }

            pnlTopListHost.SuspendLayout();
            var first = list[0];
            const int heroHeight = 144;

            Panel hero = new()
            {
                BackColor = HeroTint,
                Location = new Point(0, 0),
                Size = new Size(width, heroHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            hero.Controls.AddRange(new Control[]
            {
                DashboardVisualHelper.CreateCoverBox(first.CoverPath, "Cover #1", new Point(12, 10), new Size(90, 122)),
                new Label
                {
                    Text = "MOST BORROWED",
                    AutoSize = true,
                    BackColor = BooklatTheme.AccentGold,
                    ForeColor = BooklatTheme.Primary,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    Padding = new Padding(6, 2, 6, 2),
                    Location = new Point(116, 12)
                },
                new Label
                {
                    Text = first.Title,
                    Font = new Font("Georgia", 13.5F, FontStyle.Bold),
                    ForeColor = BooklatTheme.Primary,
                    Location = new Point(116, 40),
                    Size = new Size(Math.Max(140, width - 180), 26),
                    AutoEllipsis = true,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                },
                new Label
                {
                    Text = first.Subtitle,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = BooklatTheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(116, 70)
                },
                new Label
                {
                    Text = first.LoansLabel,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true,
                    Location = new Point(116, 94)
                },
                new Label
                {
                    Text = "1",
                    Font = new Font("Georgia", 28F, FontStyle.Bold),
                    ForeColor = RankFirstAccent,
                    Size = new Size(44, 48),
                    Location = new Point(width - 52, 36),
                    TextAlign = ContentAlignment.MiddleRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                }
            });
            if (list.Count > 1) hero.Controls.Add(DashboardVisualHelper.CreateDivider(width, heroHeight - 2));
            pnlTopListHost.Controls.Add(hero);

            const int rowHeight = 64;
            for (int i = 1; i < list.Count; i++)
            {
                var item = list[i];
                Panel row = new()
                {
                    BackColor = BooklatTheme.Surface,
                    Location = new Point(0, heroHeight + (i - 1) * rowHeight),
                    Size = new Size(width, rowHeight),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                row.Controls.AddRange(new Control[]
                {
                    new Label
                    {
                        Text = (i + 1).ToString(),
                        Font = new Font("Georgia", 13F, FontStyle.Bold),
                        ForeColor = RankOtherAccent,
                        Size = new Size(24, 42),
                        Location = new Point(0, 11),
                        TextAlign = ContentAlignment.MiddleLeft
                    },
                    DashboardVisualHelper.CreateCoverBox(item.CoverPath, string.Empty, new Point(34, 11), new Size(34, 42)),
                    new Label
                    {
                        Text = item.Title,
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        ForeColor = BooklatTheme.Primary,
                        Location = new Point(80, 9),
                        Size = new Size(Math.Max(130, width - 166), 20),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    },
                    new Label
                    {
                        Text = item.Subtitle,
                        Font = new Font("Segoe UI", 8F),
                        ForeColor = BooklatTheme.TextSecondary,
                        Location = new Point(80, 30),
                        Size = new Size(Math.Max(130, width - 166), 18),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    },
                    new Label
                    {
                        Text = item.LoansLabel,
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        ForeColor = BooklatTheme.Primary,
                        Size = new Size(76, 42),
                        Location = new Point(width - 80, 11),
                        TextAlign = ContentAlignment.MiddleRight,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    }
                });
                if (i < list.Count - 1) row.Controls.Add(DashboardVisualHelper.CreateDivider(width, rowHeight - 2));
                pnlTopListHost.Controls.Add(row);
            }

            pnlTopListHost.ResumeLayout(true);
        }

        public void RenderRecentBooks(IEnumerable<(string Title, string Meta, string? CoverPath)> recentBooks)
        {
            var list = recentBooks.Take(3).ToList();
            DashboardVisualHelper.ClearChildren(pnlRecentListHost);

            int width = Math.Max(220, pnlRecentListHost.ClientSize.Width > 0 ? pnlRecentListHost.ClientSize.Width : pnlRecentAdditions.ClientSize.Width - 44);
            int height = Math.Max(160, pnlRecentListHost.ClientSize.Height > 0 ? pnlRecentListHost.ClientSize.Height : pnlRecentAdditions.ClientSize.Height - 68);
            if (list.Count == 0)
            {
                Label empty = new() { Text = "No recently added books.", AutoSize = true, Location = new Point(0, 8) };
                BooklatTheme.StyleMutedLabel(empty);
                pnlRecentListHost.Controls.Add(empty);
                return;
            }

            pnlRecentListHost.SuspendLayout();
            int rowHeight = Math.Max(48, height / list.Count);

            for (int i = 0; i < list.Count; i++)
            {
                var book = list[i];
                Panel row = new()
                {
                    BackColor = BooklatTheme.Surface,
                    Location = new Point(0, i * rowHeight),
                    Size = new Size(width, rowHeight),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                row.Controls.AddRange(new Control[]
                {
                    DashboardVisualHelper.CreateCoverBox(book.CoverPath, string.Empty, new Point(0, 9), new Size(30, 38)),
                    new Label
                    {
                        Text = book.Title,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        ForeColor = BooklatTheme.Primary,
                        Location = new Point(40, 7),
                        Size = new Size(Math.Max(120, width - 44), 19),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    },
                    new Label
                    {
                        Text = book.Meta,
                        Font = new Font("Segoe UI", 8F),
                        ForeColor = BooklatTheme.TextSecondary,
                        Location = new Point(40, 27),
                        Size = new Size(Math.Max(120, width - 44), 17),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    }
                });
                if (i < list.Count - 1) row.Controls.Add(DashboardVisualHelper.CreateDivider(width, rowHeight - 2));
                pnlRecentListHost.Controls.Add(row);
            }

            pnlRecentListHost.ResumeLayout(true);
        }

        private void btnCheckEligibility_Click(object? sender, EventArgs e)
        {
            string raw = txtEligibilityId.Text.Trim();
            string id = string.Equals(raw, EligibilityPlaceholder, StringComparison.OrdinalIgnoreCase) ? string.Empty : raw;
            string msg = string.IsNullOrWhiteSpace(id)
                ? "Eligibility check placeholder: enter a borrower ID to verify borrowing eligibility."
                : $"Eligibility check placeholder for Borrower ID: {id}";
            MessageBox.Show(this, msg, "Check eligibility", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnQuickBrowse_Click(object? sender, EventArgs e) => (FindForm() as frmMain)?.openBrowse();
        private void btnQuickReturn_Click(object? sender, EventArgs e) => (FindForm() as frmMain)?.openReturn();
        private void lnkViewAll_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => (FindForm() as frmMain)?.openBrowse();
    }
}