#nullable disable
using System;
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
            pnlReportSummaryCard = new Panel();
            lblSummaryHeader = new Label();
            btnHoldingsReport = new Button();
            btnCirculationReport = new Button();
            btnOverdueReport = new Button();
            btnPopularReport = new Button();
            pnlAuditLogCard = new Panel();
            lblAuditHeader = new Label();
            lblAuditPlaceholder = new Label();

            pnlReportSummaryCard.SuspendLayout();
            pnlAuditLogCard.SuspendLayout();
            SuspendLayout();

            Color navy = Color.FromArgb(16, 35, 72);
            Color capColor = Color.FromArgb(95, 108, 128);

            //
            // pnlReportSummaryCard
            //
            pnlReportSummaryCard.BackColor = Color.White;
            pnlReportSummaryCard.Controls.Add(btnPopularReport);
            pnlReportSummaryCard.Controls.Add(btnOverdueReport);
            pnlReportSummaryCard.Controls.Add(btnCirculationReport);
            pnlReportSummaryCard.Controls.Add(btnHoldingsReport);
            pnlReportSummaryCard.Controls.Add(lblSummaryHeader);
            pnlReportSummaryCard.Location = new Point(36, 20);
            pnlReportSummaryCard.Size = new Size(340, 266);

            lblSummaryHeader.AutoSize = true;
            lblSummaryHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblSummaryHeader.ForeColor = navy;
            lblSummaryHeader.Location = new Point(20, 20);
            lblSummaryHeader.Text = "Reports";

            btnHoldingsReport.BackColor = Color.White;
            btnHoldingsReport.Cursor = Cursors.Hand;
            btnHoldingsReport.FlatAppearance.BorderColor = navy;
            btnHoldingsReport.FlatAppearance.BorderSize = 1;
            btnHoldingsReport.FlatStyle = FlatStyle.Flat;
            btnHoldingsReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHoldingsReport.ForeColor = navy;
            btnHoldingsReport.Location = new Point(20, 56);
            btnHoldingsReport.Size = new Size(300, 40);
            btnHoldingsReport.Text = "Total holdings";
            btnHoldingsReport.UseVisualStyleBackColor = false;

            btnCirculationReport.BackColor = Color.White;
            btnCirculationReport.Cursor = Cursors.Hand;
            btnCirculationReport.FlatAppearance.BorderColor = navy;
            btnCirculationReport.FlatAppearance.BorderSize = 1;
            btnCirculationReport.FlatStyle = FlatStyle.Flat;
            btnCirculationReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCirculationReport.ForeColor = navy;
            btnCirculationReport.Location = new Point(20, 106);
            btnCirculationReport.Size = new Size(300, 40);
            btnCirculationReport.Text = "Borrowed vs available";
            btnCirculationReport.UseVisualStyleBackColor = false;

            btnOverdueReport.BackColor = Color.White;
            btnOverdueReport.Cursor = Cursors.Hand;
            btnOverdueReport.FlatAppearance.BorderColor = navy;
            btnOverdueReport.FlatAppearance.BorderSize = 1;
            btnOverdueReport.FlatStyle = FlatStyle.Flat;
            btnOverdueReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOverdueReport.ForeColor = navy;
            btnOverdueReport.Location = new Point(20, 156);
            btnOverdueReport.Size = new Size(300, 40);
            btnOverdueReport.Text = "Overdue books";
            btnOverdueReport.UseVisualStyleBackColor = false;

            btnPopularReport.BackColor = Color.White;
            btnPopularReport.Cursor = Cursors.Hand;
            btnPopularReport.FlatAppearance.BorderColor = navy;
            btnPopularReport.FlatAppearance.BorderSize = 1;
            btnPopularReport.FlatStyle = FlatStyle.Flat;
            btnPopularReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPopularReport.ForeColor = navy;
            btnPopularReport.Location = new Point(20, 206);
            btnPopularReport.Size = new Size(300, 40);
            btnPopularReport.Text = "Most borrowed";
            btnPopularReport.UseVisualStyleBackColor = false;

            //
            // pnlAuditLogCard
            //
            pnlAuditLogCard.BackColor = Color.White;
            pnlAuditLogCard.Controls.Add(lblAuditPlaceholder);
            pnlAuditLogCard.Controls.Add(lblAuditHeader);
            pnlAuditLogCard.Location = new Point(396, 20);
            pnlAuditLogCard.Size = new Size(612, 420);

            lblAuditHeader.AutoSize = true;
            lblAuditHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAuditHeader.ForeColor = navy;
            lblAuditHeader.Location = new Point(22, 20);
            lblAuditHeader.Text = "Activity & audit log";

            lblAuditPlaceholder.AutoSize = true;
            lblAuditPlaceholder.Font = new Font("Segoe UI", 8.75F);
            lblAuditPlaceholder.ForeColor = capColor;
            lblAuditPlaceholder.Location = new Point(22, 58);
            lblAuditPlaceholder.Text = "[ Full activity log & report preview table placeholder ]";

            //
            // ucManageReports
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlAuditLogCard);
            Controls.Add(pnlReportSummaryCard);
            Name = "ucManageReports";
            Size = new Size(1048, 520);

            pnlReportSummaryCard.ResumeLayout(false);
            pnlReportSummaryCard.PerformLayout();
            pnlAuditLogCard.ResumeLayout(false);
            pnlAuditLogCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlReportSummaryCard;
        private Label lblSummaryHeader;
        private Button btnHoldingsReport;
        private Button btnCirculationReport;
        private Button btnOverdueReport;
        private Button btnPopularReport;
        private Panel pnlAuditLogCard;
        private Label lblAuditHeader;
        private Label lblAuditPlaceholder;
    }
}