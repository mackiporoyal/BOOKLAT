#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT;
using BOOKLAT.UI.Common;

namespace BOOKLAT.UI.Manage
{
    public sealed partial class ucManageReports : UserControl
    {
        private string _activePeriod = "Daily";

        public event EventHandler<string>? ActivityRecorded;

        public ucManageReports()
        {
            InitializeComponent();
            ConfigureSummaryStripGrid();
            ConfigureBookReportGrid();
            WireEvents();
            ApplyPeriod("Daily");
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
                Name = "QueueCount",
                HeaderText = "QUEUE",
                FillWeight = 7,
                MinimumWidth = 55
            });
            dgvBookReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ShelfRemarks",
                HeaderText = "SHELF / REMARKS",
                FillWeight = 18,
                MinimumWidth = 120
            });
        }

        private void WireEvents()
        {
            btnPeriodDaily.Click += (_, _) => ApplyPeriod("Daily");
            btnPeriodWeekly.Click += (_, _) => ApplyPeriod("Weekly");
            btnPeriodMonthly.Click += (_, _) => ApplyPeriod("Monthly");
            btnPeriodYearly.Click += (_, _) => ApplyPeriod("Yearly");

            dtpReferenceDate.ValueChanged += (_, _) => LoadReport(_activePeriod, dtpReferenceDate.Value);
            cmbSectionFilter.SelectedIndexChanged += (_, _) => LoadReport(_activePeriod, dtpReferenceDate.Value);
            btnGenerateReport.Click += (_, _) => LoadReport(_activePeriod, dtpReferenceDate.Value);

            btnExportReport.Click += (_, _) =>
            {
                MessageBox.Show(
                    this,
                    $"Placeholder: Book Holdings Statement [{_activePeriod}] ({dgvBookReport.Rows.Count} titles) will export to Excel (.xlsx) once BOOKLAT.Core is wired.",
                    "Export Report Statement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ActivityRecorded?.Invoke(this, $"Triggered placeholder export for {_activePeriod} book statement.");
            };
        }

        private void ApplyPeriod(string period)
        {
            _activePeriod = period;
            UpdatePeriodButtons();
            LoadReport(_activePeriod, dtpReferenceDate.Value);
        }

        private void UpdatePeriodButtons()
        {
            Color navy = Color.FromArgb(16, 35, 72);
            Button[] buttons = { btnPeriodDaily, btnPeriodWeekly, btnPeriodMonthly, btnPeriodYearly };
            string[] periods = { "Daily", "Weekly", "Monthly", "Yearly" };

            for (int i = 0; i < buttons.Length; i++)
            {
                bool active = string.Equals(_activePeriod, periods[i], StringComparison.OrdinalIgnoreCase);
                buttons[i].BackColor = active ? navy : Color.White;
                buttons[i].ForeColor = active ? Color.White : navy;
            }
        }

        private void LoadReport(string period, DateTime refDate)
        {
            string rangeText = period switch
            {
                "Weekly" => $"Week of {refDate.AddDays(-6):MMM dd} – {refDate:MMM dd, yyyy}",
                "Monthly" => $"{refDate:MMMM yyyy}",
                "Yearly" => $"Year {refDate:yyyy}",
                _ => $"{refDate:MMM dd, yyyy}"
            };

            string selectedSection = cmbSectionFilter.SelectedItem?.ToString() ?? "All Sections";
            var books = SampleUiData.GetCatalogBooks()
                .Where(b => selectedSection == "All Sections" ||
                             string.Equals(b.SectionName, selectedSection, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalTitles = books.Count;
            int totalCopies = books.Sum(b => b.TotalCopies);
            int availableCopies = books.Sum(b => b.AvailableCopies);
            int pendingReturnCopies = books.Sum(b => b.ReturnPendingCopies);
            int totalQueued = books.Sum(b => SampleUiData.GetQueueCount(b.Isbn));
            string topTitle = books
                .OrderByDescending(b => SampleUiData.GetQueueCount(b.Isbn) + (b.TotalCopies - b.AvailableCopies))
                .FirstOrDefault()?.Title ?? "—";

            lblCoverageRange.Text = $"Period: {rangeText} ({period})  ·  Section: {selectedSection}  ·  SampleUiData";

            dgvSummaryStrip.Rows.Clear();
            dgvSummaryStrip.Rows.Add(
                totalTitles,
                totalCopies,
                availableCopies,
                pendingReturnCopies,
                totalQueued,
                topTitle);

            dgvBookReport.Rows.Clear();
            foreach (BookDisplayItem book in books)
            {
                string availability = SampleUiData.GetEffectiveAvailability(book);
                int queueCount = SampleUiData.GetQueueCount(book.Isbn);

                int rowIndex = dgvBookReport.Rows.Add(
                    book.Isbn,
                    book.Title,
                    book.Author,
                    book.SectionName,
                    SampleUiData.GetCopiesRatioText(book),
                    availability,
                    queueCount,
                    book.ShelfOrRemarks);

                if (string.Equals(availability, "Unavailable", StringComparison.OrdinalIgnoreCase))
                {
                    dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                    dgvBookReport.Rows[rowIndex].Cells["Availability"].Style.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
                }
            }
        }
    }
}