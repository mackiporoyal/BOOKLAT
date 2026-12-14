#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT;
using BOOKLAT.Core.Manage;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Manage
{
    public enum CatalogEntryType { Book, Thesis }

    public sealed record CatalogItemRecord(
        string Id,
        CatalogEntryType Type,
        string Title,
        string AuthorOrResearchers,
        string Identifier,
        string CategoryCode,
        string SectionOrDept,
        string AcquisitionSource,
        string AccessionNumber,
        int AvailableCopies,
        int CopiesCount,
        int QueueCount,
        string Publisher,
        int CopiesOrYear,
        int Pages,
        decimal Cost,
        string Synopsis,
        string Remarks,
        string? FileLink,
        string Status,
        bool IsActive = true,
        string AccessionNumbers = "",
        DateTime? DateReceived = null,
        string CallNumber = "",
        string Edition = "",
        int Volumes = 0,
        int ReturnPendingCopies = 0,
        int BorrowedCopies = 0,
        int BorrowRequestPendingCopies = 0)
    {
        public string CopiesRatioText =>
            Type == CatalogEntryType.Book ? $"{AvailableCopies}/{CopiesCount}" : "—";

        public string EffectiveAvailabilityStatus
        {
            get
            {
                if (Type == CatalogEntryType.Thesis) return "Archive only";
                if (AvailableCopies > 0)
                    return BorrowRequestPendingCopies > 0 || ReturnPendingCopies > 0
                        ? "Available · Requests pending"
                        : "Available — request to borrow";
                if (ReturnPendingCopies > 0) return "Return request pending";
                if (BorrowRequestPendingCopies > 0) return "Borrow request pending";
                if (BorrowedCopies > 0) return "Currently borrowed";
                return QueueCount > 0 ? "Queue active" : "Unavailable";
            }
        }
    }

    public partial class ucManageBooksThesis : UserControl
    {
        private readonly List<CatalogItemRecord> _records = new();
        private readonly ManageCatalogService _catalogService = new();
        private SegmentedFilterBar _filterBar = null!;
        private int _actorStaffId;
        private string _activeFilter = "All";
        private string _appliedSearchQuery = string.Empty;
        private string? _checkedRecordId;
        private bool _updatingCheckboxes;

        public event EventHandler<string>? ActivityRecorded;

        public ucManageBooksThesis()
        {
            InitializeComponent();
            BooklatTheme.ApplySearchField(txtSearch, height: 38);
            BooklatTheme.ApplyButtonStyle(btnSearch, ButtonRole.Primary);
            WireEventsAndFilterBar();
            SyncCategoryEditButtons();
            RefreshGrid();
        }

        private void WireEventsAndFilterBar()
        {
            btnAddBook.Click += BtnAddBook_Click;
            btnDeleteBook.Click += BtnDeleteBook_Click;
            btnAddThesis.Click += BtnAddThesis_Click;
            btnDeleteThesis.Click += BtnDeleteThesis_Click;

            btnSearch.Click += (_, _) => RunSearch();
            btnClearSearch.Click += (_, _) =>
            {
                txtSearch.Clear();
                _appliedSearchQuery = string.Empty;
                RefreshGrid();
            };

            btnEditBook.Click += BtnEditBook_Click;
            btnCopyIsbn.Click += BtnCopyIsbn_Click;
            btnEditThesis.Click += BtnEditThesis_Click;

            txtSearch.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    RunSearch();
                }
            };
            txtSearch.TextChanged += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text) && !string.IsNullOrEmpty(_appliedSearchQuery))
                {
                    _appliedSearchQuery = string.Empty;
                    RefreshGrid();
                }
            };

            _filterBar = new SegmentedFilterBar(new[] { "All", "Book", "Thesis" })
            {
                Dock = DockStyle.Fill
            };
            _filterBar.SelectionChanged += (_, selected) =>
            {
                _activeFilter = selected;
                SyncCategoryEditButtons();
                RefreshGrid();
            };
            pnlFilterHost.Controls.Add(_filterBar);

            gridCatalog.CurrentCellDirtyStateChanged += Grid_CurrentCellDirtyStateChanged;
            gridCatalog.CellValueChanged += Grid_CellValueChanged;
            gridCatalog.CellClick += Grid_CellClick;
        }

        public async Task LoadCatalogAsync(int actorStaffId)
        {
            _actorStaffId = actorStaffId;
            try
            {
                IReadOnlyList<ManageCatalogItem> catalog = await _catalogService.GetCatalogAsync();
                _records.Clear();
                _records.AddRange(catalog.Select(item => new CatalogItemRecord(
                    item.Id,
                    item.IsThesis ? CatalogEntryType.Thesis : CatalogEntryType.Book,
                    item.Title,
                    item.AuthorOrResearchers,
                    item.Identifier,
                    item.CategoryCode,
                    item.SectionName,
                    item.AcquisitionSource,
                    item.AccessionNumber,
                    item.AvailableCopies,
                    item.TotalCopies,
                    item.QueueCount,
                    item.Publisher,
                    item.YearPublished,
                    item.Pages,
                    item.Cost,
                    item.Synopsis,
                    item.Remarks,
                    item.FileLink,
                    item.Status,
                    item.IsActive,
                    item.AccessionNumbers,
                    item.DateReceived,
                    item.CallNumber,
                    item.Edition,
                    item.Volumes,
                    item.ReturnPendingCopies,
                    item.BorrowedCopies,
                    item.BorrowRequestPendingCopies)));
                _checkedRecordId = null;
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to load Manage catalog from database: {ex.Message}",
                    "Manage Books & Thesis", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RunSearch()
        {
            _appliedSearchQuery = txtSearch.Text.Trim();
            RefreshGrid();
        }

        private void Grid_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (gridCatalog.IsCurrentCellDirty && gridCatalog.CurrentCell?.OwningColumn?.Name == "colSelect")
            {
                gridCatalog.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void Grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_updatingCheckboxes || e.RowIndex < 0 || e.RowIndex >= gridCatalog.Rows.Count) return;
            if (gridCatalog.Columns[e.ColumnIndex].Name != "colSelect") return;

            bool isChecked = gridCatalog.Rows[e.RowIndex].Cells["colSelect"].Value is true;
            var targetRecord = gridCatalog.Rows[e.RowIndex].Tag as CatalogItemRecord;

            _updatingCheckboxes = true;
            try
            {
                for (int i = 0; i < gridCatalog.Rows.Count; i++)
                {
                    gridCatalog.Rows[i].Cells["colSelect"].Value = (i == e.RowIndex) && isChecked;
                }

                _checkedRecordId = isChecked ? targetRecord?.Id : null;

                if (isChecked)
                {
                    gridCatalog.ClearSelection();
                    gridCatalog.Rows[e.RowIndex].Selected = true;
                }
            }
            finally
            {
                _updatingCheckboxes = false;
            }
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_updatingCheckboxes || e.RowIndex < 0 || e.RowIndex >= gridCatalog.Rows.Count) return;
            if (gridCatalog.Columns[e.ColumnIndex].Name == "colSelect") return;

            var clickedRecord = gridCatalog.Rows[e.RowIndex].Tag as CatalogItemRecord;
            _checkedRecordId = clickedRecord?.Id;
            ApplySingleCheckboxState();
        }

        private void ApplySingleCheckboxState()
        {
            _updatingCheckboxes = true;
            try
            {
                for (int i = 0; i < gridCatalog.Rows.Count; i++)
                {
                    var rec = gridCatalog.Rows[i].Tag as CatalogItemRecord;
                    bool shouldCheck = rec != null && rec.Id == _checkedRecordId;
                    gridCatalog.Rows[i].Cells["colSelect"].Value = shouldCheck;
                    gridCatalog.Rows[i].Selected = shouldCheck;
                }
            }
            finally
            {
                _updatingCheckboxes = false;
            }
        }

        private CatalogItemRecord? GetCheckedOrSelectedRecord(CatalogEntryType requiredType)
        {
            if (!string.IsNullOrEmpty(_checkedRecordId))
            {
                CatalogItemRecord? checkedRec = _records.FirstOrDefault(r => r.Id == _checkedRecordId && r.Type == requiredType);
                if (checkedRec != null) return checkedRec;
            }

            if (gridCatalog.CurrentRow?.Tag is CatalogItemRecord current && current.Type == requiredType)
            {
                return current;
            }

            return _records.FirstOrDefault(r => r.Type == requiredType);
        }

        private void SyncCategoryEditButtons()
        {
            bool showingBooks = string.Equals(_activeFilter, "Book", StringComparison.OrdinalIgnoreCase);
            bool showingTheses = string.Equals(_activeFilter, "Thesis", StringComparison.OrdinalIgnoreCase);
            btnEditBook.Visible = showingBooks;
            btnCopyIsbn.Visible = !showingTheses;
            btnEditThesis.Visible = showingTheses;
        }

        private CatalogItemRecord? GetSelectedBookRecord()
        {
            if (!string.IsNullOrEmpty(_checkedRecordId))
                return _records.FirstOrDefault(record => record.Id == _checkedRecordId && record.Type == CatalogEntryType.Book);

            return gridCatalog.CurrentRow?.Tag is CatalogItemRecord current && current.Type == CatalogEntryType.Book
                ? current
                : null;
        }

        private void BtnCopyIsbn_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? selected = GetSelectedBookRecord();
            if (selected == null)
            {
                MessageBox.Show(this, "Select a book row first to copy its ISBN.", "Copy ISBN",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string formattedIsbn = BOOKLAT.Models.IsbnFormatter.FormatForDisplay(selected.Identifier);
                Clipboard.SetText(formattedIsbn);
                MessageBox.Show(this, $"ISBN copied: {formattedIsbn}", "Copy ISBN",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to copy the ISBN to the clipboard.\r\n{ex.Message}",
                    "Copy ISBN failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAddBook_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmAddBookDialog();
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.ResultData is not BookFormData d) return;

            try
            {
                await _catalogService.AddBookAsync(new ManageBookCommand(
                    d.Title, d.Author, d.Isbn, d.CategoryCode, d.SectionName, d.AcquisitionSource,
                    d.AccessionNumber, d.AvailableCopies, d.CopiesCount, d.Publisher, d.YearPublished,
                    d.Pages, d.Cost, d.Synopsis, d.Remarks, d.Status,
                    d.DateReceived, d.CallNumber, d.Edition, d.Volumes), _actorStaffId);
                await LoadCatalogAsync(_actorStaffId);
                _checkedRecordId = d.Isbn;
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Added book: \"{d.Title}\" ({d.AvailableCopies}/{d.CopiesCount} copies)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Add book failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEditBook_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? target = GetCheckedOrSelectedRecord(CatalogEntryType.Book);
            if (target == null)
            {
                MessageBox.Show(this, "No book record available to edit.", "Edit book",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new frmAddBookDialog(target, isEdit: true);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.ResultData != null)
            {
                BookFormData d = dlg.ResultData;
                try
                {
                    await _catalogService.UpdateBookAsync(target.Identifier, new ManageBookCommand(
                        d.Title, d.Author, d.Isbn, d.CategoryCode, d.SectionName, d.AcquisitionSource,
                        d.AccessionNumber, d.AvailableCopies, d.CopiesCount, d.Publisher, d.YearPublished,
                        d.Pages, d.Cost, d.Synopsis, d.Remarks, d.Status,
                        d.DateReceived, d.CallNumber, d.Edition, d.Volumes), _actorStaffId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Edit book failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                await LoadCatalogAsync(_actorStaffId);
                _checkedRecordId = target.Id;
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Edited book: \"{d.Title}\" ({d.AvailableCopies}/{d.CopiesCount} copies)");
            }
        }

        private async void BtnDeleteBook_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? selected = GetCheckedOrSelectedRecord(CatalogEntryType.Book);
            using var dlg = new frmDeleteBookDialog(selected?.Title, selected?.Identifier);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.ResultData is not DeleteLookupData q) return;

            CatalogItemRecord? match = _records.FirstOrDefault(r =>
                r.Type == CatalogEntryType.Book &&
                ((!string.IsNullOrWhiteSpace(q.CodeOrIsbn) && r.Identifier.Equals(q.CodeOrIsbn, StringComparison.OrdinalIgnoreCase)) ||
                 (!string.IsNullOrWhiteSpace(q.Title) && r.Title.Contains(q.Title, StringComparison.OrdinalIgnoreCase))));
            try
            {
                await _catalogService.DeleteBookAsync(q.Title, q.CodeOrIsbn, _actorStaffId);
                if (match is not null && _checkedRecordId == match.Id) _checkedRecordId = null;
                await LoadCatalogAsync(_actorStaffId);
                ActivityRecorded?.Invoke(this, $"Deleted book: \"{match?.Title ?? q.Title}\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Delete book failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAddThesis_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmAddThesisDialog();
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.ResultData is not ThesisFormData d) return;

            string? storedFileLink = null;
            try
            {
                storedFileLink = PrepareThesisPdf(d.FileLink);
                await _catalogService.AddThesisAsync(new ManageThesisCommand(
                    d.Title, d.AbstractText, storedFileLink, !string.Equals(d.Status, "Archived", StringComparison.OrdinalIgnoreCase)), _actorStaffId);
                await LoadCatalogAsync(_actorStaffId);
                ActivityRecorded?.Invoke(this, $"Added thesis: \"{d.Title}\"");
            }
            catch (Exception ex)
            {
                ThesisPdfHosting.DeleteStoredPdf(storedFileLink);
                MessageBox.Show(this, ex.Message, "Add thesis failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEditThesis_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? target = GetCheckedOrSelectedRecord(CatalogEntryType.Thesis);
            if (target == null)
            {
                MessageBox.Show(this, "No thesis record available to edit.", "Edit thesis",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new frmAddThesisDialog(target, isEdit: true);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.ResultData is not ThesisFormData d) return;

            string? storedFileLink = null;
            try
            {
                if (!int.TryParse(target.Id, out int thesisId))
                    throw new InvalidOperationException("The selected thesis has an invalid record ID.");
                storedFileLink = PrepareThesisPdf(d.FileLink);
                await _catalogService.UpdateThesisAsync(thesisId, new ManageThesisCommand(
                    d.Title, d.AbstractText, storedFileLink, !string.Equals(d.Status, "Archived", StringComparison.OrdinalIgnoreCase)), _actorStaffId);
                if (!string.Equals(storedFileLink, target.FileLink, StringComparison.OrdinalIgnoreCase))
                    ThesisPdfHosting.DeleteStoredPdf(target.FileLink);
                _checkedRecordId = target.Id;
                await LoadCatalogAsync(_actorStaffId);
                ActivityRecorded?.Invoke(this, $"Edited thesis: \"{d.Title}\"");
            }
            catch (Exception ex)
            {
                if (storedFileLink != target.FileLink) ThesisPdfHosting.DeleteStoredPdf(storedFileLink);
                MessageBox.Show(this, ex.Message, "Edit thesis failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string? PrepareThesisPdf(string? fileLink)
        {
            if (string.IsNullOrWhiteSpace(fileLink) || ThesisPdfHosting.IsStoredPdf(fileLink)) return fileLink;
            return ThesisPdfHosting.StorePdf(fileLink);
        }

        private async void BtnDeleteThesis_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? selected = GetCheckedOrSelectedRecord(CatalogEntryType.Thesis);
            using var dlg = new frmDeleteThesisDialog(selected?.Title, selected?.Identifier);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.ResultData is not DeleteLookupData q) return;

            CatalogItemRecord? match = _records.FirstOrDefault(r =>
                r.Type == CatalogEntryType.Thesis &&
                ((!string.IsNullOrWhiteSpace(q.CodeOrIsbn) && r.Identifier.Equals(q.CodeOrIsbn, StringComparison.OrdinalIgnoreCase)) ||
                 (!string.IsNullOrWhiteSpace(q.Title) && r.Title.Contains(q.Title, StringComparison.OrdinalIgnoreCase))));
            try
            {
                await _catalogService.DeleteThesisAsync(q.Title, q.CodeOrIsbn, _actorStaffId);
                if (match is not null && _checkedRecordId == match.Id) _checkedRecordId = null;
                await LoadCatalogAsync(_actorStaffId);
                ActivityRecorded?.Invoke(this, $"Deleted thesis: \"{match?.Title ?? q.Title}\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Delete thesis failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            string q = _appliedSearchQuery;

            IEnumerable<CatalogItemRecord> rows = _records.Where(r =>
            {
                bool matchesType = _activeFilter switch
                {
                    "Book" => r.Type == CatalogEntryType.Book,
                    "Thesis" => r.Type == CatalogEntryType.Thesis,
                    _ => true
                };

                if (!matchesType) return false;
                if (string.IsNullOrEmpty(q)) return true;

                string compactQuery = BOOKLAT.Models.IsbnFormatter.GetCompactKey(q);
                string compactIdentifier = BOOKLAT.Models.IsbnFormatter.GetCompactKey(r.Identifier);
                return r.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.AuthorOrResearchers.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.Identifier.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || compactIdentifier.Contains(compactQuery, StringComparison.OrdinalIgnoreCase)
                    || r.AccessionNumbers.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.SectionOrDept.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.CategoryCode.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.EffectiveAvailabilityStatus.Contains(q, StringComparison.OrdinalIgnoreCase);
            });

            gridCatalog.Rows.Clear();
            foreach (CatalogItemRecord item in rows)
            {
                string statusText = item.EffectiveAvailabilityStatus;
                int rowIndex = gridCatalog.Rows.Add(
                    item.Id == _checkedRecordId,
                    item.Type == CatalogEntryType.Thesis ? "Thesis" : "Book",
                    item.Title,
                    item.AuthorOrResearchers,
                    item.Type == CatalogEntryType.Book ? BOOKLAT.Models.IsbnFormatter.FormatForDisplay(item.Identifier) : item.Identifier,
                    item.AccessionNumbers,
                    item.SectionOrDept,
                    item.CopiesRatioText,
                    item.CopiesOrYear,
                    statusText);

                gridCatalog.Rows[rowIndex].Tag = item;
                gridCatalog.Rows[rowIndex].Cells["colStatus"].ToolTipText = statusText;
                if (statusText.StartsWith("Available", StringComparison.OrdinalIgnoreCase))
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(22, 128, 61);
                else if (statusText.Contains("pending", StringComparison.OrdinalIgnoreCase) ||
                         statusText == "Currently borrowed" || statusText == "Queue active")
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(180, 110, 0);
                else if (statusText == "Unavailable")
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                else
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(16, 35, 72);
            }

            if (gridCatalog.Rows.Count > 0)
            {
                int indexToSelect = 0;
                if (!string.IsNullOrEmpty(_checkedRecordId))
                {
                    for (int i = 0; i < gridCatalog.Rows.Count; i++)
                    {
                        if ((gridCatalog.Rows[i].Tag as CatalogItemRecord)?.Id == _checkedRecordId)
                        {
                            indexToSelect = i;
                            break;
                        }
                    }
                }

                gridCatalog.CurrentCell = gridCatalog.Rows[indexToSelect].Cells["colTitle"];
                gridCatalog.Rows[indexToSelect].Selected = true;
            }

            int books = _records.Count(x => x.Type == CatalogEntryType.Book);
            int totalAvailable = _records.Where(x => x.Type == CatalogEntryType.Book).Sum(x => x.AvailableCopies);
            int totalCopies = _records.Where(x => x.Type == CatalogEntryType.Book).Sum(x => x.CopiesCount);
            int thesis = _records.Count(x => x.Type == CatalogEntryType.Thesis);
            string searchSuffix = string.IsNullOrEmpty(q) ? string.Empty : $" · Search: \"{q}\"";
            lblSummary.Text = $"Showing {gridCatalog.Rows.Count} of {_records.Count} records ({books} books · {totalAvailable}/{totalCopies} copies available · {thesis} thesis papers){searchSuffix}";
        }

        private sealed class SegmentedFilterBar : Control
        {
            private readonly string[] _options;
            private readonly int _segmentWidth = 112;
            private int _selectedIndex;
            private int _hoverIndex = -1;

            public event EventHandler<string>? SelectionChanged;

            public SegmentedFilterBar(string[] options)
            {
                _options = options;
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
                BackColor = Color.FromArgb(250, 246, 238);
                Cursor = Cursors.Hand;
                Size = new Size(options.Length * _segmentWidth + 2, 42);
            }

            private int HitTest(Point pt)
            {
                for (int i = 0; i < _options.Length; i++)
                {
                    var rect = new Rectangle(1 + i * _segmentWidth, 1, _segmentWidth, Height - 2);
                    if (rect.Contains(pt)) return i;
                }
                return -1;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int idx = HitTest(e.Location);
                if (idx != _hoverIndex)
                {
                    _hoverIndex = idx;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (_hoverIndex != -1)
                {
                    _hoverIndex = -1;
                    Invalidate();
                }
            }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);
                if (e.Button != MouseButtons.Left) return;
                int idx = HitTest(e.Location);
                if (idx >= 0 && idx != _selectedIndex)
                {
                    _selectedIndex = idx;
                    Invalidate();
                    SelectionChanged?.Invoke(this, _options[_selectedIndex]);
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(BackColor);

                Color navy = Color.FromArgb(16, 35, 72);
                Color borderColor = Color.FromArgb(212, 206, 195);

                float top = 1F;
                float bottom = Height - 1F;
                float height = bottom - top;
                float radius = height / 2F;
                float diameter = height;

                using var font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                using var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                for (int i = 0; i < _options.Length; i++)
                {
                    bool isFirst = i == 0;
                    bool isLast = i == _options.Length - 1;
                    bool isSelected = i == _selectedIndex;
                    bool isHovered = i == _hoverIndex && !isSelected;

                    float left = 1F + i * _segmentWidth;
                    float right = (i == _options.Length - 1) ? (Width - 1F) : (left + _segmentWidth);
                    var segRect = new RectangleF(left, top, right - left, height);

                    Color fillColor = isSelected
                        ? navy
                        : (isHovered ? Color.FromArgb(248, 246, 242) : Color.White);

                    using GraphicsPath segPath = CreateSegmentPath(segRect, radius, isFirst, isLast);
                    using var fillBrush = new SolidBrush(fillColor);
                    g.FillPath(fillBrush, segPath);

                    using var pen = new Pen(isSelected ? navy : borderColor, 1F);
                    float lineLeft = isFirst ? (left + radius) : left;
                    float lineRight = isLast ? (right - radius) : right;

                    g.DrawLine(pen, lineLeft, top, lineRight, top);
                    g.DrawLine(pen, lineLeft, bottom, lineRight, bottom);

                    if (isFirst)
                    {
                        var leftArc = new RectangleF(left, top, diameter, diameter);
                        g.DrawArc(pen, leftArc, 90F, 180F);
                    }
                    else
                    {
                        g.DrawLine(pen, left, top, left, bottom);
                    }

                    if (isLast)
                    {
                        var rightArc = new RectangleF(right - diameter, top, diameter, diameter);
                        g.DrawArc(pen, rightArc, 270F, 180F);
                    }
                    else
                    {
                        g.DrawLine(pen, right, top, right, bottom);
                    }

                    Color textColor = isSelected ? Color.White : navy;
                    using var textBrush = new SolidBrush(textColor);
                    g.DrawString(_options[i], font, textBrush, segRect, sf);
                }
            }

            private static GraphicsPath CreateSegmentPath(RectangleF rect, float radius, bool roundLeft, bool roundRight)
            {
                float d = Math.Min(radius * 2F, Math.Min(rect.Width, rect.Height));
                float r = d / 2F;
                float leftStart = roundLeft ? rect.X + r : rect.X;
                float rightEnd = roundRight ? rect.Right - r : rect.Right;

                var path = new GraphicsPath();
                if (roundLeft)
                    path.AddArc(rect.X, rect.Y, d, d, 90F, 180F);
                else
                    path.AddLine(leftStart, rect.Bottom, leftStart, rect.Y);

                path.AddLine(leftStart, rect.Y, rightEnd, rect.Y);

                if (roundRight)
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270F, 180F);
                else
                    path.AddLine(rightEnd, rect.Y, rightEnd, rect.Bottom);

                path.AddLine(rightEnd, rect.Bottom, leftStart, rect.Bottom);
                path.CloseFigure();
                return path;
            }
        }
    }
}