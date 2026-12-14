#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;
using BOOKLAT.Core.Return;
using BOOKLAT.Models;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Manage
{
    public sealed record SampleRequestItem(
        string RequestId,
        string RequestType,
        string BorrowerIdNo,
        string BorrowerName,
        string ItemOrDetail,
        string SubmittedDate,
        string Status,
        string Notes,
        int? QueueId = null,
        int? TransactionId = null,
        int? BorrowRequestId = null,
        DateTime? DueDate = null,
        decimal AmountDue = 0m,
        DateTime? BorrowedAt = null);

    public sealed partial class ucManageRequests : UserControl
    {
        private sealed record ReturnReviewInput(
            string Condition,
            decimal FineAmount,
            decimal PaymentAmount,
            string? PaymentMethod,
            string? PaymentReference);

        private readonly List<SampleRequestItem> _requests = new();
        private readonly Dictionary<string, Button> _filterSwitchButtons = new();
        private readonly ManageRequestsService _requestService = new();
        private readonly IReturnService _returnService;
        private readonly ManageUsersService _usersService = new();
        private string _activeFilter = "Borrow Request";
        private int _currentStaffId;
        private bool _isPopulatingGrid;

        public event EventHandler<string>? ActivityRecorded;
        public event EventHandler<int>? PendingCountChanged;

        public ucManageRequests()
            : this(new ReturnService())
        {
        }

        public ucManageRequests(IReturnService returnService)
        {
            _returnService = returnService ?? throw new ArgumentNullException(nameof(returnService));
            InitializeComponent();
            BooklatTheme.ApplySearchField(txtSearchReq, height: 38);
            BooklatTheme.ApplyButtonStyle(btnSearchReq, ButtonRole.Primary);
            BuildFilterSegmentedSwitch();
            ConfigureRequestsGrid(_activeFilter);
            WireEvents();
            ApplyFilter(_activeFilter);
            LayoutTopBarControls();
        }

        private void BuildFilterSegmentedSwitch()
        {
            pnlFilterSwitchHost.Controls.Clear();
            _filterSwitchButtons.Clear();

            string[] labels = { "Borrow req.", "Book queue", "New accounts", "Returns", "Fines" };
            string[] filterKeys = { "Borrow Request", "Book Queue", "New Account", "Returns", "Fine Payment" };

            int width = pnlFilterSwitchHost.Width > 0 ? pnlFilterSwitchHost.Width : 368;
            int height = pnlFilterSwitchHost.Height > 0 ? pnlFilterSwitchHost.Height : 34;
            int segWidth = width / labels.Length;

            Color navy = Color.FromArgb(16, 35, 72);
            Color cream = Color.FromArgb(250, 246, 238);
            Color border = Color.FromArgb(205, 199, 187);

            for (int i = 0; i < labels.Length; i++)
            {
                int x = i * segWidth;
                int w = (i == labels.Length - 1) ? (width - x) : segWidth;
                bool isFirst = i == 0;
                bool isLast = i == labels.Length - 1;
                string key = filterKeys[i];

                var btn = new Button
                {
                    Text = labels[i],
                    Tag = key,
                    Location = new Point(x, 0),
                    Size = new Size(w, height),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    UseVisualStyleBackColor = false
                };
                btn.FlatAppearance.BorderSize = 0;

                btn.Paint += (_, e) =>
                {
                    bool active = string.Equals(_activeFilter, key, StringComparison.OrdinalIgnoreCase);
                    Color fill = active ? navy : Color.White;
                    Color text = active ? Color.White : navy;

                    var rect = new RectangleF(0.5F, 0.5F, btn.Width - 1F, btn.Height - 1F);
                    using GraphicsPath path = CreateSegmentPath(rect, 15F, isFirst, isLast);

                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.Clear(cream);

                    using var fillBrush = new SolidBrush(fill);
                    e.Graphics.FillPath(fillBrush, path);

                    using var borderPen = new Pen(active ? navy : border, 1F);
                    e.Graphics.DrawPath(borderPen, path);

                    using var textBrush = new SolidBrush(text);
                    using var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString(btn.Text, btn.Font, textBrush, rect, sf);
                };

                btn.Click += (_, _) => ApplyFilter(key);
                pnlFilterSwitchHost.Controls.Add(btn);
                _filterSwitchButtons[key] = btn;
            }
        }

        private static GraphicsPath CreateSegmentPath(RectangleF rect, float radius, bool roundLeft, bool roundRight)
        {
            float d = Math.Min(radius * 2F, Math.Min(rect.Width, rect.Height));
            var path = new GraphicsPath();

            if (roundLeft)
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            else
                path.AddLine(rect.X, rect.Y, rect.X, rect.Y);

            if (roundRight)
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            else
                path.AddLine(rect.Right, rect.Y, rect.Right, rect.Y);

            if (roundRight)
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            else
                path.AddLine(rect.Right, rect.Bottom, rect.Right, rect.Bottom);

            if (roundLeft)
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            else
                path.AddLine(rect.X, rect.Bottom, rect.X, rect.Bottom);

            path.CloseFigure();
            return path;
        }

        private void ConfigureRequestsGrid(string filter)
        {
            dgvRequests.Columns.Clear();
            AddRequestColumn(new DataGridViewCheckBoxColumn { Name = "Select", HeaderText = "", FillWeight = 6, MinimumWidth = 26 });
            AddRequestColumn(new DataGridViewTextBoxColumn { Name = "ReqId", HeaderText = "REQ ID", FillWeight = 12, MinimumWidth = 58 });
            AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Borrower", HeaderText = "BORROWER", FillWeight = 22, MinimumWidth = 92 });

            switch (filter)
            {
                case "Borrow Request":
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Detail", HeaderText = "ITEM", FillWeight = 28, MinimumWidth = 92 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Submitted", HeaderText = "REQUESTED", FillWeight = 14, MinimumWidth = 72 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "STATUS", FillWeight = 12, MinimumWidth = 58 });
                    break;
                case "Book Queue":
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Detail", HeaderText = "ITEM", FillWeight = 30, MinimumWidth = 92 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Submitted", HeaderText = "QUEUED", FillWeight = 14, MinimumWidth = 72 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "STATUS", FillWeight = 12, MinimumWidth = 58 });
                    break;
                case "New Account":
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Submitted", HeaderText = "SUBMITTED", FillWeight = 16, MinimumWidth = 72 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Detail", HeaderText = "DETAILS", FillWeight = 30, MinimumWidth = 92 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "STATUS", FillWeight = 12, MinimumWidth = 58 });
                    break;
                case "Returns":
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Detail", HeaderText = "ITEM", FillWeight = 20, MinimumWidth = 92 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "DateBorrowed", HeaderText = "DATE BORROWED", FillWeight = 13, MinimumWidth = 76 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "DueDate", HeaderText = "DUE DATE", FillWeight = 13, MinimumWidth = 70 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "DaysOverdue", HeaderText = "DAYS OVERDUE", FillWeight = 12, MinimumWidth = 76 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Submitted", HeaderText = "RETURN DATE", FillWeight = 13, MinimumWidth = 72 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "STATUS", FillWeight = 10, MinimumWidth = 58 });
                    break;
                case "Fine Payment":
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Detail", HeaderText = "ITEM", FillWeight = 26, MinimumWidth = 92 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Submitted", HeaderText = "ASSESSED", FillWeight = 14, MinimumWidth = 72 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "AmountDue", HeaderText = "BALANCE (PHP)", FillWeight = 16, MinimumWidth = 78 });
                    AddRequestColumn(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "STATUS", FillWeight = 12, MinimumWidth = 58 });
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(filter), filter, "Unknown request category.");
            }
        }

        private void AddRequestColumn(DataGridViewColumn column) => dgvRequests.Columns.Add(column);

        public void SetCurrentStaffId(int staffId)
        {
            _currentStaffId = staffId;
            RefreshActionButtonsState();
        }

        public async Task LoadRequestsAsync()
        {
            try
            {
                IReadOnlyList<ManageRequestItem> requests = await _requestService.GetRequestsAsync();
                _requests.Clear();
                _requests.AddRange(requests.Select((request, index) => new SampleRequestItem(
                    FormatRequestId(request, index + 1),
                    request.RequestType,
                    request.BorrowerId,
                    request.BorrowerName,
                    request.ItemOrDetail,
                    request.SubmittedAt?.ToString("MMM d, yyyy") ?? "-",
                    request.Status,
                    request.Notes,
                    request.QueueId,
                    request.TransactionId,
                    request.BorrowRequestId,
                    request.DueDate,
                    request.AmountDue,
                    request.BorrowedAt)));
                ApplyFilter(_activeFilter);
            }
            catch (Exception ex)
            {
                _requests.Clear();
                ApplyFilter(_activeFilter);
                MessageBox.Show(this, $"Unable to load requests from the database.\r\n{ex.Message}",
                    "Requests unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatRequestDate(DateTime? date) => date?.ToString("MMM d, yyyy") ?? "—";

        private static string FormatDaysOverdue(DateTime? dueDate, DateTime? asOfDate = null)
        {
            DateTime today = (asOfDate ?? DateTime.Today).Date;
            if (!dueDate.HasValue || today <= dueDate.Value.Date) return "—";

            int daysOverdue = (today - dueDate.Value.Date).Days;
            return $"{daysOverdue} day{(daysOverdue == 1 ? string.Empty : "s")}";
        }

        private static string FormatRequestId(ManageRequestItem request, int fallbackId)
        {
            return request.RequestType switch
            {
                "Book Queue" when request.QueueId.HasValue => $"QUEUE-{request.QueueId.Value:D4}",
                "Borrow Request" when request.BorrowRequestId.HasValue => $"BORROW-{request.BorrowRequestId.Value:D4}",
                "Return Request" when request.TransactionId.HasValue => $"RETURN-{request.TransactionId.Value:D4}",
                "New Account" when !string.IsNullOrWhiteSpace(request.BorrowerId) => $"ACCOUNT-{request.BorrowerId}",
                _ when !string.IsNullOrWhiteSpace(request.RequestId) => request.RequestId,
                _ => $"REQUEST-{fallbackId:D4}"
            };
        }

        private void WireEvents()
        {
            btnSearchReq.Click += (_, _) => ApplyFilter(_activeFilter);
            txtSearchReq.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ApplyFilter(_activeFilter);
                }
            };

            dgvRequests.CurrentCellDirtyStateChanged += (_, _) =>
            {
                if (dgvRequests.IsCurrentCellDirty && dgvRequests.CurrentCell is DataGridViewCheckBoxCell)
                {
                    dgvRequests.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };

            dgvRequests.CellValueChanged += (_, e) =>
            {
                if (_isPopulatingGrid || e.RowIndex < 0) return;
                if (dgvRequests.Columns[e.ColumnIndex].Name == "Select")
                {
                    RenderCheckedRequestsList();
                    RefreshActionButtonsState();
                }
            };

            pnlTopBar.Resize += (_, _) => LayoutTopBarControls();
            pnlDetailBox.Resize += (_, _) => ResizeCheckedItemCards();
            pnlDetailCard.Resize += (_, _) => LayoutDetailCardButtons();

            btnApproveReq.Click += async (_, _) => await ProcessSelectedRequestsAsync(approve: true);
            btnRejectReq.Click += async (_, _) => await ProcessSelectedRequestsAsync(approve: false);
        }

        private void LayoutDetailCardButtons()
        {
            int pad = 14;
            int gap = 10;
            int availableWidth = Math.Max(160, pnlDetailCard.ClientSize.Width - (pad * 2));
            int btnWidth = Math.Max(70, (availableWidth - gap) / 2);
            int btnHeight = 36;
            int btnY = Math.Max(120, pnlDetailCard.ClientSize.Height - pad - btnHeight);

            btnApproveReq.SetBounds(pad, btnY, btnWidth, btnHeight);
            btnRejectReq.SetBounds(pad + btnWidth + gap, btnY, availableWidth - btnWidth - gap, btnHeight);

            bool showReturnCondition = lblReturnCondition.Visible;
            int conditionY = btnY - 42;
            lblReturnCondition.SetBounds(pad, conditionY + 6, 105, 22);
            cmbReturnCondition.SetBounds(pad + 108, conditionY, Math.Max(90, availableWidth - 108), 28);

            int boxTop = lblCheckedSummary.Bottom + 8;
            int boxBottom = showReturnCondition ? conditionY - 8 : btnY - 12;
            int boxHeight = Math.Max(90, boxBottom - boxTop);
            pnlDetailBox.SetBounds(pad, boxTop, availableWidth, boxHeight);

            ResizeCheckedItemCards();
        }

        private void ApplyFilter(string filter)
        {
            _activeFilter = filter;
            UpdateFilterButtonStyles();
            ConfigureRequestsGrid(filter);

            string query = txtSearchReq.Text.Trim();
            IEnumerable<SampleRequestItem> filtered = string.Equals(filter, "Returns", StringComparison.OrdinalIgnoreCase)
                ? _requests.Where(request => request.RequestType is "Return Request" or "Return History")
                : _requests.Where(request => request.RequestType.Equals(filter, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = filtered.Where(r =>
                    r.RequestId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.RequestType.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.BorrowerIdNo.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.BorrowerName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.ItemOrDetail.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.Notes.Contains(query, StringComparison.OrdinalIgnoreCase));
            }

            List<SampleRequestItem> rows = filtered.ToList();

            _isPopulatingGrid = true;
            dgvRequests.Rows.Clear();

            foreach (SampleRequestItem req in rows)
            {
                bool isReturnRequest = req.RequestType == "Return Request";
                DateTime? overdueAsOf = isReturnRequest ? DateTime.Today : req.SubmittedDate == "-" ? null : DateTime.TryParse(req.SubmittedDate, out DateTime submittedDate) ? submittedDate : null;
                object[] rowValues = filter switch
                {
                    "Borrow Request" or "Book Queue" => new object[]
                    {
                        false, req.RequestId, $"{req.BorrowerName} ({req.BorrowerIdNo})", req.ItemOrDetail, req.SubmittedDate, req.Status
                    },
                    "New Account" => new object[]
                    {
                        false, req.RequestId, $"{req.BorrowerName} ({req.BorrowerIdNo})", req.SubmittedDate, req.Notes, req.Status
                    },
                    "Returns" => new object[]
                    {
                        false, req.RequestId, $"{req.BorrowerName} ({req.BorrowerIdNo})", req.ItemOrDetail,
                        FormatRequestDate(req.BorrowedAt), FormatRequestDate(req.DueDate),
                        FormatDaysOverdue(req.DueDate, overdueAsOf), req.SubmittedDate, req.Status
                    },
                    "Fine Payment" => new object[]
                    {
                        false, req.RequestId, $"{req.BorrowerName} ({req.BorrowerIdNo})", req.ItemOrDetail,
                        req.SubmittedDate, PesoFormatter.Format(req.AmountDue), req.Status
                    },
                    _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Unknown request category.")
                };
                int idx = dgvRequests.Rows.Add(rowValues);

                if (filter == "Returns")
                    dgvRequests.Rows[idx].Cells["Submitted"].ToolTipText = req.RequestType == "Return Request"
                        ? "Date the borrower requested to return the book."
                        : "Date this return request was resolved.";

                if (isReturnRequest && req.DueDate.HasValue && DateTime.Today > req.DueDate.Value.Date)
                    dgvRequests.Rows[idx].Cells["DaysOverdue"].Style.ForeColor = Color.FromArgb(182, 54, 42);

                DataGridViewCell statusCell = dgvRequests.Rows[idx].Cells["Status"];
                statusCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                statusCell.Style.ForeColor = req.Status switch
                {
                    "Ready for pickup" or "Approved" or "Returned" => Color.FromArgb(24, 128, 68),
                    "Rejected" or "Cancelled" => Color.FromArgb(182, 54, 42),
                    _ => Color.FromArgb(180, 110, 0)
                };
            }
            _isPopulatingGrid = false;

            int pendingCount = _requests.Count(r => string.Equals(r.Status, "Pending", StringComparison.OrdinalIgnoreCase));
            int unpaidFineCount = _requests.Count(r => r.RequestType == "Fine Payment" &&
                !string.Equals(r.Status, "Paid", StringComparison.OrdinalIgnoreCase));
            lblPendingBadge.Text = unpaidFineCount == 0
                ? $"{pendingCount} Pending"
                : $"{pendingCount} Pending · {unpaidFineCount} Unpaid";
            PendingCountChanged?.Invoke(this, pendingCount);

            RenderCheckedRequestsList();
            RefreshActionButtonsState();
            LayoutDetailCardButtons();
        }

        private void UpdateFilterButtonStyles()
        {
            foreach (var kvp in _filterSwitchButtons)
            {
                kvp.Value.Invalidate();
            }
        }

        private List<string> GetCheckedRequestIds()
        {
            var ids = new List<string>();
            foreach (DataGridViewRow row in dgvRequests.Rows)
            {
                if (row.Cells["Select"]?.Value is bool isChecked && isChecked &&
                    row.Cells["ReqId"]?.Value is string reqId)
                {
                    ids.Add(reqId);
                }
            }
            return ids;
        }

        private void RenderCheckedRequestsList()
        {
            flpCheckedRequests.SuspendLayout();
            flpCheckedRequests.Controls.Clear();

            List<string> checkedIds = GetCheckedRequestIds();
            if (checkedIds.Count == 0)
            {
                lblCheckedSummary.Text = "No requests checked";
                flpCheckedRequests.ResumeLayout(true);
                return;
            }

            List<SampleRequestItem> checkedItems = checkedIds
                .Select(id => _requests.FirstOrDefault(r => r.RequestId == id))
                .Where(r => r != null)
                .Cast<SampleRequestItem>()
                .ToList();
            bool mixedTypes = checkedItems.Select(request => request.RequestType)
                .Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1;
            lblCheckedSummary.Text = mixedTypes
                ? "Select checked requests from one category at a time"
                : $"{checkedItems.Count} checked request(s) listed top to bottom";

            Color navy = Color.FromArgb(16, 35, 72);
            Color muted = Color.FromArgb(95, 108, 128);

            foreach (SampleRequestItem req in checkedItems)
            {
                var card = new Panel
                {
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 0, 8),
                    AutoSize = false
                };

                var lblTop = new Label
                {
                    Text = $"{req.RequestId} · {req.RequestType} [{req.Status}]",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = navy,
                    Location = new Point(8, 8),
                    AutoSize = true
                };

                var lblBorrower = new Label
                {
                    Text = $"Borrower: {req.BorrowerName} ({req.BorrowerIdNo})",
                    Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                    ForeColor = navy,
                    Location = new Point(8, 26),
                    AutoSize = true
                };

                var lblItem = new Label
                {
                    Text = $"Item / Detail: {req.ItemOrDetail}",
                    Font = new Font("Segoe UI", 8.25F),
                    ForeColor = navy,
                    Location = new Point(8, 44),
                    AutoSize = true
                };

                string returnDates = req.RequestType is "Return Request" or "Return History"
                    ? $"Date borrowed: {FormatRequestDate(req.BorrowedAt)} · Due date: {FormatRequestDate(req.DueDate)} · Days overdue: {FormatDaysOverdue(req.DueDate, req.RequestType == "Return Request" ? DateTime.Today : DateTime.TryParse(req.SubmittedDate, out DateTime completedDate) ? completedDate : DateTime.Today)} · "
                    : string.Empty;
                var lblMeta = new Label
                {
                    Text = $"{returnDates}Requested: {req.SubmittedDate} · {req.Notes}",
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = muted,
                    Location = new Point(8, 62),
                    AutoSize = true
                };

                card.Controls.AddRange(new Control[] { lblTop, lblBorrower, lblItem, lblMeta });
                flpCheckedRequests.Controls.Add(card);
            }

            flpCheckedRequests.ResumeLayout(true);
            ResizeCheckedItemCards();
        }

        private void ResizeCheckedItemCards()
        {
            if (flpCheckedRequests.Controls.Count == 0) return;

            int usableBoxWidth = Math.Max(150, pnlDetailBox.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 16);
            flpCheckedRequests.MaximumSize = new Size(usableBoxWidth, 0);
            flpCheckedRequests.Width = usableBoxWidth;

            int cardWidth = Math.Max(140, usableBoxWidth - 4);
            int textMaxWidth = Math.Max(110, cardWidth - 20);

            foreach (Control ctrl in flpCheckedRequests.Controls)
            {
                if (ctrl is not Panel card) continue;

                Label? lblTop = card.Controls.Count > 0 ? card.Controls[0] as Label : null;
                Label? lblBorrower = card.Controls.Count > 1 ? card.Controls[1] as Label : null;
                Label? lblItem = card.Controls.Count > 2 ? card.Controls[2] as Label : null;
                Label? lblMeta = card.Controls.Count > 3 ? card.Controls[3] as Label : null;

                if (lblTop != null)
                {
                    lblTop.MaximumSize = new Size(textMaxWidth, 0);
                }
                if (lblBorrower != null)
                {
                    lblBorrower.MaximumSize = new Size(textMaxWidth, 0);
                    if (lblTop != null) lblBorrower.Top = lblTop.Bottom + 2;
                }
                if (lblItem != null)
                {
                    lblItem.MaximumSize = new Size(textMaxWidth, 0);
                    if (lblBorrower != null) lblItem.Top = lblBorrower.Bottom + 2;
                }
                if (lblMeta != null)
                {
                    lblMeta.MaximumSize = new Size(textMaxWidth, 0);
                    if (lblItem != null) lblMeta.Top = lblItem.Bottom + 3;
                    card.Size = new Size(cardWidth, lblMeta.Bottom + 10);
                }
            }
        }

        private void RefreshActionButtonsState()
        {
            List<string> checkedIds = GetCheckedRequestIds();
            List<SampleRequestItem> selected = _requests
                .Where(request => checkedIds.Contains(request.RequestId))
                .ToList();
            bool oneCategory = selected.Count > 0 && selected.Select(request => request.RequestType).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1;
            bool isPending = selected.Count > 0 && selected.All(request => string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase));
            string? type = oneCategory ? selected[0].RequestType : null;
            bool isReadyQueue = type == "Book Queue" && selected.All(request => string.Equals(request.Status, "Ready for pickup", StringComparison.OrdinalIgnoreCase));
            bool isUnpaidFine = type == "Fine Payment" && selected.All(request =>
                !string.Equals(request.Status, "Paid", StringComparison.OrdinalIgnoreCase));
            bool hasStaffSession = _currentStaffId > 0;
            bool canApprove = oneCategory && (isPending || isReadyQueue || isUnpaidFine) && hasStaffSession;
            bool canReject = oneCategory && isPending && type != "Fine Payment" && hasStaffSession;
            btnApproveReq.Text = type switch
            {
                "Book Queue" when isReadyQueue => "Check out copy",
                "Book Queue" => "Mark ready",
                "Borrow Request" => "Approve borrow",
                "New Account" => "Verify account",
                "Return Request" => "Accept return",
                "Fine Payment" => "Record payment",
                _ => "Approve"
            };
            btnRejectReq.Text = type switch
            {
                "Book Queue" => "Remove queue",
                "Borrow Request" => "Reject borrow",
                "New Account" => "Reject account",
                "Return Request" => "Reject return",
                "Fine Payment" => "Not available",
                _ => "Reject"
            };
            bool isReturn = type == "Return Request";
            lblReturnCondition.Visible = isReturn;
            cmbReturnCondition.Visible = isReturn;
            btnApproveReq.Enabled = canApprove;
            btnRejectReq.Enabled = canReject;

            btnApproveReq.BackColor = canApprove
                ? Color.FromArgb(24, 128, 68)
                : Color.FromArgb(168, 204, 182);

            btnRejectReq.BackColor = canReject
                ? Color.FromArgb(182, 54, 42)
                : Color.FromArgb(228, 168, 162);
            LayoutDetailCardButtons();
        }
        private void LayoutTopBarControls()
        {
            int rightPad = 12;
            int gap = 10;
            int panelWidth = pnlTopBar.ClientSize.Width;
            int switchWidth = Math.Min(450, Math.Max(200, panelWidth / 3));
            int switchHeight = pnlFilterSwitchHost.Height;
            int targetX = panelWidth - rightPad - switchWidth;
            int centeredY = Math.Max(0, (pnlTopBar.ClientSize.Height - switchHeight) / 2);
            int searchWidth = Math.Max(120, Math.Min(260, targetX - 190));

            txtSearchReq.SetBounds(12, centeredY, searchWidth, txtSearchReq.Height);
            btnSearchReq.SetBounds(txtSearchReq.Right + 8, centeredY - 2, 78, 38);
            lblPendingBadge.Location = new Point(btnSearchReq.Right + 10, centeredY + 4);
            pnlFilterSwitchHost.SetBounds(Math.Max(lblPendingBadge.Right + gap, targetX), centeredY, switchWidth, switchHeight);
            int segmentWidth = pnlFilterSwitchHost.Width / _filterSwitchButtons.Count;
            int index = 0;
            foreach (Button button in _filterSwitchButtons.Values)
            {
                int x = index * segmentWidth;
                int width = index == _filterSwitchButtons.Count - 1
                    ? pnlFilterSwitchHost.Width - x
                    : segmentWidth;
                button.SetBounds(x, 0, width, switchHeight);
                index++;
            }
        }

        private async Task ProcessSelectedRequestsAsync(bool approve)
        {
            List<string> selectedIds = GetCheckedRequestIds();
            List<SampleRequestItem> selected = _requests
                .Where(request => selectedIds.Contains(request.RequestId))
                .ToList();
            if (selected.Count == 0 || _currentStaffId <= 0) return;
            if (selected.Select(request => request.RequestType).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 1)
            {
                MessageBox.Show(this, "Select requests from one category at a time.", "Mixed request types",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bool isReadyQueue = selected[0].RequestType == "Book Queue" &&
                selected.All(request => string.Equals(request.Status, "Ready for pickup", StringComparison.OrdinalIgnoreCase));
            bool isFinePayment = selected[0].RequestType == "Fine Payment";
            bool isUnpaidFine = isFinePayment && selected.All(request =>
                !string.Equals(request.Status, "Paid", StringComparison.OrdinalIgnoreCase));
            bool canProcess = selected.All(request => string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase)) ||
                (approve && (isReadyQueue || isUnpaidFine));
            if (!canProcess) return;
            if (isFinePayment && (!approve || selected.Count != 1))
            {
                MessageBox.Show(this, "Record one fine payment at a time.", "Fine payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!approve && selected[0].RequestType == "New Account" &&
                MessageBox.Show(this,
                    "Rejecting a new account will deactivate the borrower account. Continue?",
                    "Deactivate new account", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            if (!approve && selected[0].RequestType == "Book Queue" &&
                MessageBox.Show(this,
                    "Remove the selected borrower(s) from this book's queue?",
                    "Remove queue entries", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            if (!approve && selected[0].RequestType == "Borrow Request" &&
                MessageBox.Show(this,
                    "Reject the selected borrow request(s) and release their reserved copies?",
                    "Reject borrow requests", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int processedCount = 0;
            try
            {
                foreach (SampleRequestItem request in selected)
                {
                    bool readyQueue = request.RequestType == "Book Queue" &&
                        string.Equals(request.Status, "Ready for pickup", StringComparison.OrdinalIgnoreCase);
                    bool unpaidFine = request.RequestType == "Fine Payment" &&
                        !string.Equals(request.Status, "Paid", StringComparison.OrdinalIgnoreCase);
                    if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase) && !readyQueue && !unpaidFine) continue;
                    switch (request.RequestType)
                    {
                        case "Book Queue" when request.QueueId.HasValue:
                            if (approve && readyQueue)
                                await _requestService.CheckoutQueueEntryAsync(request.QueueId.Value, _currentStaffId);
                            else if (approve)
                                await _requestService.MarkQueueReadyAsync(request.QueueId.Value);
                            else
                                await _requestService.RemoveQueueEntryAsync(request.QueueId.Value);
                            break;
                        case "Borrow Request" when request.BorrowRequestId.HasValue:
                            if (approve)
                                await _requestService.ApproveBorrowRequestAsync(request.BorrowRequestId.Value, _currentStaffId);
                            else
                                await _requestService.RejectBorrowRequestAsync(request.BorrowRequestId.Value, _currentStaffId);
                            break;
                        case "New Account":
                            if (approve)
                                await _usersService.VerifyBorrowerAsync(request.BorrowerIdNo);
                            else
                                await _usersService.DeactivateBorrowerAsync(request.BorrowerIdNo);
                            break;
                        case "Return Request" when request.TransactionId.HasValue:
                            if (approve)
                            {
                                ReturnReviewInput? review = PromptForReturnReview(
                                    request,
                                    cmbReturnCondition.SelectedItem?.ToString() ?? "Good");
                                if (review is null) return;
                                await _returnService.ProcessReturnAsync(
                                    request.TransactionId.Value,
                                    review.Condition,
                                    _currentStaffId,
                                    assessedFineAmount: review.FineAmount,
                                    initialPaymentAmount: review.PaymentAmount,
                                    paymentMethod: review.PaymentMethod,
                                    paymentReference: review.PaymentReference);
                            }
                            else
                            {
                                string? reason = PromptForReturnRejectionReason();
                                if (reason == null) return;
                                await _returnService.RejectReturnRequestAsync(
                                    request.TransactionId.Value,
                                    _currentStaffId,
                                    reason);
                            }
                            break;
                        case "Fine Payment" when request.TransactionId.HasValue && approve:
                            (string Method, string? Reference, decimal Amount)? payment = PromptForFinePayment(request);
                            if (payment is null) return;
                            await _returnService.RecordFinePaymentAsync(
                                request.TransactionId.Value,
                                _currentStaffId,
                                payment.Value.Method,
                                payment.Value.Reference,
                                paymentAmount: payment.Value.Amount);
                            break;
                        default:
                            throw new InvalidOperationException($"Unsupported request type '{request.RequestType}'.");
                    }
                    processedCount++;
                    if (request.RequestType != "Fine Payment")
                    {
                        ActivityRecorded?.Invoke(this,
                            $"{(approve ? "Processed" : "Rejected/removed")} {request.RequestType} for {request.BorrowerName} ({request.RequestId}).");
                    }
                }

                await LoadRequestsAsync();
                MessageBox.Show(this,
                    $"Processed {processedCount} request(s).",
                    "Requests updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string outcome = processedCount == 0
                    ? "No selected requests were processed."
                    : $"{processedCount} request(s) were processed before the failure; the remaining requests were not processed.";
                MessageBox.Show(this, $"{outcome}\r\n{ex.Message}",
                    "Request processing incomplete", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await LoadRequestsAsync();
            }
        }

        private ReturnReviewInput? PromptForReturnReview(SampleRequestItem request, string condition)
        {
            using var dialog = new Form
            {
                Text = "Accept return and assess fine",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(480, 430)
            };
            decimal suggestedFine = _returnService.ComputeFineAmount(request.DueDate ?? DateTime.Today, DateTime.Today);
            Label intro = new()
            {
                Text = $"{request.BorrowerName} · {request.ItemOrDetail}\nCondition: {condition}",
                AutoSize = true,
                Location = new Point(16, 16)
            };
            Label fineLabel = new() { Text = "FINE ASSESSED (PHP)", AutoSize = true, Location = new Point(16, 66) };
            NumericUpDown fineAmount = new()
            {
                Location = new Point(16, 88),
                Size = new Size(180, 28),
                DecimalPlaces = 2,
                Minimum = 0m,
                Maximum = ReturnService.MaximumFineAmount,
                Increment = 1m,
                Value = Math.Min(ReturnService.MaximumFineAmount, suggestedFine)
            };
            Label fineHint = new()
            {
                Text = $"Suggested late fee: {PesoFormatter.Format(ReturnService.FinePerOverdueDay)} per overdue day. Adjust this amount for damage/loss according to library policy; enter 0 to waive.",
                AutoSize = false,
                Location = new Point(16, 122),
                Size = new Size(448, 38)
            };
            Label paymentLabel = new() { Text = "PAYMENT", AutoSize = true, Location = new Point(16, 170) };
            ComboBox paymentChoice = new()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 192),
                Size = new Size(220, 28)
            };
            paymentChoice.Items.AddRange(new object[] { "No payment now", "Pay full fine now", "Record partial payment" });
            paymentChoice.SelectedIndex = 0;

            Label paymentAmountLabel = new() { Text = "PARTIAL AMOUNT (PHP)", AutoSize = true, Location = new Point(248, 170) };
            NumericUpDown paymentAmount = new()
            {
                Location = new Point(248, 192),
                Size = new Size(120, 28),
                DecimalPlaces = 2,
                Minimum = 0m,
                Maximum = ReturnService.MaximumFineAmount,
                Increment = 1m,
                Enabled = false
            };
            Label methodLabel = new() { Text = "PAYMENT METHOD", AutoSize = true, Location = new Point(16, 232) };
            ComboBox method = new()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 254),
                Size = new Size(200, 28),
                Enabled = false
            };
            method.Items.AddRange(new object[] { "Cash", "Card", "Bank transfer", "Other" });
            method.SelectedIndex = 0;
            Label referenceLabel = new()
            {
                Text = "RECEIPT / TRANSACTION REFERENCE (OPTIONAL)",
                AutoSize = true,
                Location = new Point(16, 294)
            };
            TextBox reference = new()
            {
                Location = new Point(16, 316),
                Size = new Size(448, 28),
                MaxLength = 100,
                Enabled = false
            };
            paymentChoice.SelectedIndexChanged += (_, _) =>
            {
                bool paying = paymentChoice.SelectedIndex > 0;
                paymentAmount.Enabled = paymentChoice.SelectedIndex == 2;
                paymentAmountLabel.Enabled = paymentChoice.SelectedIndex == 2;
                method.Enabled = paying;
                reference.Enabled = paying;
            };
            Button accept = new() { Text = "Accept return", Location = new Point(238, 372), Size = new Size(110, 34) };
            Button cancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(358, 372), Size = new Size(106, 34) };
            ReturnReviewInput? result = null;
            accept.Click += (_, _) =>
            {
                decimal totalFine = fineAmount.Value;
                decimal paidNow = paymentChoice.SelectedIndex switch
                {
                    1 => totalFine,
                    2 => paymentAmount.Value,
                    _ => 0m
                };
                if (paidNow > totalFine || (paymentChoice.SelectedIndex == 2 && paidNow <= 0m))
                {
                    MessageBox.Show(dialog, "Payment must be greater than zero and cannot exceed the fine assessed.",
                        "Invalid payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                result = new ReturnReviewInput(
                    condition,
                    totalFine,
                    paidNow,
                    paidNow > 0m ? method.SelectedItem?.ToString() ?? "Cash" : null,
                    string.IsNullOrWhiteSpace(reference.Text) ? null : reference.Text.Trim());
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };
            dialog.Controls.AddRange(new Control[]
            {
                intro, fineLabel, fineAmount, fineHint, paymentLabel, paymentChoice,
                paymentAmountLabel, paymentAmount, methodLabel, method, referenceLabel,
                reference, accept, cancel
            });
            dialog.AcceptButton = accept;
            dialog.CancelButton = cancel;
            return dialog.ShowDialog(this) == DialogResult.OK ? result : null;
        }

        private (string Method, string? Reference, decimal Amount)? PromptForFinePayment(SampleRequestItem request)
        {
            using var dialog = new Form
            {
                Text = "Record fine payment",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(420, 280)
            };
            Label amount = new()
            {
                Text = $"{request.BorrowerName} · Outstanding: {PesoFormatter.Format(request.AmountDue)}",
                AutoSize = true,
                Location = new Point(16, 16)
            };
            Label paymentAmountLabel = new() { Text = "AMOUNT TO PAY (PHP)", AutoSize = true, Location = new Point(16, 50) };
            NumericUpDown paymentAmount = new()
            {
                Location = new Point(16, 72),
                Size = new Size(180, 28),
                DecimalPlaces = 2,
                Minimum = 0.01m,
                Maximum = Math.Max(0.01m, request.AmountDue),
                Value = Math.Max(0.01m, request.AmountDue),
                Increment = 1m
            };
            Label methodLabel = new() { Text = "PAYMENT METHOD", AutoSize = true, Location = new Point(16, 108) };
            ComboBox method = new()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 130),
                Size = new Size(388, 28)
            };
            method.Items.AddRange(new object[] { "Cash", "Card", "Bank transfer", "Other" });
            method.SelectedIndex = 0;
            Label referenceLabel = new()
            {
                Text = "RECEIPT / TRANSACTION REFERENCE (OPTIONAL)",
                AutoSize = true,
                Location = new Point(16, 166)
            };
            TextBox reference = new()
            {
                Location = new Point(16, 188),
                Size = new Size(388, 28),
                MaxLength = 100
            };
            Button accept = new() { Text = "Record payment", Location = new Point(176, 230), Size = new Size(136, 34) };
            Button cancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(322, 230), Size = new Size(82, 34) };
            accept.Click += (_, _) =>
            {
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };
            dialog.Controls.AddRange(new Control[] { amount, paymentAmountLabel, paymentAmount, methodLabel, method, referenceLabel, reference, accept, cancel });
            dialog.AcceptButton = accept;
            dialog.CancelButton = cancel;
            return dialog.ShowDialog(this) == DialogResult.OK
                ? (method.SelectedItem?.ToString() ?? "Cash", string.IsNullOrWhiteSpace(reference.Text) ? null : reference.Text.Trim(), paymentAmount.Value)
                : null;
        }

        private string? PromptForReturnRejectionReason()
        {
            using var dialog = new Form
            {
                Text = "Reject return request",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(420, 160)
            };
            var prompt = new Label
            {
                Text = "Explain why the returned item cannot be accepted:",
                AutoSize = true,
                Location = new Point(16, 16)
            };
            var reason = new TextBox
            {
                Location = new Point(16, 44),
                Size = new Size(388, 28),
                MaxLength = 250
            };
            var accept = new Button
            {
                Text = "Reject return",
                DialogResult = DialogResult.OK,
                Location = new Point(212, 104),
                Size = new Size(110, 34)
            };
            var cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(330, 104),
                Size = new Size(74, 34)
            };
            dialog.Controls.AddRange(new Control[] { prompt, reason, accept, cancel });
            dialog.AcceptButton = accept;
            dialog.CancelButton = cancel;
            if (dialog.ShowDialog(this) != DialogResult.OK) return null;
            if (reason.Text.Trim().Length < 3)
            {
                MessageBox.Show(this, "Enter a rejection reason of at least 3 characters.", "Reason required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return reason.Text.Trim();
        }
    }
}