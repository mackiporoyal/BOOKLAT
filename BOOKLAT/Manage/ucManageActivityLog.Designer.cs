#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageActivitylog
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpRoot = new TableLayoutPanel();
            pnlFilterRow = new TableLayoutPanel();
            pnlLeftControls = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClearSearch = new Button();
            btnExportCsv = new Button();
            pnlSwitchHost = new Panel();
            pnlGridCard = new Panel();
            dgvActivityLog = new DataGridView();
            colTimestamp = new DataGridViewTextBoxColumn();
            colStream = new DataGridViewTextBoxColumn();
            colActor = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            lblSummary = new Label();
            tlpRoot.SuspendLayout();
            pnlFilterRow.SuspendLayout();
            pnlLeftControls.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivityLog).BeginInit();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlFilterRow, 0, 0);
            tlpRoot.Controls.Add(pnlGridCard, 0, 1);
            tlpRoot.Controls.Add(lblSummary, 0, 2);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(32, 16);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.Size = new Size(984, 680);
            tlpRoot.TabIndex = 0;
            // 
            // pnlFilterRow
            // 
            pnlFilterRow.AutoSize = true;
            pnlFilterRow.BackColor = Color.Transparent;
            pnlFilterRow.ColumnCount = 2;
            pnlFilterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFilterRow.ColumnStyles.Add(new ColumnStyle());
            pnlFilterRow.Controls.Add(pnlLeftControls, 0, 0);
            pnlFilterRow.Controls.Add(pnlSwitchHost, 1, 0);
            pnlFilterRow.Dock = DockStyle.Top;
            pnlFilterRow.Location = new Point(0, 0);
            pnlFilterRow.Margin = new Padding(0, 0, 0, 12);
            pnlFilterRow.Name = "pnlFilterRow";
            pnlFilterRow.RowCount = 1;
            pnlFilterRow.RowStyles.Add(new RowStyle());
            pnlFilterRow.Size = new Size(984, 46);
            pnlFilterRow.TabIndex = 0;
            // 
            // pnlLeftControls
            // 
            pnlLeftControls.AutoSize = true;
            pnlLeftControls.BackColor = Color.Transparent;
            pnlLeftControls.Controls.Add(txtSearch);
            pnlLeftControls.Controls.Add(btnSearch);
            pnlLeftControls.Controls.Add(btnClearSearch);
            pnlLeftControls.Controls.Add(btnExportCsv);
            pnlLeftControls.Dock = DockStyle.Fill;
            pnlLeftControls.Location = new Point(0, 0);
            pnlLeftControls.Margin = new Padding(0);
            pnlLeftControls.Name = "pnlLeftControls";
            pnlLeftControls.Size = new Size(630, 46);
            pnlLeftControls.TabIndex = 0;
            pnlLeftControls.WrapContents = false;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.ForeColor = Color.FromArgb(16, 35, 72);
            txtSearch.Location = new Point(0, 7);
            txtSearch.Margin = new Padding(0, 7, 8, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search borrower, staff, ISBN, action...";
            txtSearch.Size = new Size(210, 24);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(16, 35, 72);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(218, 2);
            btnSearch.Margin = new Padding(0, 2, 8, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(92, 42);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnClearSearch
            // 
            btnClearSearch.BackColor = Color.White;
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.FlatAppearance.BorderColor = Color.FromArgb(190, 184, 174);
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnClearSearch.ForeColor = Color.FromArgb(95, 108, 128);
            btnClearSearch.Location = new Point(318, 2);
            btnClearSearch.Margin = new Padding(0, 2, 8, 2);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(70, 42);
            btnClearSearch.TabIndex = 2;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;
            // 
            // btnExportCsv
            // 
            btnExportCsv.BackColor = Color.White;
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnExportCsv.ForeColor = Color.FromArgb(16, 35, 72);
            btnExportCsv.Location = new Point(396, 2);
            btnExportCsv.Margin = new Padding(0, 2, 0, 2);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(106, 42);
            btnExportCsv.TabIndex = 3;
            btnExportCsv.Text = "Export CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            // 
            // pnlSwitchHost
            // 
            pnlSwitchHost.Anchor = AnchorStyles.Right;
            pnlSwitchHost.BackColor = Color.Transparent;
            pnlSwitchHost.Location = new Point(642, 2);
            pnlSwitchHost.Margin = new Padding(12, 2, 0, 2);
            pnlSwitchHost.Name = "pnlSwitchHost";
            pnlSwitchHost.Size = new Size(342, 42);
            pnlSwitchHost.TabIndex = 1;
            // 
            // pnlGridCard
            // 
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.BorderStyle = BorderStyle.FixedSingle;
            pnlGridCard.Controls.Add(dgvActivityLog);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Location = new Point(0, 58);
            pnlGridCard.Margin = new Padding(0);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(12);
            pnlGridCard.Size = new Size(984, 599);
            pnlGridCard.TabIndex = 1;
            // 
            // dgvActivityLog
            // 
            dgvActivityLog.AllowUserToAddRows = false;
            dgvActivityLog.AllowUserToDeleteRows = false;
            dgvActivityLog.AllowUserToResizeRows = false;
            dgvActivityLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivityLog.BackgroundColor = Color.White;
            dgvActivityLog.BorderStyle = BorderStyle.None;
            dgvActivityLog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 241, 232);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(95, 108, 128);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvActivityLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvActivityLog.ColumnHeadersHeight = 36;
            dgvActivityLog.Columns.AddRange(new DataGridViewColumn[] { colTimestamp, colStream, colActor, colAction, colDetails });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.25F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(16, 35, 72);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(224, 234, 248);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(16, 35, 72);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvActivityLog.DefaultCellStyle = dataGridViewCellStyle2;
            dgvActivityLog.Dock = DockStyle.Fill;
            dgvActivityLog.EnableHeadersVisualStyles = false;
            dgvActivityLog.GridColor = Color.FromArgb(232, 226, 214);
            dgvActivityLog.Location = new Point(12, 12);
            dgvActivityLog.MultiSelect = false;
            dgvActivityLog.Name = "dgvActivityLog";
            dgvActivityLog.ReadOnly = true;
            dgvActivityLog.RowHeadersVisible = false;
            dgvActivityLog.RowTemplate.Height = 40;
            dgvActivityLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivityLog.Size = new Size(958, 573);
            dgvActivityLog.TabIndex = 0;
            // 
            // colTimestamp
            // 
            colTimestamp.FillWeight = 18F;
            colTimestamp.HeaderText = "Timestamp";
            colTimestamp.Name = "colTimestamp";
            colTimestamp.ReadOnly = true;
            // 
            // colStream
            // 
            colStream.FillWeight = 13F;
            colStream.HeaderText = "Log Type";
            colStream.Name = "colStream";
            colStream.ReadOnly = true;
            // 
            // colActor
            // 
            colActor.FillWeight = 17F;
            colActor.HeaderText = "Actor";
            colActor.Name = "colActor";
            colActor.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.FillWeight = 17F;
            colAction.HeaderText = "Action";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // colDetails
            // 
            colDetails.FillWeight = 35F;
            colDetails.HeaderText = "Details";
            colDetails.Name = "colDetails";
            colDetails.ReadOnly = true;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 8.75F);
            lblSummary.ForeColor = Color.FromArgb(95, 108, 128);
            lblSummary.Location = new Point(2, 665);
            lblSummary.Margin = new Padding(2, 8, 0, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(143, 15);
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Showing 0 of 0 log entries";
            // 
            // ucManageActivitylog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(tlpRoot);
            Name = "ucManageActivitylog";
            Padding = new Padding(32, 16, 32, 24);
            Size = new Size(1048, 720);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            pnlFilterRow.ResumeLayout(false);
            pnlFilterRow.PerformLayout();
            pnlLeftControls.ResumeLayout(false);
            pnlLeftControls.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvActivityLog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private TableLayoutPanel pnlFilterRow;
        private FlowLayoutPanel pnlLeftControls;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Panel pnlSwitchHost;
        private System.Windows.Forms.Panel pnlGridCard;
        private DataGridView dgvActivityLog;
        private DataGridViewTextBoxColumn colTimestamp;
        private DataGridViewTextBoxColumn colStream;
        private DataGridViewTextBoxColumn colActor;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colDetails;
        private System.Windows.Forms.Label lblSummary;
    }
}