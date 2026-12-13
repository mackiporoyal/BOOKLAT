#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManageActivityLog : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldAccent = Color.FromArgb(245, 184, 0);
        private static readonly Color CardBorder = Color.FromArgb(168, 178, 198);
        private static readonly Color WarmBorder = Color.FromArgb(215, 210, 198);
        private static readonly Color SubtleFill = Color.FromArgb(244, 240, 232);
        private static readonly Color MutedText = Color.FromArgb(95, 108, 128);
        private static readonly Color BodyText = Color.FromArgb(40, 52, 72);

        private enum LogScope
        {
            Borrower,
            Staff
        }

        internal sealed record BorrowerLogEntry(
            int Id,
            string RequestNo,
            string BorrowerName,
            string BorrowerIdNo,
            string ActionType,
            string ActionedByStaff,
            string Details,
            DateTime Timestamp);

        internal sealed record StaffLogEntry(
            int Id,
            int StaffId,
            string StaffName,
            string ActionType,
            string Details,
            DateTime Timestamp);

        private LogScope _activeScope = LogScope.Borrower;

        public ucManageActivityLog()
        {
            InitializeComponent();

            AttachCardAccentAndBorder(pnlCard);
            StyleGrid();
            WireEvents();
            SetScope(LogScope.Borrower);
        }
        private static void AttachCardAccentAndBorder(Panel card)
        {
            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            typeof(Control).GetProperty("DoubleBuffered", flags)?.SetValue(card, true, null);
            typeof(Control).GetProperty("ResizeRedraw", flags)?.SetValue(card, true, null);

            card.Paint += (_, e) =>
            {
                using var borderPen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);

                using var topBarBrush = new SolidBrush(Navy);
                e.Graphics.FillRectangle(topBarBrush, 0, 0, card.Width, 3);
            };
        }

        private void StyleGrid()
        {
            dgvLog.ColumnHeadersDefaultCellStyle.BackColor = SubtleFill;
            dgvLog.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
            dgvLog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            dgvLog.ColumnHeadersDefaultCellStyle.SelectionBackColor = SubtleFill;
            dgvLog.ColumnHeadersDefaultCellStyle.SelectionForeColor = Navy;
            dgvLog.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

            dgvLog.DefaultCellStyle.BackColor = Color.White;
            dgvLog.DefaultCellStyle.ForeColor = BodyText;
            dgvLog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 241, 249);
            dgvLog.DefaultCellStyle.SelectionForeColor = Navy;
            dgvLog.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgvLog.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void WireEvents()
        {
            btnBorrowerLog.Click += (_, _) => SetScope(LogScope.Borrower);
            btnStaffLog.Click += (_, _) => SetScope(LogScope.Staff);
            cboActionFilter.SelectedIndexChanged += (_, _) => RefreshLog();
            txtSearch.TextChanged += (_, _) => RefreshLog();
        }

        private void SetScope(LogScope scope)
        {
            _activeScope = scope;

            ApplyScopeButtonStyle(btnBorrowerLog, scope == LogScope.Borrower);
            ApplyScopeButtonStyle(btnStaffLog, scope == LogScope.Staff);

            dgvLog.Columns.Clear();
            if (scope == LogScope.Borrower)
            {
                AddColumns(
                    ("Activity ID", 10f, 75),
                    ("When", 14f, 110),
                    ("Borrower", 18f, 130),
                    ("Request / Action", 18f, 135),
                    ("Actioned By", 14f, 110),
                    ("Details", 26f, 200));
            }
            else
            {
                AddColumns(
                    ("Activity ID", 10f, 75),
                    ("When", 15f, 115),
                    ("Staff", 15f, 110),
                    ("Action", 18f, 130),
                    ("Details", 42f, 240));
            }

            cboActionFilter.Items.Clear();
            cboActionFilter.Items.Add("All actions");
            if (scope == LogScope.Borrower)
            {
                cboActionFilter.Items.AddRange(new object[]
                {
                    "REQUEST_SUBMITTED",
                    "REQUEST_APPROVED",
                    "REQUEST_REJECTED",
                    "RETURN_REQUESTED",
                    "RETURN_ACCEPTED"
                });
            }
            else
            {
                cboActionFilter.Items.AddRange(new object[]
                {
                    "BOOK_ADDED",
                    "BOOK_ARCHIVED",
                    "THESIS_UPLOADED",
                    "USER_UPDATED",
                    "FINE_SETTLED"
                });
            }
            cboActionFilter.SelectedIndex = 0;

            RefreshLog();
        }

        private void AddColumns(params (string Header, float Weight, int MinWidth)[] columns)
        {
            foreach (var (header, weight, minWidth) in columns)
            {
                dgvLog.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = header.ToUpperInvariant(),
                    FillWeight = weight,
                    MinimumWidth = minWidth,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }
        }

        private static void ApplyScopeButtonStyle(Button button, bool active)
        {
            button.BackColor = active ? Navy : Color.White;
            button.ForeColor = active ? Color.White : Navy;
            button.FlatAppearance.BorderColor = active ? Navy : WarmBorder;
            button.FlatAppearance.BorderSize = 1;
        }

        private static string FormatWhen(DateTime ts)
        {
            DateTime today = DateTime.Today;
            if (ts.Date == today) return $"Today · {ts:h:mm tt}";
            if (ts.Date == today.AddDays(-1)) return $"Yesterday · {ts:h:mm tt}";
            return $"{ts:MMM d} · {ts:h:mm tt}";
        }

        private static IReadOnlyList<BorrowerLogEntry> SampleBorrowerEntries()
        {
            DateTime today = DateTime.Today;
            return new List<BorrowerLogEntry>
            {
                new(106, "#0417", "Ana Cruz", "2026-00161", "RETURN_REQUESTED", "Pending review",
                    "Requested return for \"Astronomy\" (ACC-2026-0104)", today.AddHours(11).AddMinutes(2)),
                new(105, "#0416", "Juan Dela Cruz", "2026-00123", "RETURN_ACCEPTED", "bSales (Librarian)",
                    "Accepted return for \"Physics for Scientists\" (ACC-2026-0142) • 2 days overdue", today.AddHours(10).AddMinutes(48)),
                new(104, "#0415", "Carlos Mendoza", "2026-00174", "REQUEST_REJECTED", "jMandac (Staff)",
                    "Rejected borrow request for \"Data Structures\" • Credit score below 60", today.AddHours(10).AddMinutes(35)),
                new(103, "#0414", "Maria Lopez", "2026-00148", "REQUEST_SUBMITTED", "Pending review",
                    "Submitted borrow request for \"Web Development\" (ACC-2026-0129)", today.AddHours(10).AddMinutes(22)),
                new(102, "#0413", "Juan Dela Cruz", "2026-00123", "REQUEST_APPROVED", "bSales (Librarian)",
                    "Approved borrow request for \"Organic Chemistry\" (ACC-2026-0118)", today.AddHours(10).AddMinutes(12)),
                new(101, "#0412", "Juan Dela Cruz", "2026-00123", "REQUEST_APPROVED", "mreyes (Staff)",
                    "Approved borrow request for \"Database Systems\"", today.AddDays(-1).AddHours(14).AddMinutes(20)),
            };
        }

        private static IReadOnlyList<StaffLogEntry> SampleStaffEntries()
        {
            DateTime today = DateTime.Today;
            return new List<StaffLogEntry>
            {
                new(4, 12, "jMandac", "BOOK_ADDED", "Added book \"Cloud Computing\"", today.AddHours(10).AddMinutes(31)),
                new(3, 15, "bCarpio", "THESIS_UPLOADED", "Uploaded thesis \"IoT Irrigation\"", today.AddHours(9).AddMinutes(50)),
                new(2, 1, "admin", "BOOK_ARCHIVED", "Archived book ISBN 978-0-00-000412-3", today.AddDays(-1).AddHours(16)),
                new(1, 9, "mreyes", "FINE_SETTLED", "Settled overdue fine for borrower 2026-00123", today.AddDays(-1).AddHours(14).AddMinutes(20)),
            };
        }

        public void RefreshLog()
        {
            string selectedAction = cboActionFilter.SelectedItem?.ToString() ?? "All actions";
            string query = txtSearch.Text.Trim();

            dgvLog.Rows.Clear();

            if (_activeScope == LogScope.Borrower)
            {
                var rows = SampleBorrowerEntries()
                    .Where(e =>
                        (selectedAction == "All actions" || string.Equals(e.ActionType, selectedAction, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrWhiteSpace(query) ||
                         e.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.RequestNo.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.BorrowerName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.BorrowerIdNo.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.ActionedByStaff.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.ActionType.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.Details.Contains(query, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                foreach (BorrowerLogEntry entry in rows)
                {
                    dgvLog.Rows.Add(
                        $"#{entry.Id}",
                        FormatWhen(entry.Timestamp),
                        $"{entry.BorrowerName} ({entry.BorrowerIdNo})",
                        $"{entry.RequestNo} · {entry.ActionType}",
                        entry.ActionedByStaff,
                        entry.Details);
                }

                lblSummary.ForeColor = MutedText;
                lblSummary.Text = $"Showing {rows.Count} borrower {(rows.Count == 1 ? "entry" : "entries")}";
            }
            else
            {
                var rows = SampleStaffEntries()
                    .Where(e =>
                        (selectedAction == "All actions" || string.Equals(e.ActionType, selectedAction, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrWhiteSpace(query) ||
                         e.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.StaffName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.ActionType.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                         e.Details.Contains(query, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                foreach (StaffLogEntry entry in rows)
                {
                    dgvLog.Rows.Add(
                        $"#{entry.Id}",
                        FormatWhen(entry.Timestamp),
                        entry.StaffName,
                        entry.ActionType,
                        entry.Details);
                }

                lblSummary.ForeColor = MutedText;
                lblSummary.Text = $"Showing {rows.Count} staff {(rows.Count == 1 ? "entry" : "entries")}";
            }
        }
    }
}