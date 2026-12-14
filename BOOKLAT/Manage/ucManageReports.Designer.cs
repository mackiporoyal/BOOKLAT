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
            lblRangeStart = new Label();
            dtpRangeStart = new DateTimePicker();
            lblRangeEnd = new Label();
            dtpRangeEnd = new DateTimePicker();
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
            pnlTopBar.Controls.Add(lblRangeStart);
            pnlTopBar.Controls.Add(dtpRangeStart);
            pnlTopBar.Controls.Add(lblRangeEnd);
            pnlTopBar.Controls.Add(dtpRangeEnd);
            pnlTopBar.Controls.Add(cmbSectionFilter);
            pnlTopBar.Dock = DockStyle.Fill;
            pnlTopBar.Margin = new Padding(0, 0, 0, 10);
            pnlTopBar.Name = "pnlTopBar";

            lblRangeStart.AutoSize = true;
            lblRangeStart.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRangeStart.Location = new Point(12, 14);
            lblRangeStart.Name = "lblRangeStart";
            lblRangeStart.Text = "From:";

            dtpRangeStart.Font = new Font("Segoe UI", 8.5F);
            dtpRangeStart.Format = DateTimePickerFormat.Short;
            dtpRangeStart.Location = new Point(55, 9);
            dtpRangeStart.Name = "dtpRangeStart";
            dtpRangeStart.Size = new Size(112, 25);

            lblRangeEnd.AutoSize = true;
            lblRangeEnd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRangeEnd.Location = new Point(176, 14);
            lblRangeEnd.Name = "lblRangeEnd";
            lblRangeEnd.Text = "To:";

            dtpRangeEnd.Font = new Font("Segoe UI", 8.5F);
            dtpRangeEnd.Format = DateTimePickerFormat.Short;
            dtpRangeEnd.Location = new Point(205, 9);
            dtpRangeEnd.Name = "dtpRangeEnd";
            dtpRangeEnd.Size = new Size(112, 25);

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
            cmbSectionFilter.Location = new Point(330, 9);
            cmbSectionFilter.Name = "cmbSectionFilter";
            cmbSectionFilter.SelectedIndex = 0;
            cmbSectionFilter.Size = new Size(134, 25);

            btnGenerateReport.BackColor = navy;
            btnGenerateReport.Cursor = Cursors.Hand;
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(474, 8);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(122, 28);
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;

            btnExportReport.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnExportReport.BackColor = gold;
            btnExportReport.Cursor = Cursors.Hand;
            btnExportReport.FlatAppearance.BorderSize = 0;
            btnExportReport.FlatStyle = FlatStyle.Flat;
            btnExportReport.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnExportReport.ForeColor = navy;
            btnExportReport.Location = new Point(606, 8);
            btnExportReport.Name = "btnExportReport";
            btnExportReport.Size = new Size(142, 28);
            btnExportReport.Text = "Export Full CSV";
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
            lblStatementHeader.UseMnemonic = false;

            lblCoverageRange.AutoSize = true;
            lblCoverageRange.Font = new Font("Segoe UI", 8.25F);
            lblCoverageRange.ForeColor = capColor;
            lblCoverageRange.Location = new Point(0, 24);
            lblCoverageRange.Name = "lblCoverageRange";
            lblCoverageRange.Text = "Period: Daily  ·  Loading live database data";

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
            lblBookRosterHeader.Text = "Catalog holdings and circulation for the selected period";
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
        private Label lblRangeStart;
        private DateTimePicker dtpRangeStart;
        private Label lblRangeEnd;
        private DateTimePicker dtpRangeEnd;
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