#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    partial class ucBrowse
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSectionKicker = new Label();
            lblBrowseTitle = new Label();
            lblResultsCount = new Label();
            pnlFilterBar = new Panel();
            btnResetFilters = new Button();
            btnUnifiedFilter = new Button();
            btnSearchCatalog = new Button();
            pnlSearchBox = new Panel();
            txtSearchCatalog = new TextBox();
            pnlCatalog = new Panel();
            pnlBorrowRules = new Panel();
            pnlBorrowAccent = new Panel();
            lblBorrowRulesTag = new Label();
            lblBorrowRulesText = new Label();
            pnlFilterBar.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlBorrowRules.SuspendLayout();
            SuspendLayout();
            // 
            // lblSectionKicker
            // 
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Font = new Font("Segoe UI", 8.5F);
            lblSectionKicker.ForeColor = Color.FromArgb(95, 108, 128);
            lblSectionKicker.Location = new Point(28, 22);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.Size = new Size(145, 15);
            lblSectionKicker.TabIndex = 4;
            lblSectionKicker.Text = "Catalog & Archive Directory";
            // 
            // lblBrowseTitle
            // 
            lblBrowseTitle.AutoSize = true;
            lblBrowseTitle.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblBrowseTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblBrowseTitle.Location = new Point(26, 40);
            lblBrowseTitle.Name = "lblBrowseTitle";
            lblBrowseTitle.Size = new Size(233, 32);
            lblBrowseTitle.TabIndex = 3;
            lblBrowseTitle.Text = "Browse catalog";
            // 
            // lblResultsCount
            // 
            lblResultsCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblResultsCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblResultsCount.ForeColor = Color.FromArgb(95, 108, 128);
            lblResultsCount.Location = new Point(848, 54);
            lblResultsCount.Name = "lblResultsCount";
            lblResultsCount.Size = new Size(180, 20);
            lblResultsCount.TabIndex = 2;
            lblResultsCount.Text = "0 titles";
            lblResultsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterBar.BackColor = Color.FromArgb(255, 253, 249);
            pnlFilterBar.Controls.Add(btnSearchCatalog);
            pnlFilterBar.Controls.Add(btnUnifiedFilter);
            pnlFilterBar.Controls.Add(btnResetFilters);
            pnlFilterBar.Controls.Add(pnlSearchBox);
            pnlFilterBar.Location = new Point(28, 94);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1000, 62);
            pnlFilterBar.TabIndex = 1;
            pnlFilterBar.Paint += WarmBorder_Paint;
            // 
            // pnlSearchBox  (stretches with the window; sits LEFT of the buttons)
            // 
            pnlSearchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBox.BackColor = Color.FromArgb(255, 253, 249);
            pnlSearchBox.Controls.Add(txtSearchCatalog);
            pnlSearchBox.Location = new Point(16, 12);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(584, 38);
            pnlSearchBox.TabIndex = 3;
            pnlSearchBox.Paint += NavyBorder_Paint;
            // 
            // txtSearchCatalog
            // 
            txtSearchCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchCatalog.BackColor = Color.FromArgb(255, 253, 249);
            txtSearchCatalog.BorderStyle = BorderStyle.None;
            txtSearchCatalog.Font = new Font("Segoe UI", 9.5F);
            txtSearchCatalog.ForeColor = Color.FromArgb(16, 35, 72);
            txtSearchCatalog.Location = new Point(12, 10);
            txtSearchCatalog.Name = "txtSearchCatalog";
            txtSearchCatalog.PlaceholderText = "Search by title, author, or call number";
            txtSearchCatalog.Size = new Size(560, 17);
            txtSearchCatalog.TabIndex = 0;
            txtSearchCatalog.TextChanged += FilterControls_Changed;
            // 
            // btnSearchCatalog  (RIGHT of the search box)
            // 
            btnSearchCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearchCatalog.BackColor = Color.FromArgb(16, 35, 72);
            btnSearchCatalog.FlatAppearance.BorderSize = 0;
            btnSearchCatalog.FlatStyle = FlatStyle.Flat;
            btnSearchCatalog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearchCatalog.ForeColor = Color.White;
            btnSearchCatalog.Cursor = Cursors.Hand;
            btnSearchCatalog.Location = new Point(610, 12);
            btnSearchCatalog.Name = "btnSearchCatalog";
            btnSearchCatalog.Size = new Size(92, 38);
            btnSearchCatalog.TabIndex = 4;
            btnSearchCatalog.Text = "Search";
            btnSearchCatalog.UseVisualStyleBackColor = false;
            // 
            // btnUnifiedFilter
            // 
            btnUnifiedFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUnifiedFilter.BackColor = Color.FromArgb(245, 247, 252);
            btnUnifiedFilter.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnUnifiedFilter.FlatAppearance.BorderSize = 1;
            btnUnifiedFilter.FlatStyle = FlatStyle.Flat;
            btnUnifiedFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUnifiedFilter.ForeColor = Color.FromArgb(16, 35, 72);
            btnUnifiedFilter.Cursor = Cursors.Hand;
            btnUnifiedFilter.Location = new Point(718, 12);
            btnUnifiedFilter.Name = "btnUnifiedFilter";
            btnUnifiedFilter.Size = new Size(140, 38);
            btnUnifiedFilter.TabIndex = 2;
            btnUnifiedFilter.Text = "Filters ▾";
            btnUnifiedFilter.UseVisualStyleBackColor = false;
            // 
            // btnResetFilters
            // 
            btnResetFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetFilters.BackColor = Color.FromArgb(245, 184, 0);
            btnResetFilters.FlatAppearance.BorderSize = 0;
            btnResetFilters.FlatStyle = FlatStyle.Flat;
            btnResetFilters.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetFilters.ForeColor = Color.FromArgb(16, 35, 72);
            btnResetFilters.Location = new Point(868, 12);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(116, 38);
            btnResetFilters.TabIndex = 0;
            btnResetFilters.Text = "Reset";
            btnResetFilters.UseVisualStyleBackColor = false;
            btnResetFilters.Click += btnResetFilters_Click;
            // 
            // pnlCatalog  (replaces flpCatalogGrid; the code adds the shelf rows to it)
            // 
            pnlCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCatalog.AutoScroll = true;
            pnlCatalog.BackColor = Color.FromArgb(250, 246, 238);
            pnlCatalog.Location = new Point(28, 172);
            pnlCatalog.Name = "pnlCatalog";
            pnlCatalog.Size = new Size(1000, 506);
            pnlCatalog.TabIndex = 0;
            // 
            // pnlBorrowRules
            // 
            pnlBorrowRules.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBorrowRules.BackColor = Color.White;
            pnlBorrowRules.Controls.Add(lblBorrowRulesText);
            pnlBorrowRules.Controls.Add(lblBorrowRulesTag);
            pnlBorrowRules.Controls.Add(pnlBorrowAccent);
            pnlBorrowRules.Location = new Point(28, 690);
            pnlBorrowRules.Name = "pnlBorrowRules";
            pnlBorrowRules.Size = new Size(1000, 46);
            pnlBorrowRules.TabIndex = 5;
            // 
            // pnlBorrowAccent
            // 
            pnlBorrowAccent.BackColor = Color.FromArgb(245, 184, 0);
            pnlBorrowAccent.Dock = DockStyle.Left;
            pnlBorrowAccent.Name = "pnlBorrowAccent";
            pnlBorrowAccent.Size = new Size(5, 46);
            pnlBorrowAccent.TabIndex = 2;
            // 
            // lblBorrowRulesTag
            // 
            lblBorrowRulesTag.AutoSize = true;
            lblBorrowRulesTag.BackColor = Color.FromArgb(245, 184, 0);
            lblBorrowRulesTag.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBorrowRulesTag.ForeColor = Color.FromArgb(16, 35, 72);
            lblBorrowRulesTag.Location = new Point(16, 10);
            lblBorrowRulesTag.Name = "lblBorrowRulesTag";
            lblBorrowRulesTag.Padding = new Padding(8, 4, 8, 4);
            lblBorrowRulesTag.Size = new Size(110, 26);
            lblBorrowRulesTag.TabIndex = 1;
            lblBorrowRulesTag.Text = "BORROW RULES";
            // 
            // lblBorrowRulesText
            // 
            lblBorrowRulesText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBorrowRulesText.AutoEllipsis = true;
            lblBorrowRulesText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBorrowRulesText.ForeColor = Color.FromArgb(30, 41, 59);
            lblBorrowRulesText.Location = new Point(138, 13);
            lblBorrowRulesText.Name = "lblBorrowRulesText";
            lblBorrowRulesText.Size = new Size(846, 22);
            lblBorrowRulesText.TabIndex = 0;
            lblBorrowRulesText.Text = "Circulation = 5-day limit  •  Filipiniana = 3-day limit  •  Teacher accounts = No time limit  •  1 copy left queues (12-hr pickup)";
            // 
            // ucBrowse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlBorrowRules);
            Controls.Add(pnlCatalog);
            Controls.Add(pnlFilterBar);
            Controls.Add(lblResultsCount);
            Controls.Add(lblBrowseTitle);
            Controls.Add(lblSectionKicker);
            ForeColor = Color.FromArgb(16, 35, 72);
            Name = "ucBrowse";
            Size = new Size(1056, 750);
            Load += ucBrowse_Load;
            pnlFilterBar.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlBorrowRules.ResumeLayout(false);
            pnlBorrowRules.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void NavyBorder_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Control c)
            {
                using Pen pen = new Pen(Color.FromArgb(16, 35, 72), 1.5F);
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
            }
        }

        private void WarmBorder_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Control c)
            {
                using Pen pen = new Pen(Color.FromArgb(224, 219, 208), 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
            }
        }

        #endregion

        private Label lblSectionKicker;
        private Label lblBrowseTitle;
        private Label lblResultsCount;
        private Panel pnlFilterBar;
        private Panel pnlSearchBox;
        private TextBox txtSearchCatalog;
        private Button btnSearchCatalog;
        private Button btnUnifiedFilter;
        private Button btnResetFilters;
        private Panel pnlCatalog;
        private Panel pnlBorrowRules;
        private Panel pnlBorrowAccent;
        private Label lblBorrowRulesTag;
        private Label lblBorrowRulesText;
    }
}