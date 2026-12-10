#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Helpers;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI
{
    public partial class ucBrowse : UserControl
    {
        private static readonly Color[] CoverColors =
        {
            Color.FromArgb(36, 72, 152),
            Color.FromArgb(14, 92, 108),
            Color.FromArgb(16, 35, 72),
            Color.FromArgb(20, 104, 62),
            Color.FromArgb(128, 48, 28),
            Color.FromArgb(88, 36, 96),
            Color.FromArgb(34, 42, 54)
        };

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

        private const int DefaultCatalogTop = 185;

        private readonly IReadOnlyList<BookDisplayItem> _seededBooks = SampleUiData.GetCatalogBooks();
        private readonly TextBox? _txtSearch;
        private readonly Button? _btnReset;
        private readonly Panel _catalogPanel;

        private readonly Button _btnFilter;
        private readonly ToolStripDropDown _filterMenu;
        private readonly List<CheckBox> _lccChecks = new();
        private readonly List<CheckBox> _sectionChecks = new();
        private string _statusFilter = "All Status";
        private BookDisplayItem? _selectedBook;

        public event EventHandler<BookDisplayItem>? BookSelected;
        public BookDisplayItem? SelectedBook => _selectedBook;

        public ucBrowse()
        {
            InitializeComponent();

            _txtSearch = Controls.Find("txtSearch", true).FirstOrDefault() as TextBox;
            _btnReset = Controls.Find("btnResetFilters", true).FirstOrDefault() as Button
                        ?? FindAllControls(this).OfType<Button>()
                           .FirstOrDefault(b => b.Text.Contains("Reset", StringComparison.OrdinalIgnoreCase));

            _btnFilter = new Button
            {
                Name = "btnUnifiedFilter",
                Text = "Filters ▾",
                Size = new Size(135, 34),
                Cursor = Cursors.Hand
            };

            _filterMenu = new ToolStripDropDown
            {
                AutoClose = true,
                Padding = new Padding(0),
                BackColor = BooklatTheme.Surface
            };

            _catalogPanel = new Panel
            {
                AutoScroll = true,
                BackColor = BooklatTheme.Canvas
            };
            Controls.Add(_catalogPanel);

            CreateFilterMenu();
            HookEvents();
            PositionFilterButton();
            RenderCatalog();
        }

        private void HookEvents()
        {
            _btnFilter.Click += (_, _) =>
            {
                if (_filterMenu.Visible) _filterMenu.Close();
                else _filterMenu.Show(_btnFilter.PointToScreen(new Point(0, _btnFilter.Height + 4)));
            };

            if (_txtSearch != null) _txtSearch.TextChanged += (_, _) => RenderCatalog();
            if (_btnReset != null) _btnReset.Click += (_, _) => ClearAllFilters();

            Resize += (_, _) => { PositionFilterButton(); RenderCatalog(); };
            VisibleChanged += (_, _) => { if (Visible) PositionFilterButton(); };
        }

        private void PositionFilterButton()
        {
            Control bar = _btnReset?.Parent ?? _txtSearch?.Parent ?? this;
            if (_btnFilter.Parent != bar)
            {
                _btnFilter.Parent?.Controls.Remove(_btnFilter);
                bar.Controls.Add(_btnFilter);
            }

            const int gap = 10;
            const int filterWidth = 135;
            const int btnHeight = 34;
            const int rightPad = 16;

            int barWidth = Math.Max(300, bar.ClientSize.Width);
            int rowTop = _btnReset != null && _btnReset.Parent == bar && _btnReset.Top > 0
                ? _btnReset.Top
                : (_txtSearch != null && _txtSearch.Top > 0 ? Math.Max(6, _txtSearch.Top - 3) : 10);

            int rightEdge = _btnReset != null && _btnReset.Parent == bar && _btnReset.Width > 0
                ? Math.Max(filterWidth + gap + rightPad, barWidth - rightPad - _btnReset.Width - gap)
                : Math.Max(filterWidth + gap + rightPad, barWidth - rightPad);

            int filterLeft = rightEdge - filterWidth;

            if (_btnReset != null && _btnReset.Parent == bar)
            {
                _btnReset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                _btnReset.Dock = DockStyle.None;
                _btnReset.Height = btnHeight;
                _btnReset.Top = rowTop;
                _btnReset.Visible = true;
                _btnReset.BringToFront();
            }

            _btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnFilter.Dock = DockStyle.None;
            _btnFilter.Size = new Size(filterWidth, btnHeight);
            _btnFilter.Location = new Point(filterLeft, rowTop);
            _btnFilter.Visible = true;
            _btnFilter.BringToFront();

            int active = _lccChecks.Count(c => c.Checked)
                       + _sectionChecks.Count(c => c.Checked)
                       + (_statusFilter != "All Status" ? 1 : 0);
            StyleFilterButton(active > 0);

            if (_txtSearch != null && _txtSearch.Parent == bar)
            {
                _txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _txtSearch.Dock = DockStyle.None;
                int searchLeft = Math.Max(14, _txtSearch.Left);
                int searchWidth = Math.Max(80, filterLeft - gap - searchLeft);
                _txtSearch.Location = new Point(searchLeft, rowTop + 2);
                _txtSearch.Size = new Size(searchWidth, 30);
                _txtSearch.Visible = true;
                _txtSearch.BringToFront();
            }

            int barBottom = bar == this
                ? DefaultCatalogTop
                : PointToClient(bar.Parent?.PointToScreen(bar.Location) ?? bar.Location).Y + Math.Max(46, bar.Height);

            int catalogTop = Math.Max(DefaultCatalogTop, barBottom + 14);
            _catalogPanel.Location = new Point(28, catalogTop);
            _catalogPanel.Size = new Size(
                Math.Max(400, ClientSize.Width - 56),
                Math.Max(200, ClientSize.Height - catalogTop - 16));
            _catalogPanel.BringToFront();
        }

        private void RefreshFilterLabel()
        {
            int active = _lccChecks.Count(c => c.Checked)
                       + _sectionChecks.Count(c => c.Checked)
                       + (_statusFilter != "All Status" ? 1 : 0);

            _btnFilter.Text = active > 0 ? $"Filters ({active}) • ▾" : "Filters ▾";
            StyleFilterButton(active > 0);
        }

        private void StyleFilterButton(bool hasActiveFilters)
        {
            _btnFilter.FlatStyle = FlatStyle.Flat;
            _btnFilter.Font = BooklatTheme.BoldFont;

            if (hasActiveFilters)
            {
                _btnFilter.BackColor = BooklatTheme.AccentGold;
                _btnFilter.ForeColor = BooklatTheme.Primary;
                _btnFilter.FlatAppearance.BorderColor = BooklatTheme.Primary;
                _btnFilter.FlatAppearance.BorderSize = 2;
                _btnFilter.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 170, 0);
                _btnFilter.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 152, 0);
            }
            else
            {
                _btnFilter.BackColor = Color.FromArgb(245, 247, 252);
                _btnFilter.ForeColor = BooklatTheme.Primary;
                _btnFilter.FlatAppearance.BorderColor = BooklatTheme.Primary;
                _btnFilter.FlatAppearance.BorderSize = 1;
                _btnFilter.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 237, 248);
                _btnFilter.FlatAppearance.MouseDownBackColor = Color.FromArgb(218, 226, 244);
            }
        }

        private void CreateFilterMenu()
        {
            _lccChecks.Clear();
            _sectionChecks.Clear();
            _filterMenu.Items.Clear();

            FlowLayoutPanel menuStack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = BooklatTheme.Surface,
                Padding = new Padding(12),
                Margin = Padding.Empty
            };

            Panel header = new Panel { Width = 270, Height = 26, BackColor = BooklatTheme.Surface };
            header.Controls.Add(new Label
            {
                Text = "Filter Settings",
                Font = BooklatTheme.BoldFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(0, 3)
            });

            LinkLabel clearLink = new LinkLabel
            {
                Text = "Clear all",
                Font = BooklatTheme.BodyFont,
                LinkColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(215, 3)
            };
            clearLink.LinkClicked += (_, _) => ClearAllFilters();
            header.Controls.Add(clearLink);
            menuStack.Controls.Add(header);

            menuStack.Controls.Add(new Label
            {
                Text = "LCC CATEGORY",
                Font = BooklatTheme.BoldFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 2)
            });

            FlowLayoutPanel lccBox = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Width = 265,
                Height = 150,
                AutoScroll = true,
                BackColor = BooklatTheme.Canvas,
                Padding = new Padding(4)
            };

            foreach (var choice in LccCategories)
            {
                CheckBox chk = new CheckBox
                {
                    Text = choice.Label,
                    Tag = choice,
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true
                };
                chk.CheckedChanged += (_, _) => { RefreshFilterLabel(); RenderCatalog(); };
                _lccChecks.Add(chk);
                lccBox.Controls.Add(chk);
            }
            menuStack.Controls.Add(lccBox);

            menuStack.Controls.Add(new Label
            {
                Text = "SECTION",
                Font = BooklatTheme.BoldFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 2)
            });

            var sections = _seededBooks
                .Select(b => string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s);

            foreach (string section in sections)
            {
                CheckBox chkSec = new CheckBox
                {
                    Text = section,
                    Tag = section,
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true
                };
                chkSec.CheckedChanged += (_, _) => { RefreshFilterLabel(); RenderCatalog(); };
                _sectionChecks.Add(chkSec);
                menuStack.Controls.Add(chkSec);
            }

            menuStack.Controls.Add(new Label
            {
                Text = "AVAILABILITY",
                Font = BooklatTheme.BoldFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 2)
            });

            FlowLayoutPanel statusRow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            foreach (string status in new[] { "All Status", "Available", "Unavailable" })
            {
                RadioButton rb = new RadioButton
                {
                    Text = status,
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true,
                    Checked = status == "All Status"
                };
                rb.CheckedChanged += (_, _) =>
                {
                    if (!rb.Checked) return;
                    _statusFilter = status;
                    RefreshFilterLabel();
                    RenderCatalog();
                };
                statusRow.Controls.Add(rb);
            }
            menuStack.Controls.Add(statusRow);

            _filterMenu.Items.Add(new ToolStripControlHost(menuStack)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = true
            });
        }

        private void ClearAllFilters()
        {
            _txtSearch?.Clear();
            foreach (CheckBox c in _lccChecks) c.Checked = false;
            foreach (CheckBox c in _sectionChecks) c.Checked = false;

            _statusFilter = "All Status";
            foreach (ToolStripItem item in _filterMenu.Items)
            {
                if (item is ToolStripControlHost host && host.Control != null)
                {
                    foreach (RadioButton rb in FindAllControls(host.Control).OfType<RadioButton>())
                    {
                        rb.Checked = rb.Text == "All Status";
                    }
                }
            }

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
            string query = (_txtSearch?.Text ?? string.Empty).Trim();

            var checkedLcc = _lccChecks
                .Where(c => c.Checked && c.Tag is (string, string, string[]))
                .Select(c => ((string Code, string Label, string[] Keywords))c.Tag!)
                .ToList();

            var checkedSections = _sectionChecks
                .Where(c => c.Checked && c.Tag is string)
                .Select(c => (string)c.Tag!)
                .ToList();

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

                bool matchStatus = _statusFilter switch
                {
                    "Available" => b.AvailableCopies > 0,
                    "Unavailable" => b.AvailableCopies <= 0,
                    _ => true
                };

                bool matchLcc = checkedLcc.Count == 0 || checkedLcc.Any(c =>
                    string.Equals(lcc, c.Label, StringComparison.OrdinalIgnoreCase) ||
                    c.Keywords.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase)));

                bool matchSection = checkedSections.Count == 0 ||
                                    checkedSections.Any(s => string.Equals(s, sec, StringComparison.OrdinalIgnoreCase));

                return matchQuery && matchStatus && matchLcc && matchSection;
            }).ToList();
        }

        private void RenderCatalog()
        {
            _catalogPanel.SuspendLayout();
            _catalogPanel.Controls.Clear();

            List<BookDisplayItem> matches = GetFilteredBooks();
            UpdateTitlesCountLabel(matches.Count);

            if (matches.Count == 0)
            {
                _catalogPanel.Controls.Add(new Label
                {
                    Text = "No matching titles in sample preview.",
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(0, 16)
                });
                _catalogPanel.ResumeLayout(true);
                return;
            }

            bool groupByLcc = _lccChecks.Any(c => c.Checked);
            var groups = matches.GroupBy(b => groupByLcc
                ? DetectLccCategory(b)
                : (string.IsNullOrWhiteSpace(b.SectionName) ? "General" : b.SectionName));

            int y = 8;
            int cardNumber = 0;
            int rowWidth = Math.Max(600, _catalogPanel.ClientSize.Width - 24);

            foreach (var group in groups)
            {
                _catalogPanel.Controls.Add(new Label
                {
                    Text = group.Key,
                    Font = new Font("Georgia", 15F, FontStyle.Bold),
                    ForeColor = BooklatTheme.Primary,
                    AutoSize = true,
                    Location = new Point(0, y)
                });
                y += 38;

                FlowLayoutPanel row = new FlowLayoutPanel
                {
                    Location = new Point(0, y),
                    Size = new Size(rowWidth, 275),
                    WrapContents = false,
                    AutoScroll = false,
                    BackColor = BooklatTheme.Canvas
                };

                foreach (BookDisplayItem book in group)
                {
                    bool selected = _selectedBook != null &&
                                    string.Equals(_selectedBook.Isbn, book.Isbn, StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(_selectedBook.Title, book.Title, StringComparison.OrdinalIgnoreCase);

                    row.Controls.Add(MakeBookCard(book, CoverColors[cardNumber % CoverColors.Length], selected));
                    cardNumber++;
                }

                _catalogPanel.Controls.Add(row);
                y += 296;
            }

            _catalogPanel.ResumeLayout(true);
        }

        private void UpdateTitlesCountLabel(int count)
        {
            foreach (Label lbl in Controls.OfType<Label>())
            {
                if (lbl.Text.EndsWith("titles", StringComparison.OrdinalIgnoreCase) ||
                    lbl.Text.EndsWith("title", StringComparison.OrdinalIgnoreCase) ||
                    lbl.Name.Contains("TitleCount", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Text = $"{count} {(count == 1 ? "title" : "titles")}";
                }
            }
        }

        private Panel MakeBookCard(BookDisplayItem book, Color coverColor, bool isSelected)
        {
            const int cardWidth = 154;
            const int coverHeight = 205;

            Panel card = new Panel
            {
                Size = new Size(cardWidth, 266),
                Margin = new Padding(0, 0, 14, 0),
                BackColor = BooklatTheme.Canvas,
                Cursor = Cursors.Hand
            };

            Panel cover = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(cardWidth, coverHeight),
                BackColor = coverColor,
                Cursor = Cursors.Hand
            };

            if (isSelected)
            {
                cover.Paint += (_, e) =>
                {
                    using Pen pen = new Pen(BooklatTheme.AccentGold, 3F);
                    e.Graphics.DrawRectangle(pen, 1.5F, 1.5F, cover.Width - 3F, cover.Height - 3F);
                };
            }

            cover.Controls.Add(new Panel { Location = new Point(0, 0), Size = new Size(10, coverHeight), BackColor = Color.FromArgb(30, 0, 0, 0) });
            cover.Controls.Add(new Panel { Location = new Point(22, 20), Size = new Size(22, 3), BackColor = BooklatTheme.AccentGold });
            cover.Controls.Add(new Label
            {
                Text = book.Title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 22),
                Size = new Size(cardWidth - 32, 95),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            });
            cover.Controls.Add(new Label
            {
                Text = book.Author,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(220, 255, 255, 255),
                Location = new Point(22, coverHeight - 28),
                Size = new Size(cardWidth - 32, 18),
                BackColor = Color.Transparent,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            });

            bool available = book.AvailableCopies > 0;
            card.Controls.Add(cover);
            card.Controls.Add(new Label
            {
                Text = book.Title,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                ForeColor = BooklatTheme.Primary,
                Location = new Point(0, coverHeight + 1),
                Size = new Size(cardWidth, 24),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            });
            card.Controls.Add(new Label
            {
                Text = available ? "• Available" : "• Unavailable",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = available ? Color.FromArgb(22, 138, 72) : BooklatTheme.Danger,
                Location = new Point(0, coverHeight + 28),
                Size = new Size(cardWidth, 18),
                Cursor = Cursors.Hand
            });

            foreach (Control ctrl in FindAllControls(card).Prepend(card))
            {
                ctrl.Click += (_, _) =>
                {
                    _selectedBook = book;
                    RenderCatalog();
                    BookSelected?.Invoke(this, book);
                };
            }

            return card;
        }

        private static IEnumerable<Control> FindAllControls(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                foreach (Control nested in FindAllControls(child)) yield return nested;
            }
        }

        private void btnResetFilters_Click(object? sender, EventArgs e) => ClearAllFilters();
        private void FilterControls_Changed(object? sender, EventArgs e) => RenderCatalog();
        private void ucBrowse_Load(object? sender, EventArgs e)
        {
            PositionFilterButton();
            RenderCatalog();
        }
    }
}