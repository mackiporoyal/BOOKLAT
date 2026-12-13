#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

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
        string Notes);

    public sealed partial class ucManageRequests : UserControl
    {
        private readonly List<SampleRequestItem> _requests = new();
        private readonly Dictionary<string, Button> _filterSwitchButtons = new();
        private string? _selectedRequestId;
        private string _activeFilter = "All";
        private bool _isPopulatingGrid;

        public event EventHandler<string>? ActivityRecorded;
        public event EventHandler<int>? PendingCountChanged;

        public ucManageRequests()
        {
            InitializeComponent();
            BuildFilterSegmentedSwitch();
            ConfigureRequestsGrid();
            SeedSampleRequests();
            WireEvents();
            ApplyFilter("All");
        }

        private void BuildFilterSegmentedSwitch()
        {
            pnlFilterSwitchHost.Controls.Clear();
            _filterSwitchButtons.Clear();

            string[] labels = { "All", "Borrow", "Return", "Register" };
            string[] filterKeys = { "All", "Borrow Request", "Return Request", "User Register Request" };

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

        private void ConfigureRequestsGrid()
        {
            dgvRequests.Columns.Clear();

            dgvRequests.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Select",
                HeaderText = "",
                FillWeight = 6,
                MinimumWidth = 26
            });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReqId",
                HeaderText = "REQ ID",
                FillWeight = 13,
                MinimumWidth = 58
            });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Type",
                HeaderText = "TYPE",
                FillWeight = 20,
                MinimumWidth = 86
            });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Borrower",
                HeaderText = "BORROWER",
                FillWeight = 23,
                MinimumWidth = 92
            });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Detail",
                HeaderText = "ITEM / DETAIL",
                FillWeight = 21,
                MinimumWidth = 92
            });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Submitted",
                HeaderText = "DATE",
                FillWeight = 8,
                MinimumWidth = 42
            });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "STATUS",
                FillWeight = 9,
                MinimumWidth = 52
            });
        }

        private void SeedSampleRequests()
        {
            _requests.Clear();
            _requests.AddRange(new[]
            {
                new SampleRequestItem(
                    RequestId: "REQ-1041",
                    RequestType: "Borrow Request",
                    BorrowerIdNo: "02000123456",
                    BorrowerName: "Juan Dela Cruz",
                    ItemOrDetail: "Operating System Concepts (Copy #2)",
                    SubmittedDate: "Dec 13",
                    Status: "Pending",
                    Notes: "Standard 7-day student loan. 0 unreturned books, 92 credit score."),

                new SampleRequestItem(
                    RequestId: "REQ-1042",
                    RequestType: "Return Request",
                    BorrowerIdNo: "2026-00456",
                    BorrowerName: "Maria Santos",
                    ItemOrDetail: "Clean Code (Copy #1)",
                    SubmittedDate: "Dec 13",
                    Status: "Pending",
                    Notes: "Return request at circulation desk; check copy condition and fees."),

                new SampleRequestItem(
                    RequestId: "REQ-1043",
                    RequestType: "Borrow Request",
                    BorrowerIdNo: "2026-00781",
                    BorrowerName: "Angela Reyes",
                    ItemOrDetail: "Introduction to Algorithms (Copy #1)",
                    SubmittedDate: "Dec 12",
                    Status: "Pending",
                    Notes: "Requested pickup at main circulation desk for BSCS coursework."),

                new SampleRequestItem(
                    RequestId: "REQ-1044",
                    RequestType: "User Register Request",
                    BorrowerIdNo: "2026-00812",
                    BorrowerName: "Carlo Villanueva",
                    ItemOrDetail: "BSCS 2-A Student Registration",
                    SubmittedDate: "Dec 12",
                    Status: "Pending",
                    Notes: "New borrower registration request awaiting staff verification.")
            });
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

            dgvRequests.SelectionChanged += (_, _) =>
            {
                if (_isPopulatingGrid) return;
                if (dgvRequests.CurrentRow?.Cells["ReqId"]?.Value is string reqId)
                {
                    _selectedRequestId = reqId;
                }
            };
            pnlTopBar.Resize += (_, _) => LayoutTopBarControls();
            pnlDetailBox.Resize += (_, _) => ResizeCheckedItemCards();
            pnlDetailCard.Resize += (_, _) => LayoutDetailCardButtons();

            btnApproveReq.Click += (_, _) => ProcessRequests("Approved");
            btnRejectReq.Click += (_, _) => ProcessRequests("Rejected");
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

            int boxTop = lblCheckedSummary.Bottom + 8;
            int boxHeight = Math.Max(90, btnY - 12 - boxTop);
            pnlDetailBox.SetBounds(pad, boxTop, availableWidth, boxHeight);

            ResizeCheckedItemCards();
        }

        private void ApplyFilter(string filter)
        {
            _activeFilter = filter;
            UpdateFilterButtonStyles();

            string query = txtSearchReq.Text.Trim();
            IEnumerable<SampleRequestItem> filtered = _requests;

            if (!string.Equals(filter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(r => r.RequestType.Equals(filter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = filtered.Where(r =>
                    r.RequestId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.RequestType.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.BorrowerIdNo.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.BorrowerName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    r.ItemOrDetail.Contains(query, StringComparison.OrdinalIgnoreCase));
            }

            List<SampleRequestItem> rows = filtered.ToList();

            _isPopulatingGrid = true;
            dgvRequests.Rows.Clear();

            foreach (SampleRequestItem req in rows)
            {
                int idx = dgvRequests.Rows.Add(
                    false,
                    req.RequestId,
                    req.RequestType,
                    $"{req.BorrowerName} ({req.BorrowerIdNo})",
                    req.ItemOrDetail,
                    req.SubmittedDate,
                    req.Status);

                DataGridViewCell statusCell = dgvRequests.Rows[idx].Cells["Status"];
                statusCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                statusCell.Style.ForeColor = req.Status switch
                {
                    "Approved" => Color.FromArgb(24, 128, 68),
                    "Rejected" => Color.FromArgb(182, 54, 42),
                    _ => Color.FromArgb(180, 110, 0)
                };
            }
            _isPopulatingGrid = false;

            int pendingCount = _requests.Count(r => r.Status == "Pending");
            lblPendingBadge.Text = $"{pendingCount} Pending";
            PendingCountChanged?.Invoke(this, pendingCount);

            _selectedRequestId = rows.Count > 0 ? rows[0].RequestId : null;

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

            lblCheckedSummary.Text = $"{checkedIds.Count} checked request(s) listed top to bottom";

            List<SampleRequestItem> checkedItems = checkedIds
                .Select(id => _requests.FirstOrDefault(r => r.RequestId == id))
                .Where(r => r != null)
                .Cast<SampleRequestItem>()
                .ToList();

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

                var lblMeta = new Label
                {
                    Text = $"Date: {req.SubmittedDate} · {req.Notes}",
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
            bool hasActionableSelection = checkedIds.Count > 0 &&
                _requests.Any(r =>
                    checkedIds.Contains(r.RequestId) &&
                    string.Equals(r.Status, "Pending", StringComparison.OrdinalIgnoreCase));

            btnApproveReq.Enabled = hasActionableSelection;
            btnRejectReq.Enabled = hasActionableSelection;

            btnApproveReq.BackColor = hasActionableSelection
                ? Color.FromArgb(24, 128, 68)
                : Color.FromArgb(168, 204, 182);

            btnRejectReq.BackColor = hasActionableSelection
                ? Color.FromArgb(182, 54, 42)
                : Color.FromArgb(228, 168, 162);
        }
        private void LayoutTopBarControls()
        {
            int rightPad = 12;
            int gap = 10;
            int switchWidth = pnlFilterSwitchHost.Width;
            int switchHeight = pnlFilterSwitchHost.Height;
            int targetX = pnlTopBar.ClientSize.Width - rightPad - switchWidth;
            int minX = lblPendingBadge.Right + gap;
            int centeredY = Math.Max(0, (pnlTopBar.ClientSize.Height - switchHeight) / 2);

            pnlFilterSwitchHost.Location = new Point(Math.Max(minX, targetX), centeredY);
        }

        private void ProcessRequests(string newStatus)
        {
            List<string> targetIds = GetCheckedRequestIds();
            if (targetIds.Count == 0)
                return;

            int updatedCount = 0;
            for (int i = 0; i < _requests.Count; i++)
            {
                SampleRequestItem item = _requests[i];
                if (targetIds.Contains(item.RequestId) &&
                    string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    _requests[i] = item with { Status = newStatus };
                    ActivityRecorded?.Invoke(this, $"{newStatus} {item.RequestType} {item.RequestId} for {item.BorrowerName}");
                    updatedCount++;
                }
            }

            if (updatedCount == 0)
                return;

            ApplyFilter(_activeFilter);

            MessageBox.Show(
                this,
                updatedCount == 1
                    ? $"1 checked request marked as {newStatus}."
                    : $"{updatedCount} checked requests marked as {newStatus}.",
                $"Requests {newStatus}",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}