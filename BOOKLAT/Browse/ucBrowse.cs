#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Browse;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;
using Button = System.Windows.Forms.Button;
using Control = System.Windows.Forms.Control;
using Label = System.Windows.Forms.Label;
using Panel = System.Windows.Forms.Panel;
using TextBox = System.Windows.Forms.TextBox;

namespace BOOKLAT.UI
{
    public partial class ucBrowse : UserControl
    {
        private static readonly (string Code, string Label, string[] Keywords)[] LccCategories =
        {
            ("A", "A - General Works", new[] { "general", "encyclopedia", "reference" }),
            ("B", "B - Philosophy, Psychology & Religion", new[] { "philosophy", "logic", "ethics", "psychology", "religion" }),
            ("C", "C - Auxiliary Sciences of History", new[] { "history", "genealogy", "biography", "archives" }),
            ("D", "D - World History", new[] { "world history", "europe", "asia", "philippines", "kasaysayan" }),
            ("E", "E - History of the Americas", new[] { "americas", "united states" }),
            ("F", "F - Local History of the Americas", new[] { "local history" }),
            ("G", "G - Geography, Anthropology & Recreation", new[] { "geography", "anthropology", "recreation" }),
            ("H", "H - Social Sciences", new[] { "social", "economics", "business", "sociology" }),
            ("J", "J - Political Science", new[] { "political", "government", "law" }),
            ("K", "K - Law", new[] { "law", "statutes", "constitution" }),
            ("L", "L - Education", new[] { "education", "teaching", "curriculum" }),
            ("M", "M - Music", new[] { "music" }),
            ("N", "N - Fine Arts", new[] { "art", "arts", "architecture", "design" }),
            ("P", "P - Language & Literature", new[] { "language", "literature", "grammar", "writing" }),
            ("Q", "Q - Science & Physics", new[] { "physics", "science", "mechanics", "waves", "chemistry", "biology" }),
            ("QA", "QA - Mathematics & Computer Science", new[] { "discrete", "mathematics", "math", "code", "programming", "software", "algorithm", "data", "computing" }),
            ("R", "R - Medicine", new[] { "medicine", "health", "nursing" }),
            ("S", "S - Agriculture", new[] { "agriculture", "farming", "forestry" }),
            ("T", "T - Technology & Engineering", new[] { "engineering", "technology", "isbn", "manual" }),
            ("U", "U - Military Science", new[] { "military" }),
            ("V", "V - Naval Science", new[] { "naval" }),
            ("Z", "Z - Bibliography & Library Science", new[] { "catalog", "library", "archive", "bibliography" })
        };

        private readonly IReadOnlyList<BookDisplayItem> _seededBooks = SampleUiData.GetCatalogBooks();
        private readonly Panel _pnlBorrowRulesBar;

        private CatalogFilterSelection _activeFilters = new();
        private BookDisplayItem? _selectedBook;
        private int _lastCatalogWidth;

        public event EventHandler<BookDisplayItem>? BookSelected;
        public BookDisplayItem? SelectedBook => _selectedBook;

        public ucBrowse()
        {
            InitializeComponent();
            BooklatTheme.ApplyViewCanvas(this);

            lblSectionKicker.Font = BooklatTheme.SmallFont;
            lblSectionKicker.ForeColor = BooklatTheme.TextSecondary;
            lblBrowseTitle.Font = BooklatTheme.HeroTitleFont;
            lblBrowseTitle.ForeColor = BooklatTheme.Primary;
            lblResultsCount.Font = BooklatTheme.SmallBoldFont;
            lblResultsCount.ForeColor = BooklatTheme.TextSecondary;

            txtSearchCatalog.Font = BooklatTheme.BodyFont;
            txtSearchCatalog.ForeColor = BooklatTheme.Primary;
            BooklatTheme.ApplyButtonStyle(btnSearchCatalog, ButtonRole.Primary);
            btnSearchCatalog.Font = BooklatTheme.SmallBoldFont;
            BooklatTheme.ApplyButtonStyle(btnResetFilters, ButtonRole.Secondary);
            btnResetFilters.Font = BooklatTheme.SmallBoldFont;
            StyleFilterButton(false);

            // Replace legacy Designer strip with BorrowRulesBannerRenderer anchored below pnlCatalog
            pnlBorrowRules.Visible = false;
            _pnlBorrowRulesBar = BorrowRulesBannerRenderer.CreateBanner();
            if (!Controls.Contains(_pnlBorrowRulesBar))
            {
                Controls.Add(_pnlBorrowRulesBar);
            }

            BooklatTheme.ApplyCanvas(pnlCatalog);
            pnlCatalog.AutoScroll = true;

            btnSearchCatalog.Click += (_, _) => { txtSearchCatalog.Focus(); RenderCatalog(); };
            btnUnifiedFilter.Click += (_, _) => OpenFilterDialog();
            txtSearchCatalog.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RenderCatalog(); }
            };

