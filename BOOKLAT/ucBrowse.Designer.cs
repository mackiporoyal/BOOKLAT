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
            pnlFilterBar = new Panel();
            btnResetFilters = new Button();
            pnlSearchBox = new Panel();
            txtSearchCatalog = new TextBox();
            lblResultsCount = new Label();
            flpCatalogGrid = new FlowLayoutPanel();
            pnlFilterBar.SuspendLayout();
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
            // pnlFilterBar
            // 
            pnlFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterBar.BackColor = Color.FromArgb(255, 253, 249);
            pnlFilterBar.Controls.Add(btnResetFilters);
            pnlFilterBar.Controls.Add(pnlSearchBox);
            pnlFilterBar.Location = new Point(28, 94);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1000, 62);
            pnlFilterBar.TabIndex = 1;
            pnlFilterBar.Paint += WarmBorder_Paint;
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
            // pnlSearchBox
            // 
            pnlSearchBox.BackColor = Color.FromArgb(255, 253, 249);
            pnlSearchBox.Controls.Add(txtSearchCatalog);
            pnlSearchBox.Location = new Point(16, 12);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(440, 38);
            pnlSearchBox.TabIndex = 3;
            pnlSearchBox.Paint += NavyBorder_Paint;
            // 
            // txtSearchCatalog
            // 
            txtSearchCatalog.BackColor = Color.FromArgb(255, 253, 249);
            txtSearchCatalog.BorderStyle = BorderStyle.None;
            txtSearchCatalog.Font = new Font("Segoe UI", 9.5F);
            txtSearchCatalog.ForeColor = Color.FromArgb(16, 35, 72);
            txtSearchCatalog.Location = new Point(12, 10);
            txtSearchCatalog.Name = "txtSearchCatalog";
            txtSearchCatalog.PlaceholderText = "Search by title, author, or call number";
            txtSearchCatalog.Size = new Size(416, 17);
            txtSearchCatalog.TabIndex = 0;
            txtSearchCatalog.TextChanged += FilterControls_Changed;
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
            // flpCatalogGrid
            // 
            flpCatalogGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpCatalogGrid.AutoScroll = true;
            flpCatalogGrid.BackColor = Color.FromArgb(250, 246, 238);
            flpCatalogGrid.FlowDirection = FlowDirection.TopDown;
            flpCatalogGrid.Location = new Point(28, 172);
            flpCatalogGrid.Name = "flpCatalogGrid";
            flpCatalogGrid.Size = new Size(1000, 554);
            flpCatalogGrid.TabIndex = 0;
            flpCatalogGrid.WrapContents = false;
            // 
            // ucBrowse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(flpCatalogGrid);
            Controls.Add(pnlFilterBar);
            Controls.Add(lblResultsCount);
            Controls.Add(lblBrowseTitle);
            Controls.Add(lblSectionKicker);
            ForeColor = Color.FromArgb(16, 35, 72);
            Name = "ucBrowse";
            Size = new Size(1056, 750);
            Load += ucBrowse_Load;
            pnlFilterBar.ResumeLayout(false);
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
        private Button btnResetFilters;
        private FlowLayoutPanel flpCatalogGrid;
    }
}