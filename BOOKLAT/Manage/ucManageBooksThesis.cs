#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT;
using BOOKLAT.UI.Common;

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
        bool IsActive = true)
    {
        public string CopiesRatioText =>
            Type == CatalogEntryType.Book ? $"{AvailableCopies}/{CopiesCount}" : "—";

        public string EffectiveAvailabilityStatus =>
            Type == CatalogEntryType.Book
                ? (AvailableCopies <= 0 || QueueCount > 0 ? "Unavailable" : Status)
                : Status;
    }

    public partial class ucManageBooksThesis : UserControl
    {
        private readonly List<CatalogItemRecord> _records = new();
        private SegmentedFilterBar _filterBar = null!;
        private string _activeFilter = "All";
        private string _appliedSearchQuery = string.Empty;
        private string? _checkedRecordId;
        private bool _updatingCheckboxes;

        public event EventHandler<string>? ActivityRecorded;

        public ucManageBooksThesis()
        {
            InitializeComponent();
            WireEventsAndFilterBar();
            LoadSampleSeedRecords();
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

        private void LoadSampleSeedRecords()
        {
            _records.Clear();

            int bookIndex = 1;
            foreach (BookDisplayItem book in SampleUiData.GetCatalogBooks())
            {
                int queueCount = SampleUiData.GetQueueCount(book.Isbn);
                string baseStatus = SampleUiData.GetEffectiveAvailability(book);

                _records.Add(new CatalogItemRecord(
                    Id: $"BK-{bookIndex:000}",
                    Type: CatalogEntryType.Book,
                    Title: book.Title,
                    AuthorOrResearchers: book.Author,
                    Identifier: book.Isbn,
                    CategoryCode: book.SectionName.ToUpperInvariant(),
                    SectionOrDept: book.SectionName,
                    AcquisitionSource: "Purchase",
                    AccessionNumber: $"ACC-{bookIndex:0000}",
                    AvailableCopies: book.AvailableCopies,
                    CopiesCount: book.TotalCopies,
                    QueueCount: queueCount,
                    Publisher: "STI Library Catalog",
                    CopiesOrYear: DateTime.Today.Year,
                    Pages: 320,
                    Cost: 0m,
                    Synopsis: SampleUiData.GetSynopsis(book),
                    Remarks: book.ShelfOrRemarks,
                    FileLink: null,
                    Status: baseStatus,
                    IsActive: true));

                bookIndex++;
            }

            foreach (ThesisDisplayItem thesis in SampleUiData.GetCatalogTheses())
            {
                _records.Add(new CatalogItemRecord(
                    Id: thesis.Id,
                    Type: CatalogEntryType.Thesis,
                    Title: thesis.Title,
                    AuthorOrResearchers: thesis.Researchers,
                    Identifier: thesis.ArchiveCode,
                    CategoryCode: "THESIS",
                    SectionOrDept: thesis.SectionName,
                    AcquisitionSource: "Donation",
                    AccessionNumber: thesis.ArchiveCode,
                    AvailableCopies: 1,
                    CopiesCount: 1,
                    QueueCount: 0,
                    Publisher: "Institutional Repository",
                    CopiesOrYear: thesis.Year,
                    Pages: 0,
                    Cost: 0m,
                    Synopsis: thesis.AbstractText,
                    Remarks: "Archived thesis copy",
                    FileLink: thesis.FileLink,
                    Status: thesis.Status,
                    IsActive: thesis.IsActive));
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
            btnEditBook.Visible = string.Equals(_activeFilter, "Book", StringComparison.OrdinalIgnoreCase);
            btnEditThesis.Visible = string.Equals(_activeFilter, "Thesis", StringComparison.OrdinalIgnoreCase);
        }

        private void BtnAddBook_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmAddBookDialog();
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.ResultData != null)
            {
                BookFormData d = dlg.ResultData;
                var item = new CatalogItemRecord(
                    Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                    CatalogEntryType.Book,
                    d.Title,
                    d.Author,
                    d.Isbn,
                    d.CategoryCode,
                    d.SectionName,
                    d.AcquisitionSource,
                    d.AccessionNumber,
                    d.AvailableCopies,
                    d.CopiesCount,
                    d.QueueCount,
                    d.Publisher,
                    d.YearPublished,
                    d.Pages,
                    d.Cost,
                    d.Synopsis,
                    d.Remarks,
                    null,
                    d.Status,
                    !string.Equals(d.Status, "Archived", StringComparison.OrdinalIgnoreCase));

                _records.Insert(0, item);
                _checkedRecordId = item.Id;
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Added book: \"{item.Title}\" ({item.CopiesRatioText} copies)");
            }
        }

        private void BtnEditBook_Click(object? sender, EventArgs e)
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
                int idx = _records.FindIndex(r => r.Id == target.Id);
                if (idx >= 0)
                {
                    _records[idx] = target with
                    {
                        Title = d.Title,
                        AuthorOrResearchers = d.Author,
                        Identifier = d.Isbn,
                        CategoryCode = d.CategoryCode,
                        SectionOrDept = d.SectionName,
                        AcquisitionSource = d.AcquisitionSource,
                        AccessionNumber = d.AccessionNumber,
                        AvailableCopies = d.AvailableCopies,
                        CopiesCount = d.CopiesCount,
                        QueueCount = d.QueueCount,
                        Publisher = d.Publisher,
                        CopiesOrYear = d.YearPublished,
                        Pages = d.Pages,
                        Cost = d.Cost,
                        Synopsis = d.Synopsis,
                        Remarks = d.Remarks,
                        Status = d.Status,
                        IsActive = !string.Equals(d.Status, "Archived", StringComparison.OrdinalIgnoreCase)
                    };
                }
                _checkedRecordId = target.Id;
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Edited book: \"{d.Title}\" ({d.AvailableCopies}/{d.CopiesCount} copies)");
            }
        }

        private void BtnDeleteBook_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? selected = GetCheckedOrSelectedRecord(CatalogEntryType.Book);
            using var dlg = new frmDeleteBookDialog(selected?.Title, selected?.Identifier);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.ResultData != null)
            {
                DeleteLookupData q = dlg.ResultData;
                CatalogItemRecord? match = _records.FirstOrDefault(r =>
                    r.Type == CatalogEntryType.Book &&
                    ((!string.IsNullOrWhiteSpace(q.CodeOrIsbn) && r.Identifier.Equals(q.CodeOrIsbn, StringComparison.OrdinalIgnoreCase)) ||
                     (!string.IsNullOrWhiteSpace(q.Title) && r.Title.Contains(q.Title, StringComparison.OrdinalIgnoreCase))));

                if (match == null)
                {
                    MessageBox.Show(this, "Book not found.", "Not found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_checkedRecordId == match.Id) _checkedRecordId = null;
                _records.RemoveAll(r => r.Id == match.Id);
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Deleted book: \"{match.Title}\"");
            }
        }

        private void BtnAddThesis_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmAddThesisDialog();
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.ResultData != null)
            {
                ThesisFormData d = dlg.ResultData;
                var item = new CatalogItemRecord(
                    Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                    CatalogEntryType.Thesis,
                    d.Title,
                    "Student Researchers",
                    d.ArchiveCode,
                    "THESIS",
                    "Filipiniana",
                    "Donation",
                    d.ArchiveCode,
                    1,
                    1,
                    0,
                    "Institutional Repository",
                    d.Year,
                    0,
                    0m,
                    d.AbstractText,
                    string.Empty,
                    d.FileLink,
                    d.Status,
                    !string.Equals(d.Status, "Archived", StringComparison.OrdinalIgnoreCase));

                _records.Insert(0, item);
                _checkedRecordId = item.Id;
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Added thesis: \"{item.Title}\"");
            }
        }

        private void BtnEditThesis_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? target = GetCheckedOrSelectedRecord(CatalogEntryType.Thesis);
            if (target == null)
            {
                MessageBox.Show(this, "No thesis record available to edit.", "Edit thesis",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new frmAddThesisDialog(target, isEdit: true);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.ResultData != null)
            {
                ThesisFormData d = dlg.ResultData;
                int idx = _records.FindIndex(r => r.Id == target.Id);
                if (idx >= 0)
                {
                    _records[idx] = target with
                    {
                        Title = d.Title,
                        Identifier = d.ArchiveCode,
                        CopiesOrYear = d.Year,
                        Synopsis = d.AbstractText,
                        FileLink = d.FileLink,
                        Status = d.Status,
                        IsActive = !string.Equals(d.Status, "Archived", StringComparison.OrdinalIgnoreCase)
                    };
                }
                _checkedRecordId = target.Id;
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Edited thesis: \"{d.Title}\"");
            }
        }

        private void BtnDeleteThesis_Click(object? sender, EventArgs e)
        {
            CatalogItemRecord? selected = GetCheckedOrSelectedRecord(CatalogEntryType.Thesis);
            using var dlg = new frmDeleteThesisDialog(selected?.Title, selected?.Identifier);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.ResultData != null)
            {
                DeleteLookupData q = dlg.ResultData;
                CatalogItemRecord? match = _records.FirstOrDefault(r =>
                    r.Type == CatalogEntryType.Thesis &&
                    ((!string.IsNullOrWhiteSpace(q.CodeOrIsbn) && r.Identifier.Equals(q.CodeOrIsbn, StringComparison.OrdinalIgnoreCase)) ||
                     (!string.IsNullOrWhiteSpace(q.Title) && r.Title.Contains(q.Title, StringComparison.OrdinalIgnoreCase))));

                if (match == null)
                {
                    MessageBox.Show(this, "Thesis record not found.", "Not found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_checkedRecordId == match.Id) _checkedRecordId = null;
                _records.RemoveAll(r => r.Id == match.Id);
                RefreshGrid();
                ActivityRecorded?.Invoke(this, $"Deleted thesis: \"{match.Title}\"");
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

                return r.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.AuthorOrResearchers.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || r.Identifier.Contains(q, StringComparison.OrdinalIgnoreCase)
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
                    item.Identifier,
                    item.SectionOrDept,
                    item.CopiesRatioText,
                    item.CopiesOrYear,
                    statusText);

                gridCatalog.Rows[rowIndex].Tag = item;
                if (statusText == "Available")
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(22, 128, 61);
                else if (statusText == "Unavailable")
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                else if (statusText == "Borrowed" || statusText == "Checked Out")
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(180, 110, 0);
                else if (statusText == "Damaged" || statusText == "Lost")
                    gridCatalog.Rows[rowIndex].Cells["colStatus"].Style.ForeColor = Color.FromArgb(182, 54, 42);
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