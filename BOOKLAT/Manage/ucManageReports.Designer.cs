#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageReports
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            pnlTopBar = new Panel();
            btnPeriodDaily = new Button();
            btnPeriodWeekly = new Button();
            btnPeriodMonthly = new Button();
            btnPeriodYearly = new Button();
            dtpReferenceDate = new DateTimePicker();
            cmbSectionFilter = new ComboBox();
            btnGenerateReport = new Button();
            btnExportReport = new Button();
            pnlStatementCard = new Panel();
            pnlStatementAccent = new Panel();
            tlpStatementContent = new TableLayoutPanel();
            pnlStatementHeader = new Panel();
            lblStatementHeader = new Label();
            lblCoverageRange = new Label();
            dgvSummaryStrip = new DataGridView();
            lblBookRosterHeader = new Label();
            dgvBookReport = new DataGridView();

            tlpMain.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlStatementCard.SuspendLayout();
            tlpStatementContent.SuspendLayout();
            pnlStatementHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSummaryStrip).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBookReport).BeginInit();
            SuspendLayout();

            Color capColor = Color.FromArgb(95, 108, 128);
            Color navy = Color.FromArgb(16, 35, 72);
            Color gold = Color.FromArgb(245, 180, 0);
            Color cream = Color.FromArgb(250, 246, 238);

            //
            // tlpMain
            //
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlTopBar, 0, 0);
            tlpMain.Controls.Add(pnlStatementCard, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlTopBar
            //
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.BorderStyle = BorderStyle.FixedSingle;
            pnlTopBar.Controls.Add(btnExportReport);
            pnlTopBar.Controls.Add(btnGenerateReport);
            pnlTopBar.Controls.Add(cmbSectionFilter);
            pnlTopBar.Controls.Add(dtpReferenceDate);
            pnlTopBar.Controls.Add(btnPeriodYearly);
            pnlTopBar.Controls.Add(btnPeriodMonthly);
            pnlTopBar.Controls.Add(btnPeriodWeekly);
            pnlTopBar.Controls.Add(btnPeriodDaily);
            pnlTopBar.Dock = DockStyle.Fill;
            pnlTopBar.Margin = new Padding(0, 0, 0, 10);
            pnlTopBar.Name = "pnlTopBar";

            btnPeriodDaily.BackColor = navy;
            btnPeriodDaily.Cursor = Cursors.Hand;
            btnPeriodDaily.FlatAppearance.BorderColor = navy;
            btnPeriodDaily.FlatAppearance.BorderSize = 1;
            btnPeriodDaily.FlatStyle = FlatStyle.Flat;
            btnPeriodDaily.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPeriodDaily.ForeColor = Color.White;
            btnPeriodDaily.Location = new Point(12, 8);
            btnPeriodDaily.Name = "btnPeriodDaily";
            btnPeriodDaily.Size = new Size(64, 28);
            btnPeriodDaily.Text = "Daily";
            btnPeriodDaily.UseVisualStyleBackColor = false;

            btnPeriodWeekly.BackColor = Color.White;
            btnPeriodWeekly.Cursor = Cursors.Hand;
            btnPeriodWeekly.FlatAppearance.BorderColor = navy;
            btnPeriodWeekly.FlatAppearance.BorderSize = 1;
            btnPeriodWeekly.FlatStyle = FlatStyle.Flat;
            btnPeriodWeekly.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPeriodWeekly.ForeColor = navy;
            btnPeriodWeekly.Location = new Point(82, 8);
            btnPeriodWeekly.Name = "btnPeriodWeekly";
            btnPeriodWeekly.Size = new Size(74, 28);
            btnPeriodWeekly.Text = "Weekly";
            btnPeriodWeekly.UseVisualStyleBackColor = false;

            btnPeriodMonthly.BackColor = Color.White;
            btnPeriodMonthly.Cursor = Cursors.Hand;
            btnPeriodMonthly.FlatAppearance.BorderColor = navy;
            btnPeriodMonthly.FlatAppearance.BorderSize = 1;
            btnPeriodMonthly.FlatStyle = FlatStyle.Flat;
            btnPeriodMonthly.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPeriodMonthly.ForeColor = navy;
            btnPeriodMonthly.Location = new Point(162, 8);
            btnPeriodMonthly.Name = "btnPeriodMonthly";
            btnPeriodMonthly.Size = new Size(78, 28);
            btnPeriodMonthly.Text = "Monthly";
            btnPeriodMonthly.UseVisualStyleBackColor = false;

            btnPeriodYearly.BackColor = Color.White;
            btnPeriodYearly.Cursor = Cursors.Hand;
            btnPeriodYearly.FlatAppearance.BorderColor = navy;
            btnPeriodYearly.FlatAppearance.BorderSize = 1;
            btnPeriodYearly.FlatStyle = FlatStyle.Flat;
            btnPeriodYearly.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPeriodYearly.ForeColor = navy;
            btnPeriodYearly.Location = new Point(246, 8);
            btnPeriodYearly.Name = "btnPeriodYearly";
            btnPeriodYearly.Size = new Size(70, 28);
            btnPeriodYearly.Text = "Yearly";
            btnPeriodYearly.UseVisualStyleBackColor = false;

            dtpReferenceDate.Font = new Font("Segoe UI", 8.5F);
            dtpReferenceDate.Format = DateTimePickerFormat.Short;
            dtpReferenceDate.Location = new Point(324, 9);
            dtpReferenceDate.Name = "dtpReferenceDate";
            dtpReferenceDate.Size = new Size(112, 25);

            cmbSectionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSectionFilter.Font = new Font("Segoe UI", 8.5F);
            cmbSectionFilter.Items.AddRange(new object[]
            {
                "All Sections",
                "Filipiniana",
                "Circulation",
                "Reference",
                "Reserved"
            });
            cmbSectionFilter.Location = new Point(444, 9);
            cmbSectionFilter.Name = "cmbSectionFilter";
            cmbSectionFilter.SelectedIndex = 0;
            cmbSectionFilter.Size = new Size(134, 25);

            btnGenerateReport.BackColor = navy;
            btnGenerateReport.Cursor = Cursors.Hand;
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(586, 8);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(122, 28);
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;

            btnExportReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportReport.BackColor = gold;
            btnExportReport.Cursor = Cursors.Hand;
            btnExportReport.FlatAppearance.BorderSize = 0;
            btnExportReport.FlatStyle = FlatStyle.Flat;
            btnExportReport.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnExportReport.ForeColor = navy;
            btnExportReport.Location = new Point(802, 8);
            btnExportReport.Name = "btnExportReport";
            btnExportReport.Size = new Size(162, 28);
            btnExportReport.Text = "Export Statement (.xlsx)";
            btnExportReport.UseVisualStyleBackColor = false;

            //
            // pnlStatementCard
            //
            pnlStatementCard.BackColor = Color.White;
            pnlStatementCard.BorderStyle = BorderStyle.FixedSingle;
            pnlStatementCard.Controls.Add(tlpStatementContent);
            pnlStatementCard.Controls.Add(pnlStatementAccent);
            pnlStatementCard.Dock = DockStyle.Fill;
            pnlStatementCard.Margin = new Padding(0);
            pnlStatementCard.Name = "pnlStatementCard";

            pnlStatementAccent.BackColor = navy;
            pnlStatementAccent.Dock = DockStyle.Top;
            pnlStatementAccent.Height = 4;
            pnlStatementAccent.Name = "pnlStatementAccent";

            //
            // tlpStatementContent
            //
            tlpStatementContent.ColumnCount = 3;
            tlpStatementContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3F));
            tlpStatementContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94F));
            tlpStatementContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3F));
            tlpStatementContent.Controls.Add(pnlStatementHeader, 1, 0);
            tlpStatementContent.Controls.Add(dgvSummaryStrip, 1, 1);
            tlpStatementContent.Controls.Add(lblBookRosterHeader, 1, 2);
            tlpStatementContent.Controls.Add(dgvBookReport, 1, 3);
            tlpStatementContent.Dock = DockStyle.Fill;
            tlpStatementContent.Name = "tlpStatementContent";
            tlpStatementContent.Padding = new Padding(0, 12, 0, 16);
            tlpStatementContent.RowCount = 4;
            tlpStatementContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpStatementContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpStatementContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpStatementContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlStatementHeader
            //
            pnlStatementHeader.BackColor = Color.White;
            pnlStatementHeader.Controls.Add(lblCoverageRange);
            pnlStatementHeader.Controls.Add(lblStatementHeader);
            pnlStatementHeader.Dock = DockStyle.Fill;
            pnlStatementHeader.Margin = new Padding(0);
            pnlStatementHeader.Name = "pnlStatementHeader";

            lblStatementHeader.AutoSize = true;
            lblStatementHeader.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblStatementHeader.ForeColor = navy;
            lblStatementHeader.Location = new Point(0, 0);
            lblStatementHeader.Name = "lblStatementHeader";
            lblStatementHeader.Text = "Book holdings & circulation statement";

            lblCoverageRange.AutoSize = true;
            lblCoverageRange.Font = new Font("Segoe UI", 8.25F);
            lblCoverageRange.ForeColor = capColor;
            lblCoverageRange.Location = new Point(0, 24);
            lblCoverageRange.Name = "lblCoverageRange";
            lblCoverageRange.Text = "Period: Daily  ·  Placeholder Data";

            //
            // dgvSummaryStrip
            //
            dgvSummaryStrip.AllowUserToAddRows = false;
            dgvSummaryStrip.AllowUserToDeleteRows = false;
            dgvSummaryStrip.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSummaryStrip.BackgroundColor = Color.White;
            dgvSummaryStrip.BorderStyle = BorderStyle.FixedSingle;
            dgvSummaryStrip.ColumnHeadersHeight = 28;
            dgvSummaryStrip.Dock = DockStyle.Fill;
            dgvSummaryStrip.EnableHeadersVisualStyles = false;
            dgvSummaryStrip.Margin = new Padding(0, 2, 0, 4);
            dgvSummaryStrip.MultiSelect = false;
            dgvSummaryStrip.Name = "dgvSummaryStrip";
            dgvSummaryStrip.ReadOnly = true;
            dgvSummaryStrip.RowHeadersVisible = false;
            dgvSummaryStrip.RowTemplate.Height = 32;
            dgvSummaryStrip.ScrollBars = ScrollBars.None;
            dgvSummaryStrip.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvSummaryStrip.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvSummaryStrip.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSummaryStrip.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dgvSummaryStrip.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvSummaryStrip.DefaultCellStyle.ForeColor = navy;

            //
            // lblBookRosterHeader
            //
            lblBookRosterHeader.AutoSize = true;
            lblBookRosterHeader.Dock = DockStyle.Fill;
            lblBookRosterHeader.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblBookRosterHeader.ForeColor = navy;
            lblBookRosterHeader.Margin = new Padding(0, 4, 0, 2);
            lblBookRosterHeader.Name = "lblBookRosterHeader";
            lblBookRosterHeader.Text = "All books & bibliographic details (placeholder)";
            lblBookRosterHeader.TextAlign = ContentAlignment.BottomLeft;

            //
            // dgvBookReport
            //
            dgvBookReport.AllowUserToAddRows = false;
            dgvBookReport.AllowUserToDeleteRows = false;
            dgvBookReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookReport.BackgroundColor = Color.White;
            dgvBookReport.BorderStyle = BorderStyle.FixedSingle;
            dgvBookReport.ColumnHeadersHeight = 30;
            dgvBookReport.Dock = DockStyle.Fill;
            dgvBookReport.EnableHeadersVisualStyles = false;
            dgvBookReport.Margin = new Padding(0, 4, 0, 0);
            dgvBookReport.MultiSelect = false;
            dgvBookReport.Name = "dgvBookReport";
            dgvBookReport.ReadOnly = true;
            dgvBookReport.RowHeadersVisible = false;
            dgvBookReport.RowTemplate.Height = 30;
            dgvBookReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBookReport.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvBookReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBookReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dgvBookReport.DefaultCellStyle.Font = new Font("Segoe UI", 8.25F);
            dgvBookReport.DefaultCellStyle.ForeColor = navy;

            //
            // ucManageReports
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = cream;
            Controls.Add(tlpMain);
            Name = "ucManageReports";
            Padding = new Padding(32, 12, 32, 20);
            Size = new Size(1048, 700);

            tlpMain.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlStatementCard.ResumeLayout(false);
            tlpStatementContent.ResumeLayout(false);
            tlpStatementContent.PerformLayout();
            pnlStatementHeader.ResumeLayout(false);
            pnlStatementHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSummaryStrip).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBookReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlTopBar;
        private Button btnPeriodDaily;
        private Button btnPeriodWeekly;
        private Button btnPeriodMonthly;
        private Button btnPeriodYearly;
        private DateTimePicker dtpReferenceDate;
        private ComboBox cmbSectionFilter;
        private Button btnGenerateReport;
        private Button btnExportReport;
        private Panel pnlStatementCard;
        private Panel pnlStatementAccent;
        private TableLayoutPanel tlpStatementContent;
        private Panel pnlStatementHeader;
        private Label lblStatementHeader;
        private Label lblCoverageRange;
        private DataGridView dgvSummaryStrip;
        private Label lblBookRosterHeader;
        private DataGridView dgvBookReport;
    }
}