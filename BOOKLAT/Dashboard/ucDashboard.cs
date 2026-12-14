#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Dashboard;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Dashboard;
using BOOKLAT.UI.Forms;
using BOOKLAT.UI.Styling;
using Control = System.Windows.Forms.Control;
using Label = System.Windows.Forms.Label;
using Panel = System.Windows.Forms.Panel;

namespace BOOKLAT.UI
{
    public partial class ucDashboard : UserControl
    {
        private const string EligibilityPlaceholder = "Enter borrower ID to check eligibility";

        private static readonly Color HeroTint = Color.FromArgb(236, 240, 249);
        private static readonly Color RankFirstAccent = Color.FromArgb(24, 72, 168);
        private static readonly Color TealAccent = Color.FromArgb(14, 116, 144);
        private static readonly Color SlateAccent = Color.FromArgb(43, 66, 108);
        private static readonly Font CompactTitleFont = new("Georgia", 17F, FontStyle.Bold);

        private readonly DashboardStatisticsService _dashboardService = new();
        private List<(string Title, string Subtitle, string LoansLabel, string? CoverPath)> _mostBorrowedTitles = new();
        private List<(string Title, string Meta, string? CoverPath)> _recentBooks = new();
        private bool _hasRenderedDashboard;

        public ucDashboard()
        {
            InitializeComponent();
            ApplyTheme();
            SetupEligibilityInput();
            AddStatTopBars();
            AutoScroll = true;
            Resize += (_, _) => LayoutDashboard();
            pnlMostBorrowed.Resize += (_, _) => PositionViewAllLink();
            LayoutDashboard();
        }

        private async void ucDashboard_Load(object? sender, EventArgs e) => await displayLibraryStatsAsync();

        private void ApplyTheme()
        {
            Font browseOriginalFont = btnQuickBrowse.Font;

            BooklatTheme.ApplyViewCanvas(this);

            Control[] surfaces =
            {
                pnlEligibilityInput, txtEligibilityId,
                pnlStatBooks, pnlStatBorrowed, pnlStatTheses, pnlStatStudents,
                pnlMostBorrowed, pnlTopListHost,
                pnlRecentAdditions, pnlRecentListHost
            };
            foreach (Control c in surfaces) BooklatTheme.ApplySurface(c);

            BooklatTheme.ApplyCardBorder(pnlStatBooks);
            BooklatTheme.ApplyCardBorder(pnlStatBorrowed);
            BooklatTheme.ApplyCardBorder(pnlStatTheses);
            BooklatTheme.ApplyCardBorder(pnlStatStudents);
            BooklatTheme.ApplyCardBorder(pnlMostBorrowed);
            BooklatTheme.ApplyCardBorder(pnlRecentAdditions);

            ApplyStatTileTypography();

            BooklatTheme.ApplyButtonStyle(btnCheckEligibility, ButtonRole.Secondary);
            btnCheckEligibility.Font = BooklatTheme.SmallBoldFont;

            BooklatTheme.ApplyButtonStyle(btnQuickBrowse, ButtonRole.Primary);
            btnQuickBrowse.Font = browseOriginalFont;
            btnQuickBrowse.BackColor = BooklatTheme.AccentGold;
            btnQuickBrowse.ForeColor = BooklatTheme.Primary;
            btnQuickBrowse.FlatAppearance.BorderColor = BooklatTheme.AccentGold;

            BooklatTheme.ApplyButtonStyle(btnQuickReturn, ButtonRole.Secondary);
            btnQuickReturn.Font = browseOriginalFont;
            btnQuickReturn.Size = btnQuickBrowse.Size;
            btnQuickReturn.BackColor = Color.White;
            btnQuickReturn.ForeColor = BooklatTheme.Primary;
            btnQuickReturn.FlatAppearance.BorderColor = Color.White;
            btnQuickReturn.FlatAppearance.MouseOverBackColor = BooklatTheme.SurfaceSubtle;
            btnQuickReturn.FlatAppearance.MouseDownBackColor = BooklatTheme.AccentGold;

            PositionViewAllLink();
        }

