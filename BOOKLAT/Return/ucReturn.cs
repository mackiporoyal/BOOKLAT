#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Return
{
    public sealed record ReturnLoanItem(
        string Title,
        string Accession,
        string Section,
        DateTime DueDate,
        string Isbn = "",
        bool ReturnPending = false);

    public enum ReturnRequestState { Pending, Returned, Rejected }

    public sealed record ReturnHistoryItem(
        string Title,
        ReturnRequestState State,
        DateTime Date,
        string? Reason = null);

    public sealed record ReturnRequestSubmission(
        string StudentNo,
        IReadOnlyList<ReturnLoanItem> Loans,
        string Note);

    public partial class ucReturn : UserControl
    {
        private sealed record SampleLookupResult(
            string StudentName,
            IReadOnlyList<ReturnLoanItem> Loans,
            IReadOnlyList<ReturnHistoryItem> History);

        private const string LookupPrompt = "Enter borrower ID (11 digits, e.g., 02000123456), then press Look up.";

        // 11 digits, e.g. 02000123456
        private static readonly Regex StudentNoPattern = new(@"^\d{11}$", RegexOptions.Compiled);

        private readonly List<ReturnLoanItem> _loans = new();
        private readonly List<ReturnHistoryItem> _history = new();
        private readonly HashSet<string> _selected = new(StringComparer.OrdinalIgnoreCase);

        private string _studentName = string.Empty;
        private string _lookedUpNo = string.Empty;
        private bool _rendering;
        private bool _isLoadingLookup;
        private int _lookupVersion;

        /// <summary>Raised on a valid Look up. Handle it to load real data with SetLoans / SetHistory.</summary>
        public event EventHandler<string>? LoansLookupRequested;

        /// <summary>Raised when the borrower submits one or more return requests.</summary>
        public event EventHandler<ReturnRequestSubmission>? ReturnRequestSubmitted;

        public ucReturn()
        {
            InitializeComponent();
            txtStudentNo.KeyPress += txtStudentNo_KeyPress;
            txtStudentNo.TextChanged += txtStudentNo_TextChanged;
            ApplyTheme();
            ResetLookup();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width <= 0 || Height <= 0) return;
            SyncFindCardLayout(!string.IsNullOrEmpty(_lookedUpNo));
        }

        // ───────────────────────── Public API ─────────────────────────

        public void SetLoans(string studentName, IEnumerable<ReturnLoanItem> loans)
        {
            _studentName = studentName ?? string.Empty;
            _loans.Clear();
            _loans.AddRange(loans);
            _selected.Clear();

            bool hasBorrower = !string.IsNullOrEmpty(_lookedUpNo);
            pnlChooseCard.Visible = hasBorrower;
            SyncFindCardLayout(hasBorrower);
            RenderLoans();
        }

        public void SetHistory(IEnumerable<ReturnHistoryItem> history)
        {
            _history.Clear();
            _history.AddRange(history.OrderByDescending(h => h.Date));
            RenderHistory();
            ShowHistory(!string.IsNullOrEmpty(_lookedUpNo));
        }

        // ───────────────────────── Theme ─────────────────────────

        private void ApplyTheme()
        {
            BooklatTheme.ApplyViewCanvas(this);

            BooklatTheme.ApplyCardBorder(pnlFindCard);
            BooklatTheme.ApplyCardBorder(pnlChooseCard);
            BooklatTheme.ApplyCardBorder(pnlHistoryCard);

            lblStudentNoCaption.Text = "BORROWER ID";
            txtStudentNo.PlaceholderText = "e.g., 02000123456";

            lblEyebrow.Font = BooklatTheme.SmallFont;
            lblEyebrow.ForeColor = BooklatTheme.TextSecondary;
            lblPageTitle.Font = BooklatTheme.HeroTitleFont;
            lblPageTitle.ForeColor = BooklatTheme.Primary;

            foreach (Label heading in new[] { lblFindHeading, lblChooseHeading, lblHistoryHeading })
            {
                heading.Font = BooklatTheme.HeadingFont;
                heading.ForeColor = BooklatTheme.Primary;
            }

            foreach (Label cap in new[] { lblStudentNoCaption, lblFilterCaption, lblNoteCaption })
            {
                cap.Font = BooklatTheme.CaptionFont;
                cap.ForeColor = BooklatTheme.TextSecondary;
            }

            foreach (TextBox box in new[] { txtStudentNo, txtFilterQuery, txtLibrarianNote })
            {
                box.Font = BooklatTheme.BodyFont;
                box.ForeColor = BooklatTheme.Primary;
                box.BackColor = BooklatTheme.Surface;
            }

            lblStudentSummary.Font = BooklatTheme.SmallFont;
            lblStudentSummary.ForeColor = BooklatTheme.TextSecondary;
            lblReturnInstruction.Font = BooklatTheme.SmallFont;
            lblReturnInstruction.ForeColor = BooklatTheme.TextSecondary;

            BooklatTheme.ApplyButtonStyle(btnLookup, ButtonRole.Primary);
            btnLookup.Font = BooklatTheme.SmallBoldFont;
            btnSubmitReturn.Font = BooklatTheme.BoldFont;

            StyleGrid(dgvLoans);
            StyleGrid(dgvHistory);
            dgvLoans.RowTemplate.Height = 58;
            AutoScroll = true;
            tlpLeft.AutoScroll = true;
            pnlChooseCard.AutoScroll = true;
            pnlChooseCard.MinimumSize = Size.Empty;
            dgvLoans.MinimumSize = new Size(0, 140);
            dgvHistory.RowTemplate.MinimumHeight = 48;
            colBook.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            hColBook.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            hColStatus.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private static void StyleGrid(DataGridView grid)
        {
            Padding cellPadding = new(6, 4, 6, 4);

            grid.BackgroundColor = BooklatTheme.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BooklatTheme.BorderWarm;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 34;

            // Header text aligns with the cell text below it.
            grid.ColumnHeadersDefaultCellStyle.BackColor = BooklatTheme.SurfaceSubtle;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = BooklatTheme.TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font = BooklatTheme.CaptionFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(cellPadding.Left, 0, cellPadding.Right, 0);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = BooklatTheme.SurfaceSubtle;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = BooklatTheme.TextSecondary;

            // No blue/grey selection bar: it looked like a checked row.
            grid.DefaultCellStyle.BackColor = BooklatTheme.Surface;
            grid.DefaultCellStyle.ForeColor = BooklatTheme.TextPrimary;
            grid.DefaultCellStyle.Font = BooklatTheme.SmallFont;
            grid.DefaultCellStyle.Padding = cellPadding;
            grid.DefaultCellStyle.SelectionBackColor = BooklatTheme.Surface;
            grid.DefaultCellStyle.SelectionForeColor = BooklatTheme.TextPrimary;
        }

        // ───────────────────────── Lookup state ─────────────────────────

        private void ResetLookup()
        {
            _lookupVersion++;
            _lookedUpNo = string.Empty;
            _studentName = string.Empty;
            _loans.Clear();
            _history.Clear();
            _selected.Clear();

            _rendering = true;
            dgvLoans.Rows.Clear();
            dgvHistory.Rows.Clear();
            _rendering = false;

            lblStudentSummary.ForeColor = BooklatTheme.TextSecondary;
            lblStudentSummary.Text = LookupPrompt;

            pnlChooseCard.Visible = false;
            ShowHistory(false);
            SyncFindCardLayout(hasBorrower: false);
            UpdateSubmitState();
        }

        private void SyncFindCardLayout(bool hasBorrower)
        {
            pnlFindCard.AutoSize = false;
            int cardHeight = tlpFind.PreferredSize.Height + pnlFindCard.Padding.Vertical;

            if (!hasBorrower)
            {
                int availableWidth = Math.Max(420, tlpLeft.ClientSize.Width - tlpLeft.Padding.Horizontal);
                int cardWidth = Math.Min(980, availableWidth);
                int sideMargin = Math.Max(0, (availableWidth - cardWidth) / 2);

                pnlFindCard.Dock = DockStyle.None;
                pnlFindCard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                pnlFindCard.Size = new Size(cardWidth, cardHeight);
                pnlFindCard.Margin = new Padding(sideMargin, 0, sideMargin, 14);
            }
            else
            {
                pnlFindCard.Dock = DockStyle.Top;
                pnlFindCard.Height = cardHeight;
                pnlFindCard.Margin = new Padding(0, 0, 0, 14);
            }
        }

        /// <summary>Keeps the history card on the right side (tlpBody col 1) and shows it only after a valid lookup.</summary>
        private void ShowHistory(bool show)
        {
            if (tlpBody.ColumnCount < 2) tlpBody.ColumnCount = 2;
            while (tlpBody.ColumnStyles.Count < 2)
            {
                tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            }

            if (tlpBody.GetControlFromPosition(1, 0) != pnlHistoryCard)
            {
                pnlHistoryCard.Dock = DockStyle.Fill;
                pnlHistoryCard.Margin = new Padding(0);
                tlpBody.Controls.Add(pnlHistoryCard, 1, 0);
            }

            pnlHistoryCard.Visible = show;
            tlpBody.ColumnStyles[0].SizeType = SizeType.Percent;
            tlpBody.ColumnStyles[0].Width = show ? 62F : 100F;
            tlpBody.ColumnStyles[1].SizeType = SizeType.Percent;
            tlpBody.ColumnStyles[1].Width = show ? 38F : 0F;
        }

        private void SetLookupLoading(bool loading, string? borrowerId = null)
        {
            _isLoadingLookup = loading;
            btnLookup.Enabled = !loading;
            txtStudentNo.Enabled = !loading;
            txtFilterQuery.Enabled = !loading;
            btnLookup.Text = loading ? "Looking up..." : "Look up";
            Cursor = loading ? Cursors.WaitCursor : Cursors.Default;

            if (loading && !string.IsNullOrEmpty(borrowerId))
            {
                lblStudentSummary.ForeColor = BooklatTheme.TextSecondary;
                lblStudentSummary.Text = $"Looking up borrower {borrowerId}...";
            }
        }

        // ───────────────────────── Loans grid ─────────────────────────

        private void RenderLoans()
        {
            _rendering = true;
            dgvLoans.SuspendLayout();
            dgvLoans.CurrentCell = null;
            dgvLoans.Rows.Clear();

            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colSelect.FillWeight = 8;
            colBook.FillWeight = 52;
            colDue.FillWeight = 18;
            colState.FillWeight = 22;

            string query = txtFilterQuery.Text.Trim();

            foreach (ReturnLoanItem loan in _loans.Where(l => MatchesFilter(l, query)))
            {
                string state = DescribeState(loan, out Color stateColor);
                int index = dgvLoans.Rows.Add(
                    !loan.ReturnPending && _selected.Contains(loan.Accession),
                    $"{loan.Title}\n{loan.Accession} · {loan.Section}",
                    $"Due {loan.DueDate:MMM d}",
                    state);

                DataGridViewRow row = dgvLoans.Rows[index];
                row.Tag = loan;
                row.Cells[colState.Index].Style.ForeColor = stateColor;

                if (loan.ReturnPending)
                {
                    // Keep the checkbox cell (the column needs a bool) but make it read-only;
                    // CellPainting hides the box itself.
                    row.Cells[colSelect.Index].ReadOnly = true;
                    row.DefaultCellStyle.ForeColor = BooklatTheme.TextSecondary;
                    row.Cells[colState.Index].Style.BackColor = BooklatTheme.AccentGold;
                    row.Cells[colState.Index].Style.ForeColor = BooklatTheme.Primary;
                }
            }

            dgvLoans.ClearSelection();
            dgvLoans.ResumeLayout();
            _rendering = false;

            int total = _loans.Count;
            lblStudentSummary.ForeColor = BooklatTheme.TextSecondary;
            lblStudentSummary.Text = total == 0
                ? "No borrowed books found."
                : $"{(string.IsNullOrWhiteSpace(_studentName) ? "Borrower" : _studentName)} · {total} {(total == 1 ? "book" : "books")} currently borrowed";

            UpdateSubmitState();
        }

        private static bool MatchesFilter(ReturnLoanItem loan, string query) =>
            string.IsNullOrEmpty(query) ||
            loan.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            loan.Accession.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            loan.Isbn.Contains(query, StringComparison.OrdinalIgnoreCase);

        private static string DescribeState(ReturnLoanItem loan, out Color color)
        {
            if (loan.ReturnPending)
            {
                color = BooklatTheme.Primary;
                return "Return pending";
            }

            int daysLate = (DateTime.Today - loan.DueDate.Date).Days;
            if (daysLate > 0)
            {
                color = BooklatTheme.Danger;
                return daysLate == 1 ? "1 day overdue" : $"{daysLate} days overdue";
            }

            color = BooklatTheme.Success;
            return daysLate == 0 ? "Due today" : "On time";
        }

        private void UpdateSubmitState()
        {
            int count = SelectedLoans().Count;

            btnSubmitReturn.Text = count switch
            {
                0 => "Select a book to return",
                1 => "Submit return request (1 book)",
                _ => $"Submit return request ({count} books)"
            };

            bool enabled = count > 0;
            btnSubmitReturn.Enabled = enabled;
            btnSubmitReturn.FlatStyle = FlatStyle.Flat;
            btnSubmitReturn.UseVisualStyleBackColor = false;
            btnSubmitReturn.Cursor = enabled ? Cursors.Hand : Cursors.Default;
            btnSubmitReturn.FlatAppearance.BorderSize = 1;

            if (enabled)
            {
                btnSubmitReturn.BackColor = BooklatTheme.Primary;
                btnSubmitReturn.ForeColor = Color.White;
                btnSubmitReturn.FlatAppearance.BorderColor = BooklatTheme.Primary;
            }
            else
            {
                btnSubmitReturn.BackColor = BooklatTheme.SurfaceSubtle;
                btnSubmitReturn.ForeColor = BooklatTheme.TextSecondary;
                btnSubmitReturn.FlatAppearance.BorderColor = BooklatTheme.BorderWarm;
            }
        }

        private List<ReturnLoanItem> SelectedLoans() =>
            _loans.Where(l => !l.ReturnPending && _selected.Contains(l.Accession)).ToList();

        // ───────────────────────── History grid ─────────────────────────

        private void RenderHistory()
        {
            dgvHistory.SuspendLayout();
            dgvHistory.Rows.Clear();

            foreach (ReturnHistoryItem item in _history)
            {
                string status = item.State switch
                {
                    ReturnRequestState.Pending => "Pending",
                    ReturnRequestState.Returned => "Returned",
                    _ => string.IsNullOrWhiteSpace(item.Reason) ? "Rejected" : $"Rejected\n{item.Reason}"
                };

                int index = dgvHistory.Rows.Add(item.Title, status, item.Date.ToString("MMM d"));
                DataGridViewCell statusCell = dgvHistory.Rows[index].Cells[hColStatus.Index];

                switch (item.State)
                {
                    case ReturnRequestState.Returned:
                        statusCell.Style.ForeColor = BooklatTheme.Success;
                        break;
                    case ReturnRequestState.Rejected:
                        statusCell.Style.ForeColor = BooklatTheme.Danger;
                        break;
                    default:
                        statusCell.Style.ForeColor = BooklatTheme.Primary;
                        statusCell.Style.BackColor = BooklatTheme.AccentGold;
                        break;
                }
            }

            dgvHistory.ClearSelection();
            dgvHistory.ResumeLayout();
        }

        // ───────────────────────── Events (wired in the Designer) ─────────────────────────

        private void txtStudentNo_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // digits only
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtStudentNo_TextChanged(object? sender, EventArgs e)
        {
            // Editing or clearing the ID invalidates the previous lookup and hides loans + history.
            if (!string.Equals(txtStudentNo.Text.Trim(), _lookedUpNo, StringComparison.Ordinal))
            {
                ResetLookup();
            }
        }

        private void txtStudentNo_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLookup.PerformClick();
            }
        }

        private async void btnLookup_Click(object? sender, EventArgs e)
        {
            if (_isLoadingLookup) return;

            string studentNo = txtStudentNo.Text.Trim();

            if (!StudentNoPattern.IsMatch(studentNo))
            {
                ResetLookup();
                lblStudentSummary.ForeColor = BooklatTheme.Danger;
                lblStudentSummary.Text = "Borrower ID must be 11 digits, e.g., 02000123456.";
                txtStudentNo.Focus();
                return;
            }

            int requestId = ++_lookupVersion;
            SetLookupLoading(true, studentNo);

            try
            {
                if (LoansLookupRequested != null)
                {
                    _lookedUpNo = studentNo;
                    await Task.Run(() =>
                    {
                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke(() =>
                            {
                                if (requestId == _lookupVersion && !IsDisposed)
                                {
                                    LoansLookupRequested.Invoke(this, studentNo);
                                }
                            });
                        }
                    });
                }
                else
                {
                    SampleLookupResult sample = await Task.Run(() =>
                    {
                        Thread.Sleep(450);
                        return BuildSampleData();
                    });

                    if (requestId != _lookupVersion || IsDisposed) return;

                    _lookedUpNo = studentNo;
                    SetLoans(sample.StudentName, sample.Loans);
                    SetHistory(sample.History);
                }
            }
            catch (Exception ex)
            {
                if (requestId != _lookupVersion || IsDisposed) return;
                ResetLookup();
                lblStudentSummary.ForeColor = BooklatTheme.Danger;
                lblStudentSummary.Text = $"Could not load borrower records: {ex.Message}";
            }
            finally
            {
                if (!IsDisposed)
                {
                    SetLookupLoading(false);
                }
            }
        }

        private void txtFilterQuery_TextChanged(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_lookedUpNo)) RenderLoans();
        }

        private void dgvLoans_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            // Commit the checkbox immediately so the count updates on click.
            if (dgvLoans.IsCurrentCellDirty)
            {
                dgvLoans.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvLoans_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_rendering || e.RowIndex < 0 || e.ColumnIndex != colSelect.Index) return;
            if (dgvLoans.Rows[e.RowIndex].Tag is not ReturnLoanItem loan || loan.ReturnPending) return;

            bool isChecked = dgvLoans.Rows[e.RowIndex].Cells[colSelect.Index].Value is true;
            if (isChecked) _selected.Add(loan.Accession);
            else _selected.Remove(loan.Accession);

            UpdateSubmitState();
        }

        /// <summary>Clicking anywhere on a row toggles its checkbox.</summary>
        private void dgvLoans_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == colSelect.Index) return;
            if (dgvLoans.Rows[e.RowIndex].Tag is not ReturnLoanItem loan || loan.ReturnPending) return;

            if (dgvLoans.Rows[e.RowIndex].Cells[colSelect.Index] is DataGridViewCheckBoxCell box)
            {
                box.Value = box.Value is not true;
            }
        }

        /// <summary>Rows that already have a request show no checkbox at all.</summary>
        private void dgvLoans_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colSelect.Index) return;
            if (dgvLoans.Rows[e.RowIndex].Tag is not ReturnLoanItem { ReturnPending: true }) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        // Never show the default grid error dialog.
        private void dgvLoans_DataError(object? sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;
        private void dgvHistory_DataError(object? sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;

        private void btnSubmitReturn_Click(object? sender, EventArgs e)
        {
            List<ReturnLoanItem> chosen = SelectedLoans();
            if (chosen.Count == 0 || string.IsNullOrEmpty(_lookedUpNo)) return;

            ReturnRequestSubmitted?.Invoke(this,
                new ReturnRequestSubmission(_lookedUpNo, chosen, txtLibrarianNote.Text.Trim()));

            // Each chosen book now has a request waiting for a librarian.
            for (int i = 0; i < _loans.Count; i++)
            {
                if (chosen.Contains(_loans[i]))
                {
                    _loans[i] = _loans[i] with { ReturnPending = true };
                    _history.Insert(0, new ReturnHistoryItem(_loans[i].Title, ReturnRequestState.Pending, DateTime.Today));
                }
            }

            _selected.Clear();
            txtLibrarianNote.Clear();
            RenderLoans();
            RenderHistory();

            MessageBox.Show(this,
                chosen.Count == 1
                    ? $"Return request sent for \"{chosen[0].Title}\"."
                    : $"Return requests sent for {chosen.Count} books.",
                "Request submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ───────────────────────── Sample data (remove when connected to the database) ─────────────────────────

        private static SampleLookupResult BuildSampleData()
        {
            DateTime today = DateTime.Today;

            return new SampleLookupResult(
                "Juan Dela Cruz",
                new[]
                {
                    new ReturnLoanItem("Physics for Scientists", "ACC-2026-0142", "Circulation", today.AddDays(-2)),
                    new ReturnLoanItem("Database Systems",       "ACC-2026-0088", "Circulation", today.AddDays(2)),
                    new ReturnLoanItem("Python Basics",          "ACC-2026-0201", "Filipiniana", today.AddDays(-1), ReturnPending: true)
                },
                new[]
                {
                    new ReturnHistoryItem("Database Systems", ReturnRequestState.Returned, today.AddDays(-9)),
                    new ReturnHistoryItem("Python Basics",    ReturnRequestState.Returned, today.AddDays(-15)),
                    new ReturnHistoryItem("Astronomy",        ReturnRequestState.Rejected, today.AddDays(-23), "Book not received")
                });
        }
    }
}