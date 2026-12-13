#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageActivityLog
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
            pnlCard = new Panel();
            lblHeader = new Label();
            lblSubtitle = new Label();
            pnlScopeStrip = new Panel();
            btnBorrowerLog = new Button();
            btnStaffLog = new Button();
            pnlFilters = new Panel();
            lblSearchCaption = new Label();
            txtSearch = new TextBox();
            lblActionCaption = new Label();
            cboActionFilter = new ComboBox();
            lblSummary = new Label();
            dgvLog = new DataGridView();

            pnlCard.SuspendLayout();
            pnlScopeStrip.SuspendLayout();
            pnlFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();

            //
            // pnlCard
            //
            pnlCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(dgvLog);
            pnlCard.Controls.Add(lblSummary);
            pnlCard.Controls.Add(pnlFilters);
            pnlCard.Controls.Add(pnlScopeStrip);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblHeader);
            pnlCard.Location = new Point(36, 16);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(988, 616);
            pnlCard.TabIndex = 0;

            //
            // lblHeader
            //
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(16, 35, 72);
            lblHeader.Location = new Point(22, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Activity log";

            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(95, 108, 128);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Audit trail for borrower borrow/return requests and staff catalog or account actions.";

            //
            // pnlScopeStrip
            //
            pnlScopeStrip.BackColor = Color.FromArgb(247, 244, 237);
            pnlScopeStrip.Controls.Add(btnStaffLog);
            pnlScopeStrip.Controls.Add(btnBorrowerLog);
            pnlScopeStrip.Location = new Point(22, 70);
            pnlScopeStrip.Name = "pnlScopeStrip";
            pnlScopeStrip.Size = new Size(340, 38);
            pnlScopeStrip.TabIndex = 2;

            //
            // btnBorrowerLog
            //
            btnBorrowerLog.BackColor = Color.FromArgb(16, 35, 72);
            btnBorrowerLog.Cursor = Cursors.Hand;
            btnBorrowerLog.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnBorrowerLog.FlatAppearance.BorderSize = 1;
            btnBorrowerLog.FlatStyle = FlatStyle.Flat;
            btnBorrowerLog.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnBorrowerLog.ForeColor = Color.White;
            btnBorrowerLog.Location = new Point(4, 4);
            btnBorrowerLog.Name = "btnBorrowerLog";
            btnBorrowerLog.Size = new Size(162, 30);
            btnBorrowerLog.TabIndex = 0;
            btnBorrowerLog.Text = "Borrower Activity Log";
            btnBorrowerLog.UseMnemonic = false;
            btnBorrowerLog.UseVisualStyleBackColor = false;

            //
            // btnStaffLog
            //
            btnStaffLog.BackColor = Color.White;
            btnStaffLog.Cursor = Cursors.Hand;
            btnStaffLog.FlatAppearance.BorderColor = Color.FromArgb(215, 210, 198);
            btnStaffLog.FlatAppearance.BorderSize = 1;
            btnStaffLog.FlatStyle = FlatStyle.Flat;
            btnStaffLog.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnStaffLog.ForeColor = Color.FromArgb(16, 35, 72);
            btnStaffLog.Location = new Point(172, 4);
            btnStaffLog.Name = "btnStaffLog";
            btnStaffLog.Size = new Size(164, 30);
            btnStaffLog.TabIndex = 1;
            btnStaffLog.Text = "Staff Activity Log";
            btnStaffLog.UseMnemonic = false;
            btnStaffLog.UseVisualStyleBackColor = false;

            //
            // pnlFilters
            //
            pnlFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilters.BackColor = Color.Transparent;
            pnlFilters.Controls.Add(cboActionFilter);
            pnlFilters.Controls.Add(lblActionCaption);
            pnlFilters.Controls.Add(txtSearch);
            pnlFilters.Controls.Add(lblSearchCaption);
            pnlFilters.Location = new Point(22, 118);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(944, 52);
            pnlFilters.TabIndex = 3;

            //
            // lblSearchCaption
            //
            lblSearchCaption.AutoSize = true;
            lblSearchCaption.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblSearchCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblSearchCaption.Location = new Point(0, 2);
            lblSearchCaption.Name = "lblSearchCaption";
            lblSearchCaption.TabIndex = 0;
            lblSearchCaption.Text = "SEARCH LOG";

            //
            // txtSearch
            //
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.ForeColor = Color.FromArgb(16, 35, 72);
            txtSearch.Location = new Point(0, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Filter by activity ID, request #, borrower, staff, or details...";
            txtSearch.Size = new Size(654, 25);
            txtSearch.TabIndex = 1;

            //
            // lblActionCaption
            //
            lblActionCaption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActionCaption.AutoSize = true;
            lblActionCaption.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblActionCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblActionCaption.Location = new Point(668, 2);
            lblActionCaption.Name = "lblActionCaption";
            lblActionCaption.TabIndex = 2;
            lblActionCaption.Text = "ACTION TYPE";

            //
            // cboActionFilter
            //
            cboActionFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboActionFilter.BackColor = Color.White;
            cboActionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboActionFilter.FlatStyle = FlatStyle.Flat;
            cboActionFilter.Font = new Font("Segoe UI", 9F);
            cboActionFilter.ForeColor = Color.FromArgb(16, 35, 72);
            cboActionFilter.FormattingEnabled = true;
            cboActionFilter.Location = new Point(668, 20);
            cboActionFilter.Name = "cboActionFilter";
            cboActionFilter.Size = new Size(276, 25);
            cboActionFilter.TabIndex = 3;

            //
            // lblSummary
            //
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(95, 108, 128);
            lblSummary.Location = new Point(22, 178);
            lblSummary.Name = "lblSummary";
            lblSummary.TabIndex = 4;
            lblSummary.Text = "Showing 6 entries";

            //
            // dgvLog
            //
            dgvLog.AllowUserToAddRows = false;
            dgvLog.AllowUserToDeleteRows = false;
            dgvLog.AllowUserToResizeColumns = false;
            dgvLog.AllowUserToResizeRows = false;
            dgvLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLog.BackgroundColor = Color.White;
            dgvLog.BorderStyle = BorderStyle.FixedSingle;
            dgvLog.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvLog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvLog.ColumnHeadersHeight = 36;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLog.EnableHeadersVisualStyles = false;
            dgvLog.Font = new Font("Segoe UI", 8.75F);
            dgvLog.GridColor = Color.FromArgb(215, 210, 198);
            dgvLog.Location = new Point(22, 200);
            dgvLog.Margin = Padding.Empty;
            dgvLog.MultiSelect = false;
            dgvLog.Name = "dgvLog";
            dgvLog.ReadOnly = true;
            dgvLog.RowHeadersVisible = false;
            dgvLog.RowTemplate.Height = 38;
            dgvLog.ScrollBars = ScrollBars.Both;
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.Size = new Size(944, 396);
            dgvLog.TabIndex = 5;

            //
            // ucManageActivityLog
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlCard);
            Name = "ucManageActivityLog";
            Size = new Size(1060, 648);

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlScopeStrip.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            pnlFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblHeader;
        private Label lblSubtitle;
        private Panel pnlScopeStrip;
        private Button btnBorrowerLog;
        private Button btnStaffLog;
        private Panel pnlFilters;
        private Label lblSearchCaption;
        private TextBox txtSearch;
        private Label lblActionCaption;
        private ComboBox cboActionFilter;
        private Label lblSummary;
        private DataGridView dgvLog;
    }
}