            pnlSearchBox.Resize += (_, _) => pnlSearchBox.Invalidate();
            pnlFilterBar.Resize += (_, _) => pnlFilterBar.Invalidate();

            Resize += (_, _) => LayoutCatalogAndBanner();
            pnlCatalog.SizeChanged += (_, _) =>
            {
                LayoutCatalogAndBanner();
                if (pnlCatalog.ClientSize.Width != _lastCatalogWidth) RenderCatalog();
            };

            LayoutCatalogAndBanner();
            RenderCatalog();
        }

        private void LayoutCatalogAndBanner()
        {
            if (_pnlBorrowRulesBar == null || pnlCatalog == null)
            {
                return;
            }

            const int sideMargin = 28;
            const int gap = 12;
            int contentWidth = Math.Max(320, ClientSize.Width - sideMargin * 2);

            // Always snap pnlCatalog directly below pnlFilterBar so the gap never grows when maximized
            int catalogTop = pnlFilterBar != null
                ? pnlFilterBar.Bottom + gap
                : 172;

            int bannerTop = Math.Max(catalogTop + 140, ClientSize.Height - _pnlBorrowRulesBar.Height - 16);
            BorrowRulesBannerRenderer.LayoutBanner(
                _pnlBorrowRulesBar,
                x: sideMargin,
                y: bannerTop,
                width: contentWidth);
            _pnlBorrowRulesBar.BringToFront();

            pnlCatalog.Anchor = AnchorStyles.None;
            pnlCatalog.Location = new Point(sideMargin, catalogTop);
            pnlCatalog.Size = new Size(contentWidth, Math.Max(140, bannerTop - catalogTop - gap));
        }

        private void OpenFilterDialog()
        {
            List<string> sections = _seededBooks
                .Select(b => string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s)
                .ToList();

            using var dialog = new frmCatalogFilter(LccCategories, sections, _activeFilters);
            if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
            {
                _activeFilters = dialog.ResultSelection;
                RefreshFilterLabel();
                RenderCatalog();
            }
        }

        private void RefreshFilterLabel()
        {
            int active = _activeFilters.ActiveCount;
            btnUnifiedFilter.Text = active > 0 ? $"Filters ({active}) • ▾" : "Filters ▾";
            StyleFilterButton(active > 0);
        }

        private void StyleFilterButton(bool hasActiveFilters)
        {
            btnUnifiedFilter.FlatStyle = FlatStyle.Flat;
            btnUnifiedFilter.Font = BooklatTheme.SmallBoldFont;

            if (hasActiveFilters)
            {
                btnUnifiedFilter.BackColor = BooklatTheme.AccentGold;
                btnUnifiedFilter.ForeColor = BooklatTheme.Primary;
                btnUnifiedFilter.FlatAppearance.BorderColor = BooklatTheme.Primary;
                btnUnifiedFilter.FlatAppearance.BorderSize = 2;
                btnUnifiedFilter.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 170, 0);
                btnUnifiedFilter.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 152, 0);
            }
            else
            {
                btnUnifiedFilter.BackColor = Color.FromArgb(245, 247, 252);
                btnUnifiedFilter.ForeColor = BooklatTheme.Primary;
                btnUnifiedFilter.FlatAppearance.BorderColor = BooklatTheme.Primary;
                btnUnifiedFilter.FlatAppearance.BorderSize = 1;
                btnUnifiedFilter.FlatAppearance.MouseOverBackColor = BooklatTheme.SurfaceSubtle;
                btnUnifiedFilter.FlatAppearance.MouseDownBackColor = Color.FromArgb(218, 226, 244);
            }
        }

        private void ClearAllFilters()
        {
            txtSearchCatalog.Clear();
            _activeFilters = new CatalogFilterSelection();
            RefreshFilterLabel();
            RenderCatalog();
        }

        private static string DetectLccCategory(BookDisplayItem book)
        {
            string text = $"{book.Title} {book.Author} {book.SectionName} {book.ShelfOrRemarks}".ToLowerInvariant();
            foreach (var choice in LccCategories)
            {
                if (choice.Keywords.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase)))
                {
                    return choice.Label;
                }
            }
            return "A - General Works";
        }

        private List<BookDisplayItem> GetFilteredBooks()
        {
            string query = txtSearchCatalog.Text.Trim();

            return _seededBooks.Where(b =>
            {
                string sec = string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName.Trim();
                string lcc = DetectLccCategory(b);
                string text = $"{b.Title} {b.Author} {b.SectionName} {b.ShelfOrRemarks}".ToLowerInvariant();

                bool matchQuery = string.IsNullOrWhiteSpace(query) ||
                                 b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 b.Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 b.Isbn.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 sec.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 lcc.Contains(query, StringComparison.OrdinalIgnoreCase);

                bool matchStatus = _activeFilters.AvailabilityStatus switch
                {
                    "Available" => b.AvailableCopies > 0,
                    "Unavailable" => b.AvailableCopies <= 0,
                    _ => true
                };

                bool matchLcc = _activeFilters.SelectedLccLabels.Count == 0 ||
                                _activeFilters.SelectedLccLabels.Any(selected =>
                                {
                                    if (string.Equals(lcc, selected, StringComparison.OrdinalIgnoreCase)) return true;
                                    var cat = LccCategories.FirstOrDefault(c => string.Equals(c.Label, selected, StringComparison.OrdinalIgnoreCase));
                                    return cat.Keywords != null && cat.Keywords.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));
                                });

                bool matchSection = _activeFilters.SelectedSections.Count == 0 ||
                                    _activeFilters.SelectedSections.Any(s => string.Equals(s, sec, StringComparison.OrdinalIgnoreCase));

                return matchQuery && matchStatus && matchLcc && matchSection;
            }).ToList();
        }

        private void RenderCatalog()
        {
            _lastCatalogWidth = pnlCatalog.ClientSize.Width;

            pnlCatalog.SuspendLayout();
            pnlCatalog.AutoScrollPosition = Point.Empty;
            pnlCatalog.Controls.Clear();

            List<BookDisplayItem> matches = GetFilteredBooks();
            lblResultsCount.Text = $"{matches.Count} {(matches.Count == 1 ? "title" : "titles")}";

            if (matches.Count == 0)
            {
                pnlCatalog.Controls.Add(new Label
                {
                    Text = "No matching titles in sample preview.",
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(0, 16)
                });
                pnlCatalog.ResumeLayout(true);
                return;
            }

            bool groupByLcc = _activeFilters.SelectedLccLabels.Count > 0;
            var groups = matches.GroupBy(b => groupByLcc
                ? DetectLccCategory(b)
                : (string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName));

            int y = 8;
            int cardNumber = 0;
            int rowWidth = Math.Max(200, pnlCatalog.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);

            foreach (var group in groups)
            {
                pnlCatalog.Controls.Add(new Label
                {
                    Text = group.Key,
                    Font = BooklatTheme.PageTitleFont,
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true,
                    Location = new Point(0, y)
                });
                y += 38;

                FlowLayoutPanel row = new()
                {
                    Location = new Point(0, y),
                    Size = new Size(rowWidth, 282),
                    WrapContents = false,
                    AutoScroll = false
                };
                BooklatTheme.ApplyCanvas(row);

                foreach (BookDisplayItem book in group)
                {
                    bool selected = _selectedBook != null &&
                                    string.Equals(_selectedBook.Isbn, book.Isbn, StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(_selectedBook.Title, book.Title, StringComparison.OrdinalIgnoreCase);

                    Color coverColor = BookDisplayRenderer.DefaultCoverPalette[cardNumber % BookDisplayRenderer.DefaultCoverPalette.Length];
                    row.Controls.Add(BookDisplayRenderer.CreateBrowseShelfCard(
                        book,
                        coverColor,
                        selected,
                        clickedBook =>
                        {
                            _selectedBook = clickedBook;
                            RenderCatalog();
                            BookSelected?.Invoke(this, clickedBook);
                        }));
                    cardNumber++;
                }

                pnlCatalog.Controls.Add(row);
                y += 292;
            }

            pnlCatalog.ResumeLayout(true);
        }

        // Designer-wired handlers
        private void btnResetFilters_Click(object? sender, EventArgs e) => ClearAllFilters();
        private void FilterControls_Changed(object? sender, EventArgs e) => RenderCatalog();
        private void ucBrowse_Load(object? sender, EventArgs e)
        {
            LayoutCatalogAndBanner();
            RenderCatalog();
        }
    }
}