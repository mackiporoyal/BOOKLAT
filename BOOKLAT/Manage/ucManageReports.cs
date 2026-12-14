#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;

namespace BOOKLAT.UI.Manage
{
    public sealed partial class ucManageReports : UserControl
    {
        private readonly ManageReportsService _reportsService = new();
        private int _reportRequestId;

        public event EventHandler<string>? ActivityRecorded;

        public ucManageReports()
        {
            InitializeComponent();
            ConfigureSummaryStripGrid();
            ConfigureBookReportGrid();
            dtpRangeStart.Value = DateTime.Today;
            dtpRangeEnd.Value = DateTime.Today;
            WireEvents();
            _ = LoadReportAsync();
        }

        private void ConfigureSummaryStripGrid()
        {
            dgvSummaryStrip.Columns.Clear();

            dgvSummaryStrip.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalTitles",
                HeaderText = "BOOK TITLES",
                FillWeight = 16
            });
            dgvSummaryStrip.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalCopies",
                HeaderText = "TOTAL COPIES",
                FillWeight = 16
            });
            dgvSummaryStrip.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Available",
                HeaderText = "AVAILABLE",
                FillWeight = 16
            });
            dgvSummaryStrip.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PendingReturn",
                HeaderText = "RETURN PENDING",
                FillWeight = 16
            });
            dgvSummaryStrip.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Queued",
                HeaderText = "ACTIVE QUEUE",
                FillWeight = 16
            });
            dgvSummaryStrip.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TopTitle",
                HeaderText = "MOST BORROWED TITLE",
                FillWeight = 20
            });
        }

        private void ConfigureBookReportGrid()
        {
            dgvBookReport.Columns.Clear();

            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Isbn",
                HeaderText = "ISBN",
                FillWeight = 15,
                MinimumWidth = 110
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "TITLE",
                FillWeight = 24,
                MinimumWidth = 150
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Author",
                HeaderText = "AUTHOR",
                FillWeight = 16,
                MinimumWidth = 110
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Section",
                HeaderText = "SECTION",
                FillWeight = 11,
                MinimumWidth = 80
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DateReceived",
                HeaderText = "DATE RECEIVED",
                FillWeight = 12,
                MinimumWidth = 100
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CallNumber",
                HeaderText = "CALL NUMBER",
                FillWeight = 12,
                MinimumWidth = 100
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EditionVolumes",
                HeaderText = "EDITION / VOLUMES",
                FillWeight = 13,
                MinimumWidth = 110
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ratio",
                HeaderText = "AVAIL / TOTAL",
                FillWeight = 9,
                MinimumWidth = 70
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Availability",
                HeaderText = "AVAILABILITY",
                FillWeight = 10,
                MinimumWidth = 80
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BorrowRequestStatus",
                HeaderText = "BORROW REQUEST STATUS",
                FillWeight = 18,
                MinimumWidth = 150
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BorrowCount",
                HeaderText = "BORROWED IN PERIOD",
                FillWeight = 10,
                MinimumWidth = 90
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "QueueCount",
                HeaderText = "QUEUE",
                FillWeight = 7,
                MinimumWidth = 55
            });
        }

        private void WireEvents()
        {
            btnGenerateReport.Click += async (_, _) => await LoadReportAsync();
            btnExportReport.Click += async (_, _) => await GenerateCsvAsync();
        }

        private async Task LoadReportAsync()
        {
            int requestId = ++_reportRequestId;
            DateTime startDate = dtpRangeStart.Value.Date;
            DateTime endDate = dtpRangeEnd.Value.Date;
            string selectedSection = cmbSectionFilter.SelectedItem?.ToString() ?? "All Sections";

            if (startDate > endDate)
            {
                dgvSummaryStrip.Rows.Clear();
                dgvBookReport.Rows.Clear();
                lblCoverageRange.Text = "Choose a start date on or before the end date.";
                return;
            }

            btnGenerateReport.Enabled = false;
            try
            {
                ManageReportSnapshot report = await _reportsService.GetReportAsync(
                    "Custom", endDate, selectedSection,
                    customStartDate: startDate,
                    customEndDate: endDate);
                if (requestId != _reportRequestId) return;
                string rangeEndText = report.RangeEndExclusive.AddDays(-1).ToString("MMM dd, yyyy");
                string rangeText = report.RangeStart.Date == report.RangeEndExclusive.Date.AddDays(-1)
                    ? report.RangeStart.ToString("MMM dd, yyyy")
                    : $"{report.RangeStart:MMM dd, yyyy} – {rangeEndText}";

                lblCoverageRange.Text = $"Period: {rangeText}  ·  Section: {selectedSection}  ·  Live database";
                dgvSummaryStrip.Rows.Clear();
                dgvSummaryStrip.Rows.Add(report.TotalTitles, report.TotalCopies, report.AvailableCopies,
                    report.ReturnPendingCopies, report.ActiveQueueEntries, report.MostBorrowedTitle);

                dgvBookReport.Rows.Clear();
                foreach (ManageReportBook book in report.Books)
                {
                    string availability = book.AvailabilityStatus;
                    int rowIndex = dgvBookReport.Rows.Add(
                        BOOKLAT.Models.IsbnFormatter.FormatForDisplay(book.Isbn),
                        book.Title,
                        book.Author,
                        book.Section,
                        book.DateReceived?.ToString("yyyy-MM-dd") ?? "Not recorded",
                        string.IsNullOrWhiteSpace(book.CallNumber) ? "Not recorded" : book.CallNumber,
                        $"{(string.IsNullOrWhiteSpace(book.Edition) ? "Not recorded" : book.Edition)} / {(book.Volumes > 0 ? book.Volumes.ToString() : "—")}",
                        $"{book.AvailableCopies} / {book.TotalCopies}",
                        availability,
                        book.BorrowRequestStatus,
                        book.BorrowCount,
                        book.QueueCount);
                    dgvBookReport.Rows[rowIndex].Cells["BorrowRequestStatus"].ToolTipText = book.BorrowRequestStatus;
                    dgvBookReport.Rows[rowIndex].Cells["Availability"].ToolTipText =
                        $"Available {book.AvailableCopies} · Borrowed {book.BorrowedCopies} · " +
                        $"Borrow pending {book.BorrowRequestPendingCopies} · Return pending {book.ReturnPendingCopies}";
                    if (availability.StartsWith("Available", StringComparison.OrdinalIgnoreCase))
                    {
                        dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.ForeColor = Color.FromArgb(22, 128, 61);
                        dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
                    }
                    else if (availability.Contains("pending", StringComparison.OrdinalIgnoreCase) || availability == "Currently borrowed" || availability == "Queue active")
                    {
                        dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.ForeColor = Color.FromArgb(180, 110, 0);
                        dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
                    }
                    else if (availability == "Unavailable")
                    {
                        dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                        dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to generate the report from the database.\r\n{ex.Message}",
                    "Report unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (requestId == _reportRequestId)
                    btnGenerateReport.Enabled = true;
            }
        }

        private async Task GenerateCsvAsync()
        {
            DateTime startDate = dtpRangeStart.Value.Date;
            DateTime endDate = dtpRangeEnd.Value.Date;
            if (startDate > endDate)
            {
                MessageBox.Show(this, "Choose a start date on or before the end date.",
                    "Invalid date range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnExportReport.Enabled = false;
            try
            {
                string selectedSection = cmbSectionFilter.SelectedItem?.ToString() ?? "All Sections";
                ManageReportSnapshot report = await _reportsService.GetReportAsync(
                    "Custom", endDate, selectedSection,
                    customStartDate: startDate,
                    customEndDate: endDate);

                using var dialog = new SaveFileDialog
                {
                    Title = "Generate Report CSV",
                    Filter = "CSV Files (*.csv)|*.csv",
                    DefaultExt = "csv",
                    AddExtension = true,
                    FileName = $"BOOKLAT_Report_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv"
                };
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;

                StringBuilder csv = new();
                csv.AppendLine("ISBN,Title,Author,Section,Date Received,Call Number,Edition,Volumes,Available / Total,Availability,Borrow Request Status,Borrowed in Period,Active Queue");
                foreach (ManageReportBook book in report.Books)
                {
                    string availability = book.AvailabilityStatus;
                    string[] fields =
                    {
                        EscapeCsv(BOOKLAT.Models.IsbnFormatter.FormatForDisplay(book.Isbn)),
                        EscapeCsv(book.Title),
                        EscapeCsv(book.Author),
                        EscapeCsv(book.Section),
                        EscapeCsv(book.DateReceived?.ToString("yyyy-MM-dd") ?? "Not recorded"),
                        EscapeCsv(string.IsNullOrWhiteSpace(book.CallNumber) ? "Not recorded" : book.CallNumber),
                        EscapeCsv(string.IsNullOrWhiteSpace(book.Edition) ? "Not recorded" : book.Edition),
                        EscapeCsv(book.Volumes > 0 ? book.Volumes.ToString() : string.Empty),
                        EscapeCsv($"{book.AvailableCopies} / {book.TotalCopies}"),
                        EscapeCsv(availability),
                        EscapeCsv(book.BorrowRequestStatus),
                        EscapeCsv(book.BorrowCount.ToString()),
                        EscapeCsv(book.QueueCount.ToString())
                    };
                    csv.AppendLine(string.Join(",", fields));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(), Encoding.UTF8);
                ActivityRecorded?.Invoke(this, $"Generated report CSV for {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}.");
                MessageBox.Show(this, "Report CSV generated successfully.", "CSV Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to generate the report CSV.\r\n{ex.Message}",
                    "CSV generation failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnExportReport.Enabled = true;
            }
        }

        private static string EscapeCsv(string? value)
        {
            string safe = value ?? string.Empty;
            return safe.Contains(',') || safe.Contains('"') || safe.Contains('\r') || safe.Contains('\n')
                ? $"\"{safe.Replace("\"", "\"\"")}\""
                : safe;
        }
    }
}