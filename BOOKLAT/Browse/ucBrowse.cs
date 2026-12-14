#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Browse;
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

        private readonly BrowseCatalogService _catalogService = new();
        private readonly Panel _pnlBorrowRulesBar;
        private readonly SegmentedPillToggle _scopeToggle;
        private readonly Button _btnCatalogTree = new();
        private readonly DataGridView _catalogTreeGrid = new();
        private readonly HashSet<string> _collapsedCatalogGroups = new(StringComparer.OrdinalIgnoreCase);
        private bool _showCatalogTreeGrid;

        private sealed record CatalogTreeGroup(string Name);

        private List<BookDisplayItem> _books = new();
        private List<BrowseThesisItemDto> _theses = new();
        private CatalogScope _activeScope = CatalogScope.All;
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

            BooklatTheme.ApplySearchField(txtSearchCatalog, height: 32, frame: pnlSearchBox);
            BooklatTheme.ApplyButtonStyle(btnSearchCatalog, ButtonRole.Primary);
            btnSearchCatalog.Font = BooklatTheme.SmallBoldFont;
            BooklatTheme.ApplyButtonStyle(btnResetFilters, ButtonRole.Secondary);
            btnResetFilters.Font = BooklatTheme.SmallBoldFont;
            StyleFilterButton(false);

            _btnCatalogTree.Text = "Tree table";
            _btnCatalogTree.Size = new Size(112, 38);
            _btnCatalogTree.Font = BooklatTheme.SmallBoldFont;
            _btnCatalogTree.Click += (_, _) => ToggleCatalogView();
            BooklatTheme.ApplyButtonStyle(_btnCatalogTree, ButtonRole.Secondary);
            pnlFilterBar.Controls.Add(_btnCatalogTree);

            _scopeToggle = new SegmentedPillToggle
            {
                Segments = new[] { "All", "Books", "Theses" },
                Size = new Size(240, 32),
                SelectedIndex = 0
            };
            _scopeToggle.SelectedIndexChanged += (_, _) =>
            {
                _activeScope = (CatalogScope)_scopeToggle.SelectedIndex;
                UpdateScopeControls();
                RenderCatalog();
            };
            pnlFilterBar.Controls.Add(_scopeToggle);
            _scopeToggle.BringToFront();

            // Replace legacy Designer strip with BorrowRulesBannerRenderer anchored below pnlCatalog
            pnlBorrowRules.Visible = false;
            _pnlBorrowRulesBar = BorrowRulesBannerRenderer.CreateBanner();
            if (!Controls.Contains(_pnlBorrowRulesBar))
            {
                Controls.Add(_pnlBorrowRulesBar);
            }

            BooklatTheme.ApplyCanvas(pnlCatalog);
            pnlCatalog.AutoScroll = true;
            InitializeCatalogTreeGrid();
            pnlCatalog.Controls.Add(_catalogTreeGrid);
            _catalogTreeGrid.Visible = false;

            btnSearchCatalog.Click += (_, _) => { txtSearchCatalog.Focus(); RenderCatalog(); };
            btnUnifiedFilter.Click += (_, _) => OpenFilterDialog();
            txtSearchCatalog.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RenderCatalog(); }
            };

            pnlSearchBox.Resize += (_, _) => pnlSearchBox.Invalidate();
            pnlFilterBar.Resize += (_, _) => LayoutSearchToolbar();

            Resize += (_, _) => LayoutCatalogAndBanner();
            pnlCatalog.SizeChanged += (_, _) =>
            {
                LayoutCatalogAndBanner();
                if (pnlCatalog.ClientSize.Width != _lastCatalogWidth) RenderCatalog();
            };

            UpdateScopeControls();
            LayoutCatalogAndBanner();
        }

        private void UpdateScopeControls()
        {
            bool isThesesOnly = _activeScope == CatalogScope.Theses;

            // Keep the toolbar controls in stable positions; the tree table supports both books and theses.
            btnUnifiedFilter.Visible = !isThesesOnly;
            _btnCatalogTree.Visible = true;
            LayoutSearchToolbar();

            txtSearchCatalog.PlaceholderText = _activeScope switch
            {
                CatalogScope.Books => "Search books by title, author, or call number",
                CatalogScope.Theses => "Search theses by title or abstract",
                _ => "Search books or theses by title, author, or call number"
            };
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

            LayoutSearchToolbar();

            pnlCatalog.Anchor = AnchorStyles.None;
            pnlCatalog.Location = new Point(sideMargin, catalogTop);
            pnlCatalog.Size = new Size(contentWidth, Math.Max(140, bannerTop - catalogTop - gap));
        }

        private void LayoutSearchToolbar()
        {
            if (pnlFilterBar == null) return;

            const int top = 12;
            const int height = 38;
            const int sideMargin = 16;
            const int gap = 10;

            int barWidth = pnlFilterBar.ClientSize.Width;
            int resetWidth = 116;
            int filterWidth = 140;
            int searchWidth = 92;

            int resetLeft = barWidth - sideMargin - resetWidth;
            btnResetFilters.Location = new Point(resetLeft, top);
            btnResetFilters.Size = new Size(resetWidth, height);

            int filterLeft = resetLeft - gap - filterWidth;
            if (btnUnifiedFilter.Visible)
            {
                btnUnifiedFilter.Location = new Point(filterLeft, top);
                btnUnifiedFilter.Size = new Size(filterWidth, height);
            }

            int treeLeft = (_btnCatalogTree.Visible ? filterLeft : resetLeft) - gap - _btnCatalogTree.Width;
            if (_btnCatalogTree.Visible)
            {
                _btnCatalogTree.Location = new Point(treeLeft, top);
            }

            int searchLeft = (_btnCatalogTree.Visible ? treeLeft : filterLeft) - gap - searchWidth;
            btnSearchCatalog.Location = new Point(searchLeft, top);
            btnSearchCatalog.Size = new Size(searchWidth, height);

            int scopeLeft = Math.Max(sideMargin, filterLeft + (filterWidth - _scopeToggle.Width) / 2);
            _scopeToggle.Location = new Point(scopeLeft, 60);
            _scopeToggle.BringToFront();

            pnlSearchBox.Location = new Point(sideMargin, top);
            pnlSearchBox.Size = new Size(
                Math.Max(220, searchLeft - sideMargin - gap),
                height);
            txtSearchCatalog.Location = new Point(12, 3);
            txtSearchCatalog.Size = new Size(
                Math.Max(196, pnlSearchBox.ClientSize.Width - 24),
                Math.Max(30, pnlSearchBox.ClientSize.Height - 6));
        }

        public async Task RefreshCatalogAsync()
        {
            await LoadCatalogFromDatabaseAsync();
            RenderCatalog();
        }

        private async Task LoadCatalogFromDatabaseAsync()
        {
            try
            {
                BrowseCatalogSnapshot snapshot = await _catalogService.GetCatalogAsync();

                _books = snapshot.Books.Select(b => new BookDisplayItem(
                    b.Isbn,
                    b.Title,
                    b.Author,
                    b.SectionName,
                    b.TotalCopies,
                    b.AvailableCopies,
                    b.ReturnPendingCopies,
                    b.CategoryName,
                    b.Pages,
                    b.Publisher,
                    b.YearPublished,
                    BorrowedCopies: b.BorrowedCopies,
                    BorrowRequestPendingCopies: b.BorrowRequestPendingCopies)).ToList();

                _theses = snapshot.Theses.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Unable to load catalog from database: {ex.Message}",
                    "Browse Catalog",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ToggleCatalogView()
        {
            _showCatalogTreeGrid = !_showCatalogTreeGrid;
            _btnCatalogTree.Text = _showCatalogTreeGrid ? "Card grid" : "Tree table";
            RenderCatalog();
        }

        private void InitializeCatalogTreeGrid()
        {
            _catalogTreeGrid.AllowUserToAddRows = false;
            _catalogTreeGrid.AllowUserToDeleteRows = false;
            _catalogTreeGrid.AllowUserToResizeRows = false;
            _catalogTreeGrid.AutoGenerateColumns = false;
            _catalogTreeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _catalogTreeGrid.BackgroundColor = Color.White;
            _catalogTreeGrid.BorderStyle = BorderStyle.None;
            _catalogTreeGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _catalogTreeGrid.ColumnHeadersHeight = 38;
            _catalogTreeGrid.EnableHeadersVisualStyles = false;
            _catalogTreeGrid.GridColor = BooklatTheme.BorderWarm;
            _catalogTreeGrid.ReadOnly = true;
            _catalogTreeGrid.RowHeadersVisible = false;
            _catalogTreeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _catalogTreeGrid.MultiSelect = false;
            _catalogTreeGrid.DefaultCellStyle.Font = BooklatTheme.SmallFont;
            _catalogTreeGrid.DefaultCellStyle.ForeColor = BooklatTheme.Primary;
            _catalogTreeGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 234, 250);
            _catalogTreeGrid.DefaultCellStyle.SelectionForeColor = BooklatTheme.Primary;
            _catalogTreeGrid.ColumnHeadersDefaultCellStyle.BackColor = BooklatTheme.Primary;
            _catalogTreeGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _catalogTreeGrid.ColumnHeadersDefaultCellStyle.Font = BooklatTheme.SmallBoldFont;
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "title", HeaderText = "Title / tree", FillWeight = 175 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "author", HeaderText = "Author", FillWeight = 110 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "isbn", HeaderText = "ISBN / QR", FillWeight = 90 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "publisher", HeaderText = "Publisher", FillWeight = 90 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "year", HeaderText = "Year", FillWeight = 45 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "pages", HeaderText = "Pages", FillWeight = 45 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "category", HeaderText = "Category / type", FillWeight = 85 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "availability", HeaderText = "Available", FillWeight = 55 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "copies", HeaderText = "Total copies", FillWeight = 55 });
            _catalogTreeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "location", HeaderText = "Section", FillWeight = 75 });
            _catalogTreeGrid.CellClick += CatalogTreeGrid_CellClick;
            _catalogTreeGrid.CellDoubleClick += CatalogTreeGrid_CellDoubleClick;
        }

        private void CatalogTreeGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _catalogTreeGrid.Rows[e.RowIndex].Tag is not CatalogTreeGroup group) return;

            if (!_collapsedCatalogGroups.Add(group.Name))
            {
                _collapsedCatalogGroups.Remove(group.Name);
            }
            RenderCatalog();
        }

        private void CatalogTreeGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _catalogTreeGrid.Rows[e.RowIndex].Tag is not BookDisplayItem book) return;
            _selectedBook = book;
            BookSelected?.Invoke(this, book);
        }

        private void RenderCatalogTreeGrid(
            IReadOnlyList<BookDisplayItem> books,
            IReadOnlyList<BrowseThesisItemDto> theses)
        {
            _catalogTreeGrid.Rows.Clear();
            _catalogTreeGrid.Dock = DockStyle.Fill;
            _catalogTreeGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _catalogTreeGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            foreach (IGrouping<string, BookDisplayItem> section in books
                .OrderBy(book => book.Title, StringComparer.OrdinalIgnoreCase)
                .GroupBy(book => string.IsNullOrWhiteSpace(book.SectionName) ? "General" : book.SectionName.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase))
            {
                AddCatalogTreeGroup(section.Key, section);
            }

            if (theses.Count > 0)
            {
                IEnumerable<BookDisplayItem> thesisItems = theses.Select(thesis => new BookDisplayItem(
                    thesis.QrCodeValue,
                    thesis.Title,
                    "Thesis Archive",
                    "Thesis Archive",
                    0,
                    0,
                    0,
                    thesis.Abstract));
                AddCatalogTreeGroup("Thesis Archive (QR Only)", thesisItems);
            }

            if (_catalogTreeGrid.Rows.Count == 0)
            {
                _catalogTreeGrid.Rows.Add("No matching titles", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            }

            _catalogTreeGrid.Visible = true;
            _catalogTreeGrid.BringToFront();
        }

        private void AddCatalogTreeGroup(string groupName, IEnumerable<BookDisplayItem> books)
        {
            bool collapsed = _collapsedCatalogGroups.Contains(groupName);
            int groupRowIndex = _catalogTreeGrid.Rows.Add(
                $"{(collapsed ? "+" : "−")}  {groupName}",
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);
            DataGridViewRow groupRow = _catalogTreeGrid.Rows[groupRowIndex];
            groupRow.Tag = new CatalogTreeGroup(groupName);
            groupRow.DefaultCellStyle.BackColor = Color.FromArgb(238, 242, 248);
            groupRow.DefaultCellStyle.Font = BooklatTheme.SmallBoldFont;
            groupRow.DefaultCellStyle.ForeColor = BooklatTheme.Primary;

            if (collapsed) return;

            foreach (BookDisplayItem book in books)
            {
                int rowIndex = _catalogTreeGrid.Rows.Add(
                    $"    └ {book.Title}",
                    book.Author,
                    BOOKLAT.Models.IsbnFormatter.FormatForDisplay(book.Isbn),
                    book.Publisher,
                    book.YearPublished > 0 ? book.YearPublished.ToString() : "—",
                    book.Pages > 0 ? book.Pages.ToString() : "—",
                    book.SectionName == "Thesis Archive" ? "Thesis" : book.ShelfOrRemarks,
                    book.AvailableCopies.ToString(),
                    book.TotalCopies.ToString(),
                    book.SectionName);
                _catalogTreeGrid.Rows[rowIndex].Tag = book;
            }
        }

        private void OpenFilterDialog()
        {
            List<string> sections = _books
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
            if (_activeScope == CatalogScope.Theses)
            {
                return new List<BookDisplayItem>();
            }

            string query = txtSearchCatalog.Text.Trim();

            return _books.Where(b =>
            {
                string sec = string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName.Trim();
                string lcc = DetectLccCategory(b);
                string text = $"{b.Title} {b.Author} {b.SectionName} {b.ShelfOrRemarks}".ToLowerInvariant();
                string compactQuery = BOOKLAT.Models.IsbnFormatter.GetCompactKey(query);
                string compactIsbn = BOOKLAT.Models.IsbnFormatter.GetCompactKey(b.Isbn);

                bool matchQuery = string.IsNullOrWhiteSpace(query) ||
                                 b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 b.Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 b.Isbn.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 compactQuery.Length > 0 && compactIsbn.Contains(compactQuery, StringComparison.OrdinalIgnoreCase) ||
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

        private List<BrowseThesisItemDto> GetFilteredTheses()
        {
            if (_activeScope == CatalogScope.Books)
            {
                return new List<BrowseThesisItemDto>();
            }

            string query = txtSearchCatalog.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                return _theses.ToList();
            }

            return _theses.Where(t =>
                t.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.Abstract.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.QrCodeValue.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void RenderCatalog()
        {
            _lastCatalogWidth = pnlCatalog.ClientSize.Width;

            pnlCatalog.SuspendLayout();
            pnlCatalog.AutoScrollPosition = Point.Empty;
            foreach (Control control in pnlCatalog.Controls.Cast<Control>().Where(control => control != _catalogTreeGrid).ToList())
            {
                pnlCatalog.Controls.Remove(control);
            }
            _catalogTreeGrid.Visible = _showCatalogTreeGrid;

            List<BookDisplayItem> bookMatches = GetFilteredBooks();
            List<BrowseThesisItemDto> thesisMatches = GetFilteredTheses();
            int totalMatches = bookMatches.Count + thesisMatches.Count;
            lblResultsCount.Text = $"{totalMatches} {(totalMatches == 1 ? "title" : "titles")}";

            if (_showCatalogTreeGrid)
            {
                RenderCatalogTreeGrid(bookMatches, thesisMatches);
                pnlCatalog.ResumeLayout(true);
                return;
            }

            if (totalMatches == 0)
            {
                pnlCatalog.Controls.Add(new Label
                {
                    Text = "No matching titles found.",
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(0, 16)
                });
                pnlCatalog.ResumeLayout(true);
                return;
            }

            int y = 8;
            int cardNumber = 0;
            int rowWidth = Math.Max(200, pnlCatalog.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);

            if (bookMatches.Count > 0)
            {
                bool groupByLcc = _activeFilters.SelectedLccLabels.Count > 0;
                var groups = bookMatches.GroupBy(b => groupByLcc
                    ? DetectLccCategory(b)
                    : (string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName));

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
            }

            if (thesisMatches.Count > 0)
            {
                pnlCatalog.Controls.Add(new Label
                {
                    Text = "Thesis Archive (QR Only)",
                    Font = BooklatTheme.PageTitleFont,
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true,
                    Location = new Point(0, y)
                });
                y += 38;

                FlowLayoutPanel thesisRow = new()
                {
                    Location = new Point(0, y),
                    Size = new Size(rowWidth, 282),
                    WrapContents = false,
                    AutoScroll = false
                };
                BooklatTheme.ApplyCanvas(thesisRow);

                foreach (BrowseThesisItemDto thesis in thesisMatches)
                {
                    var thesisCardItem = new BookDisplayItem(
                        thesis.QrCodeValue,
                        thesis.Title,
                        "Thesis Archive",
                        "Thesis Archive",
                        0,
                        0,
                        0,
                        thesis.Abstract,
                        FileLink: thesis.FileLink);

                    bool selected = _selectedBook != null &&
                                    string.Equals(_selectedBook.Isbn, thesisCardItem.Isbn, StringComparison.OrdinalIgnoreCase);

                    Color coverColor = BookDisplayRenderer.DefaultCoverPalette[cardNumber % BookDisplayRenderer.DefaultCoverPalette.Length];
                    thesisRow.Controls.Add(BookDisplayRenderer.CreateBrowseShelfCard(
                        thesisCardItem,
                        coverColor,
                        selected,
                        clickedItem =>
                        {
                            _selectedBook = clickedItem;
                            RenderCatalog();
                            BookSelected?.Invoke(this, clickedItem);
                        }));
                    cardNumber++;
                }

                pnlCatalog.Controls.Add(thesisRow);
            }

            pnlCatalog.ResumeLayout(true);
        }

        // Designer-wired handlers
        private void btnResetFilters_Click(object? sender, EventArgs e) => ClearAllFilters();
        private void FilterControls_Changed(object? sender, EventArgs e) => RenderCatalog();
        private async void ucBrowse_Load(object? sender, EventArgs e)
        {
            LayoutCatalogAndBanner();
            await LoadCatalogFromDatabaseAsync();
            RenderCatalog();
        }
    }
}