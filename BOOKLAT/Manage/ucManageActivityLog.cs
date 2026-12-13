#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Manage
{
    public enum ActivityLogStream
    {
        Borrower,
        StaffLibrary
    }

    public sealed record ActivityLogEntry(
        DateTime Timestamp,
        ActivityLogStream Stream,
        string Actor,
        string Action,
        string Details);

    public sealed partial class ucManageActivitylog : UserControl
    {
        private readonly List<ActivityLogEntry> _entries = new();
        private readonly Dictionary<string, System.Windows.Forms.Button> _switchButtons = new();
        private readonly ManageActivityLogService _activityLogService = new();
        private string _activeFilter = "All"; // "All", "Borrower", "StaffLibrary"
        private int _staffId;

        public IReadOnlyList<ActivityLogEntry> Entries => _entries;

        public ucManageActivitylog()
        {
            InitializeComponent();
            BooklatTheme.ApplySearchField(txtSearch, height: 38);
            BooklatTheme.ApplyButtonStyle(btnSearch, ButtonRole.Primary);
            BooklatTheme.ApplyButtonStyle(btnClearSearch, ButtonRole.Secondary);
            BuildSegmentedSwitch();
            WireEvents();
            ApplyFilter("All");
        }

        private void BuildSegmentedSwitch()
        {
            pnlSwitchHost.Controls.Clear();
            _switchButtons.Clear();

            string[] options = { "All", "Borrower", "Staff / Library" };
            string[] keys = { "All", "Borrower", "StaffLibrary" };

            int width = pnlSwitchHost.Width;
            int height = pnlSwitchHost.Height;
            int segWidth = width / options.Length;

            for (int i = 0; i < options.Length; i++)
            {
                int x = i * segWidth;
                int w = (i == options.Length - 1) ? (width - x) : segWidth;
                bool isFirst = i == 0;
                bool isLast = i == options.Length - 1;
                string key = keys[i];

                var btn = new System.Windows.Forms.Button
                {
                    Text = options[i],
                    Tag = key,
                    Location = new Point(x, 0),
                    Size = new Size(w, height),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                    UseVisualStyleBackColor = false
                };
                btn.FlatAppearance.BorderSize = 0;

                btn.Paint += (_, e) =>
                {
                    bool active = string.Equals(_activeFilter, key, StringComparison.Ordinal);
                    Color navy = Color.FromArgb(16, 35, 72);
                    Color fill = active ? navy : Color.White;
                    Color text = active ? Color.White : navy;
                    Color border = Color.FromArgb(205, 199, 187);

                    var rect = new RectangleF(0.5F, 0.5F, btn.Width - 1F, btn.Height - 1F);
                    float r = 16F;

                    using GraphicsPath path = CreateSegmentPath(rect, r, isFirst, isLast);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.Clear(Color.FromArgb(250, 246, 238));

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
                pnlSwitchHost.Controls.Add(btn);
                _switchButtons[key] = btn;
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

        private void ApplyFilter(string filterKey)
        {
            _activeFilter = filterKey;
            foreach (var kvp in _switchButtons)
            {
                kvp.Value.Invalidate();
            }
            ReloadLogGrid();
        }

        private void WireEvents()
        {
            btnSearch.Click += (_, _) => ReloadLogGrid();
            txtSearch.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ReloadLogGrid();
                }
            };

            btnClearSearch.Click += (_, _) =>
            {
                txtSearch.Clear();
                ReloadLogGrid();
            };

            btnExportCsv.Click += (_, _) => ExportVisibleEntriesToCsv();
        }

        public void SetCurrentStaffId(int staffId) => _staffId = staffId;

        public async Task LoadEntriesAsync()
        {
            try
            {
                IReadOnlyList<ManageActivityLogItem> entries = await _activityLogService.GetRecentAsync();
                _entries.Clear();
                _entries.AddRange(entries.Select(entry => new ActivityLogEntry(
                    entry.Timestamp,
                    string.Equals(entry.Stream, "Borrower", StringComparison.OrdinalIgnoreCase)
                        ? ActivityLogStream.Borrower
                        : ActivityLogStream.StaffLibrary,
                    entry.Actor,
                    entry.Action,
                    entry.Details)));
                ReloadLogGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to load the activity log from the database.\r\n{ex.Message}",
                    "Activity log unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async void RecordActivity(
            string details,
            string category = "StaffLibrary",
            string action = "Activity Recorded",
            string? actor = null,
            ActivityLogStream? stream = null)
        {
            if (string.IsNullOrWhiteSpace(details)) return;
            if (_staffId <= 0)
            {
                MessageBox.Show(this, "Sign in as staff before recording activity.",
                    "Activity log unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ActivityLogStream resolvedStream = stream ?? InferStream(category, details);
            string resolvedAction = InferAction(action, details);
            ActivityLogEntry entry = new(
                DateTime.Now,
                resolvedStream,
                string.IsNullOrWhiteSpace(actor) ? "Staff" : actor.Trim(),
                resolvedAction,
                details.Trim());
            _entries.Insert(0, entry);
            ReloadLogGrid();

            try
            {
                await _activityLogService.RecordAsync(_staffId, resolvedStream.ToString(), resolvedAction, details.Trim());
            }
            catch (Exception ex)
            {
                _entries.Remove(entry);
                ReloadLogGrid();
                MessageBox.Show(this, $"The activity could not be saved to the database.\r\n{ex.Message}",
                    "Activity log save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static ActivityLogStream InferStream(string category, string details)
        {
            if (string.Equals(category, "Borrower", StringComparison.OrdinalIgnoreCase) ||
                details.Contains("borrow", StringComparison.OrdinalIgnoreCase) ||
                details.Contains("return", StringComparison.OrdinalIgnoreCase) ||
                details.Contains("queue", StringComparison.OrdinalIgnoreCase) ||
                details.Contains("request", StringComparison.OrdinalIgnoreCase))
            {
                return ActivityLogStream.Borrower;
            }

            return ActivityLogStream.StaffLibrary;
        }

        private static string InferAction(string currentAction, string details)
        {
            if (!string.Equals(currentAction, "Activity Recorded", StringComparison.OrdinalIgnoreCase))
                return currentAction;

            if (details.StartsWith("Added ", StringComparison.OrdinalIgnoreCase))
                return "Added Record";
            if (details.StartsWith("Archived ", StringComparison.OrdinalIgnoreCase) ||
                details.StartsWith("Deleted ", StringComparison.OrdinalIgnoreCase))
                return "Archived Record";
            if (details.Contains("export", StringComparison.OrdinalIgnoreCase))
                return "Exported Statement";

            return "Activity Recorded";
        }

        private void ReloadLogGrid()
        {
            string query = txtSearch.Text.Trim();

            var filtered = _entries.Where(entry =>
                (_activeFilter == "All" ||
                 (_activeFilter == "Borrower" && entry.Stream == ActivityLogStream.Borrower) ||
                 (_activeFilter == "StaffLibrary" && entry.Stream == ActivityLogStream.StaffLibrary)) &&
                (string.IsNullOrWhiteSpace(query) ||
                 FormatStreamLabel(entry.Stream).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 entry.Actor.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 entry.Action.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 entry.Details.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 entry.Timestamp.ToString("yyyy-MM-dd HH:mm").Contains(query, StringComparison.OrdinalIgnoreCase)));

            dgvActivityLog.Rows.Clear();

            foreach (ActivityLogEntry entry in filtered)
            {
                dgvActivityLog.Rows.Add(
                    entry.Timestamp.ToString("MMM dd, yyyy hh:mm tt"),
                    FormatStreamLabel(entry.Stream),
                    entry.Actor,
                    entry.Action,
                    entry.Details);
            }

            int borrowerCount = _entries.Count(e => e.Stream == ActivityLogStream.Borrower);
            int staffCount = _entries.Count(e => e.Stream == ActivityLogStream.StaffLibrary);
            lblSummary.Text = $"Showing {dgvActivityLog.Rows.Count} of {_entries.Count} log entries ({borrowerCount} borrower · {staffCount} staff / library)";
        }

        private static string FormatStreamLabel(ActivityLogStream stream) =>
            stream == ActivityLogStream.Borrower ? "Borrower" : "Staff / Library";

        private void ExportVisibleEntriesToCsv()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Export Activity Log",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"BOOKLAT_{_activeFilter}_ActivityLog_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            sb.AppendLine("Timestamp,Log Type,Actor,Action,Details");

            foreach (DataGridViewRow row in dgvActivityLog.Rows)
            {
                if (row.IsNewRow) continue;

                string[] fields =
                {
                    EscapeCsv(row.Cells[colTimestamp.Name].Value?.ToString()),
                    EscapeCsv(row.Cells[colStream.Name].Value?.ToString()),
                    EscapeCsv(row.Cells[colActor.Name].Value?.ToString()),
                    EscapeCsv(row.Cells[colAction.Name].Value?.ToString()),
                    EscapeCsv(row.Cells[colDetails.Name].Value?.ToString())
                };
                sb.AppendLine(string.Join(",", fields));
            }

            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show(this, "Activity log exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscapeCsv(string? value)
        {
            string safe = value ?? string.Empty;
            if (safe.Contains('"') || safe.Contains(',') || safe.Contains('\n') || safe.Contains('\r'))
            {
                return $"\"{safe.Replace("\"", "\"\"")}\"";
            }
            return safe;
        }
    }
}