        private void LayoutDashboard()
        {
            int width = ClientSize.Width;
            if (width <= 0) return;

            const int sidePadding = 28;
            const int gap = 14;
            bool compactHeader = width < 880;
            bool twoColumnStats = width >= 760;
            int contentWidth = Math.Max(240, width - sidePadding * 2);

            lblSectionKicker.Location = new Point(sidePadding, 14);
            lblWelcomeTitle.Location = new Point(sidePadding - 2, 34);
            lblWelcomeTitle.MaximumSize = new Size(Math.Max(220, contentWidth), 42);
            lblWelcomeTitle.AutoEllipsis = true;
            lblWelcomeTitle.Font = width < 620
                ? CompactTitleFont
                : BooklatTheme.HeroTitleFont;

            int eligibilityWidth = Math.Min(488, contentWidth);
            int eligibilityX = width - sidePadding - eligibilityWidth;
            int eligibilityY = compactHeader ? 82 : 34;
            int buttonWidth = Math.Min(134, Math.Max(108, eligibilityWidth / 3));
            int inputWidth = Math.Max(140, eligibilityWidth - buttonWidth - 12);
            pnlEligibilityInput.SetBounds(eligibilityX, eligibilityY, inputWidth, 38);
            txtEligibilityId.SetBounds(12, 10, Math.Max(80, inputWidth - 24), 17);
            btnCheckEligibility.SetBounds(eligibilityX + inputWidth + 12, eligibilityY, buttonWidth, 38);

            int statsTop = compactHeader ? 134 : 88;
            pnlStatsStrip.Location = new Point(sidePadding, statsTop);
            pnlStatsStrip.Width = contentWidth;
            pnlStatsStrip.ColumnCount = twoColumnStats ? 4 : 2;
            pnlStatsStrip.RowCount = twoColumnStats ? 1 : 2;
            pnlStatsStrip.ColumnStyles.Clear();
            pnlStatsStrip.RowStyles.Clear();
            for (int column = 0; column < pnlStatsStrip.ColumnCount; column++)
                pnlStatsStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / pnlStatsStrip.ColumnCount));
            for (int row = 0; row < pnlStatsStrip.RowCount; row++)
                pnlStatsStrip.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / pnlStatsStrip.RowCount));

            Panel[] statCards = { pnlStatBooks, pnlStatBorrowed, pnlStatTheses, pnlStatStudents };
            for (int index = 0; index < statCards.Length; index++)
            {
                int column = twoColumnStats ? index : index % 2;
                int row = twoColumnStats ? 0 : index / 2;
                pnlStatsStrip.Controls.Add(statCards[index], column, row);
            }

            int statsHeight = twoColumnStats ? 106 : 212;
            pnlStatsStrip.Height = statsHeight;
            int bodyTop = statsTop + statsHeight + 20;
            bool sideBySide = width >= 960;
            int listHeight = 414;
            int quickHeight = 184;
            int recentHeight = 220;

            if (sideBySide)
            {
                int sideWidth = Math.Min(324, Math.Max(220, (contentWidth - gap) * 28 / 100));
                int mainWidth = contentWidth - gap - sideWidth;
                pnlMostBorrowed.SetBounds(sidePadding, bodyTop, mainWidth, listHeight);
                pnlQuickActions.SetBounds(sidePadding + mainWidth + gap, bodyTop, sideWidth, quickHeight);
                pnlRecentAdditions.SetBounds(sidePadding + mainWidth + gap, bodyTop + quickHeight + gap, sideWidth, recentHeight);
            }
            else
            {
                pnlMostBorrowed.SetBounds(sidePadding, bodyTop, contentWidth, listHeight);
                pnlQuickActions.SetBounds(sidePadding, pnlMostBorrowed.Bottom + gap, contentWidth, quickHeight);
                pnlRecentAdditions.SetBounds(sidePadding, pnlQuickActions.Bottom + gap, contentWidth, recentHeight);
            }

            int listWidth = Math.Max(160, pnlMostBorrowed.ClientSize.Width - 44);
            int listHostHeight = Math.Max(180, pnlMostBorrowed.ClientSize.Height - 70);
            pnlTopListHost.SetBounds(22, 54, listWidth, listHostHeight);
            pnlTopListHost.AutoScroll = true;

            lblQuickActionsSub.SetBounds(22, 48, Math.Max(120, pnlQuickActions.ClientSize.Width - 44), 38);
            int actionButtonWidth = Math.Max(120, pnlQuickActions.ClientSize.Width - 44);
            btnQuickBrowse.SetBounds(22, 96, actionButtonWidth, 36);
            btnQuickReturn.SetBounds(22, 140, actionButtonWidth, 36);

            pnlRecentListHost.SetBounds(
                22,
                52,
                Math.Max(160, pnlRecentAdditions.ClientSize.Width - 44),
                Math.Max(120, pnlRecentAdditions.ClientSize.Height - 64));
            pnlRecentListHost.AutoScroll = true;

            AutoScrollMinSize = new Size(0, pnlRecentAdditions.Bottom + sidePadding);
            PositionViewAllLink();

            if (_hasRenderedDashboard)
            {
                RenderMostBorrowedTitles(_mostBorrowedTitles);
                RenderRecentBooks(_recentBooks);
            }
        }

        private void PositionViewAllLink()
        {
            LinkLabel? lnk = pnlMostBorrowed.Controls.OfType<LinkLabel>().FirstOrDefault()
                             ?? Controls.Find("lnkViewAll", true).OfType<LinkLabel>().FirstOrDefault();
            if (lnk == null) return;

            lnk.AutoSize = true;
            lnk.Font = BooklatTheme.SmallBoldFont;
            lnk.LinkColor = BooklatTheme.Primary;
            lnk.ActiveLinkColor = BooklatTheme.AccentGold;

            if (lnk.Parent != pnlMostBorrowed)
            {
                lnk.Parent?.Controls.Remove(lnk);
                pnlMostBorrowed.Controls.Add(lnk);
            }

            const int rightPadding = 22;
            int topY = pnlMostBorrowed.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Text.Contains("Most borrowed", StringComparison.OrdinalIgnoreCase))?.Top ?? 18;

            lnk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnk.Location = new Point(
                Math.Max(120, pnlMostBorrowed.ClientSize.Width - lnk.Width - rightPadding),
                topY);
            lnk.BringToFront();
        }

        private void ApplyStatTileTypography()
        {
            Panel[] statCards = { pnlStatBooks, pnlStatBorrowed, pnlStatTheses, pnlStatStudents };
            Label[] valueLabels = { lblStatBooksValue, lblStatBorrowedValue, lblStatThesesValue, lblStatStudentsValue };

            foreach (Panel card in statCards)
            {
                foreach (Label lbl in card.Controls.OfType<Label>())
                {
                    if (valueLabels.Contains(lbl))
                    {
                        lbl.Font = BooklatTheme.HeroTitleFont;
                        lbl.ForeColor = BooklatTheme.TextPrimary;
                    }
                    else
                    {
                        lbl.Font = BooklatTheme.SmallFont;
                        lbl.ForeColor = BooklatTheme.TextSecondary;
                    }
                }
            }

            foreach (Label lbl in Controls.OfType<Label>())
            {
                if (lbl.Text.Contains("Welcome", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Font = BooklatTheme.HeroTitleFont;
                    lbl.ForeColor = BooklatTheme.Primary;
                }
                else if (lbl.Text.Contains("overview", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Font = BooklatTheme.SmallFont;
                    lbl.ForeColor = BooklatTheme.TextSecondary;
                }
            }

            foreach (Label lbl in pnlMostBorrowed.Controls.OfType<Label>())
            {
                lbl.Font = BooklatTheme.SubHeadingFont;
                lbl.ForeColor = BooklatTheme.Primary;
            }

            foreach (Label lbl in pnlRecentAdditions.Controls.OfType<Label>())
            {
                lbl.Font = BooklatTheme.SubHeadingFont;
                lbl.ForeColor = BooklatTheme.Primary;
            }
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
            txtEligibilityId.Font = BooklatTheme.BodyFont;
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

        public void displayLibraryStats() => _ = displayLibraryStatsAsync();

        public async Task displayLibraryStatsAsync()
        {
            try
            {
                DashboardSnapshot snapshot = await _dashboardService.GetDashboardSnapshotAsync();

                lblStatBooksValue.Text = snapshot.TotalBooks.ToString();
                lblStatBorrowedValue.Text = snapshot.CurrentlyBorrowed.ToString();
                lblStatThesesValue.Text = snapshot.AvailableTheses.ToString();
                lblStatStudentsValue.Text = snapshot.TotalUsers.ToString();

                RenderMostBorrowedTitles(snapshot.MostBorrowedTitles.Select(m =>
                {
                    string? coverPath = BookCoverService.GetCachedCoverPath(m.Isbn);
                    string loanText = m.LoanCount == 1 ? "1 loan" : $"{m.LoanCount} loans";
                    return (m.Title, m.Subtitle, loanText, (string?)coverPath);
                }));

                RenderRecentBooks(snapshot.RecentBooks.Select(r =>
                    (r.Title, r.SectionName, (string?)BookCoverService.GetCachedCoverPath(r.Isbn))));
                _hasRenderedDashboard = true;
                LayoutDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Unable to load dashboard statistics: {ex.Message}",
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        public void RenderMostBorrowedTitles(IEnumerable<(string Title, string Subtitle, string LoansLabel, string? CoverPath)> titles)
        {
            _mostBorrowedTitles = titles.Take(5).ToList();
            var list = _mostBorrowedTitles;
            DashboardVisualHelper.ClearChildren(pnlTopListHost);

            int width = Math.Max(160, pnlTopListHost.ClientSize.Width > 0 ? pnlTopListHost.ClientSize.Width : pnlMostBorrowed.ClientSize.Width - 44);
            if (list.Count == 0)
            {
                Label empty = new() { Text = "No borrowed title records yet.", AutoSize = true, Location = new Point(0, 8) };
                BooklatTheme.StyleMutedLabel(empty);
                pnlTopListHost.Controls.Add(empty);
                PositionViewAllLink();
                return;
            }

            pnlTopListHost.SuspendLayout();
            var first = list[0];
            const int heroHeight = 108;

            Panel hero = new()
            {
                BackColor = HeroTint,
                Location = new Point(0, 0),
                Size = new Size(width, heroHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            hero.Controls.AddRange(new Control[]
            {
                DashboardVisualHelper.CreateCoverBox(first.CoverPath, "Cover #1", new Point(12, 10), new Size(66, 88)),
                new Label
                {
                    Text = "MOST BORROWED",
                    AutoSize = true,
                    BackColor = BooklatTheme.AccentGold,
                    ForeColor = BooklatTheme.Primary,
                    Font = BooklatTheme.CaptionFont,
                    Padding = new Padding(7, 3, 7, 3),
                    Location = new Point(92, 8)
                },
                new Label
                {
                    Text = first.Title,
                    Font = BooklatTheme.HeadingFont,
                    ForeColor = BooklatTheme.Primary,
                    Location = new Point(92, 34),
                    Size = new Size(Math.Max(100, width - 156), 24),
                    AutoEllipsis = true,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                },
                new Label
                {
                    Text = first.Subtitle,
                    Font = BooklatTheme.SmallFont,
                    ForeColor = BooklatTheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(92, 60)
                },
                new Label
                {
                    Text = first.LoansLabel,
                    Font = BooklatTheme.SmallBoldFont,
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true,
                    Location = new Point(92, 82)
                },
                new Label
                {
                    Text = "1",
                    Font = BooklatTheme.HeroTitleFont,
                    ForeColor = RankFirstAccent,
                    Size = new Size(44, 48),
                    Location = new Point(width - 52, 28),
                    TextAlign = ContentAlignment.MiddleRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                }
            });
            if (list.Count > 1) hero.Controls.Add(DashboardVisualHelper.CreateDivider(width, heroHeight - 2));
            pnlTopListHost.Controls.Add(hero);

            const int rowHeight = 56;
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
                        Font = BooklatTheme.PageTitleFont,
                        ForeColor = BooklatTheme.Primary,
                        Size = new Size(28, 40),
                        Location = new Point(0, 8),
                        TextAlign = ContentAlignment.MiddleLeft
                    },
                    DashboardVisualHelper.CreateCoverBox(item.CoverPath, string.Empty, new Point(36, 7), new Size(30, 40)),
                    new Label
                    {
                        Text = item.Title,
                        Font = BooklatTheme.BoldFont,
                        ForeColor = BooklatTheme.Primary,
                        Location = new Point(76, 5),
                        Size = new Size(Math.Max(100, width - 166), 20),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    },
                    new Label
                    {
                        Text = item.Subtitle,
                        Font = BooklatTheme.SmallFont,
                        ForeColor = BooklatTheme.TextSecondary,
                        Location = new Point(76, 27),
                        Size = new Size(Math.Max(100, width - 166), 20),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    },
                    new Label
                    {
                        Text = item.LoansLabel,
                        Font = BooklatTheme.SmallBoldFont,
                        ForeColor = BooklatTheme.Primary,
                        Size = new Size(80, 40),
                        Location = new Point(width - 84, 8),
                        TextAlign = ContentAlignment.MiddleRight,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    }
                });
                if (i < list.Count - 1) row.Controls.Add(DashboardVisualHelper.CreateDivider(width, rowHeight - 2));
                pnlTopListHost.Controls.Add(row);
            }

            pnlTopListHost.ResumeLayout(true);
            PositionViewAllLink();
        }

        public void RenderRecentBooks(IEnumerable<(string Title, string Meta, string? CoverPath)> recentBooks)
        {
            _recentBooks = recentBooks.Take(3).ToList();
            var list = _recentBooks;
            DashboardVisualHelper.ClearChildren(pnlRecentListHost);

            int width = Math.Max(160, pnlRecentListHost.ClientSize.Width > 0 ? pnlRecentListHost.ClientSize.Width : pnlRecentAdditions.ClientSize.Width - 44);
            int height = Math.Max(100, pnlRecentListHost.ClientSize.Height > 0 ? pnlRecentListHost.ClientSize.Height : pnlRecentAdditions.ClientSize.Height - 68);
            if (list.Count == 0)
            {
                Label empty = new() { Text = "No recently added books.", AutoSize = true, Location = new Point(0, 8) };
                BooklatTheme.StyleMutedLabel(empty);
                pnlRecentListHost.Controls.Add(empty);
                return;
            }

            pnlRecentListHost.SuspendLayout();
            int rowHeight = Math.Max(42, height / list.Count);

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
                    DashboardVisualHelper.CreateCoverBox(book.CoverPath, string.Empty, new Point(0, 6), new Size(30, 34)),
                    new Label
                    {
                        Text = book.Title,
                        Font = BooklatTheme.SmallBoldFont,
                        ForeColor = BooklatTheme.Primary,
                        Location = new Point(40, 4),
                        Size = new Size(Math.Max(90, width - 44), 19),
                        AutoEllipsis = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    },
                    new Label
                    {
                        Text = book.Meta,
                        Font = BooklatTheme.SmallFont,
                        ForeColor = BooklatTheme.TextSecondary,
                        Location = new Point(40, 23),
                        Size = new Size(Math.Max(90, width - 44), 18),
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
            string id = string.Equals(raw, EligibilityPlaceholder, StringComparison.OrdinalIgnoreCase)
                ? string.Empty
                : raw;

            using var dialog = new frmEligibility(id);
            dialog.ShowDialog(FindForm());
        }

        private void btnQuickBrowse_Click(object? sender, EventArgs e) => (FindForm() as frmMain)?.openBrowse();
        private void btnQuickReturn_Click(object? sender, EventArgs e) => (FindForm() as frmMain)?.openReturn();
        private void lnkViewAll_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => (FindForm() as frmMain)?.openBrowse();
    }
}