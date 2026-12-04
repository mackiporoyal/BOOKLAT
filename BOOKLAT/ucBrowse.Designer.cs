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
            Color creamCanvas = Color.FromArgb(250, 246, 238);
            Color cardSurface = Color.FromArgb(255, 253, 249);
            Color navyPrimary = Color.FromArgb(16, 35, 72);
            Color goldAccent = Color.FromArgb(245, 184, 0);
            Color borderWarm = Color.FromArgb(224, 219, 208);
            Color textMuted = Color.FromArgb(95, 108, 128);

            lblSectionKicker = new Label();
            lblBrowseTitle = new Label();
            pnlFilterBar = new Panel();
            pnlSearchBox = new Panel();
            txtSearchCatalog = new TextBox();
            cmbSectionFilter = new ComboBox();
            cmbAvailabilityFilter = new ComboBox();
            btnResetFilters = new Button();

            lblResultsCount = new Label();
            flpCatalogGrid = new FlowLayoutPanel();

            pnlFilterBar.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            SuspendLayout();

            // 
            // lblSectionKicker
            // 
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Font = new Font("Segoe UI", 8.5F);
            lblSectionKicker.ForeColor = textMuted;
            lblSectionKicker.Location = new Point(28, 22);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.Text = "Catalog & Archive Directory";

            // 
            // lblBrowseTitle
            // 
            lblBrowseTitle.AutoSize = true;
            lblBrowseTitle.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblBrowseTitle.ForeColor = navyPrimary;
            lblBrowseTitle.Location = new Point(26, 40);
            lblBrowseTitle.Name = "lblBrowseTitle";
            lblBrowseTitle.Text = "Browse catalog";

            // 
            // lblResultsCount
            // 
            lblResultsCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblResultsCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblResultsCount.ForeColor = textMuted;
            lblResultsCount.Location = new Point(848, 54);
            lblResultsCount.Name = "lblResultsCount";
            lblResultsCount.Size = new Size(180, 20);
            lblResultsCount.Text = "0 titles";
            lblResultsCount.TextAlign = ContentAlignment.MiddleRight;

            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterBar.BackColor = cardSurface;
            pnlFilterBar.Controls.Add(btnResetFilters);
            pnlFilterBar.Controls.Add(cmbAvailabilityFilter);
            pnlFilterBar.Controls.Add(cmbSectionFilter);
            pnlFilterBar.Controls.Add(pnlSearchBox);
            pnlFilterBar.Location = new Point(28, 94);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1000, 62);
            pnlFilterBar.Paint += WarmBorder_Paint;

            // 
            // pnlSearchBox
            // 
            pnlSearchBox.BackColor = cardSurface;
            pnlSearchBox.Controls.Add(txtSearchCatalog);
            pnlSearchBox.Location = new Point(16, 12);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(440, 38);
            pnlSearchBox.Paint += NavyBorder_Paint;

            txtSearchCatalog.BackColor = cardSurface;
            txtSearchCatalog.BorderStyle = BorderStyle.None;
            txtSearchCatalog.Font = new Font("Segoe UI", 9.5F);
            txtSearchCatalog.ForeColor = navyPrimary;
            txtSearchCatalog.Location = new Point(12, 10);
            txtSearchCatalog.Name = "txtSearchCatalog";
            txtSearchCatalog.PlaceholderText = "Search by title, author, or call number";
            txtSearchCatalog.Size = new Size(416, 17);
            txtSearchCatalog.TextChanged += FilterControls_Changed;

            // 
            // cmbSectionFilter
            // 
            cmbSectionFilter.BackColor = cardSurface;
            cmbSectionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSectionFilter.FlatStyle = FlatStyle.Flat;
            cmbSectionFilter.Font = new Font("Segoe UI", 9F);
            cmbSectionFilter.ForeColor = navyPrimary;
            cmbSectionFilter.Items.AddRange(new object[]
            {
                "All Sections",
                "Circulation",
                "Filipiniana",
                "Reference",
                "Reserved",
                "Thesis Archive"
            });
            cmbSectionFilter.Location = new Point(468, 15);
            cmbSectionFilter.Name = "cmbSectionFilter";
            cmbSectionFilter.Size = new Size(180, 23);
            cmbSectionFilter.SelectedIndexChanged += FilterControls_Changed;

            // 
            // cmbAvailabilityFilter
            // 
            cmbAvailabilityFilter.BackColor = cardSurface;
            cmbAvailabilityFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAvailabilityFilter.FlatStyle = FlatStyle.Flat;
            cmbAvailabilityFilter.Font = new Font("Segoe UI", 9F);
            cmbAvailabilityFilter.ForeColor = navyPrimary;
            cmbAvailabilityFilter.Items.AddRange(new object[]
            {
                "All Status",
                "Available",
                "Borrowed",
                "Room Use Only"
            });
            cmbAvailabilityFilter.Location = new Point(660, 15);
            cmbAvailabilityFilter.Name = "cmbAvailabilityFilter";
            cmbAvailabilityFilter.Size = new Size(160, 23);
            cmbAvailabilityFilter.SelectedIndexChanged += FilterControls_Changed;

            // 
            // btnResetFilters
            // 
            btnResetFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetFilters.BackColor = goldAccent;
            btnResetFilters.FlatAppearance.BorderSize = 0;
            btnResetFilters.FlatStyle = FlatStyle.Flat;
            btnResetFilters.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetFilters.ForeColor = navyPrimary;
            btnResetFilters.Location = new Point(868, 12);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(116, 38);
            btnResetFilters.Text = "Reset";
            btnResetFilters.UseVisualStyleBackColor = false;
            btnResetFilters.Click += btnResetFilters_Click;

            // 
            // flpCatalogGrid
            // 
            flpCatalogGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpCatalogGrid.AutoScroll = true;
            flpCatalogGrid.BackColor = creamCanvas;
            flpCatalogGrid.FlowDirection = FlowDirection.TopDown;
            flpCatalogGrid.Location = new Point(28, 172);
            flpCatalogGrid.Name = "flpCatalogGrid";
            flpCatalogGrid.Size = new Size(1000, 554);
            flpCatalogGrid.WrapContents = false;

            // 
            // ucBrowse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = creamCanvas;
            Controls.Add(flpCatalogGrid);
            Controls.Add(pnlFilterBar);
            Controls.Add(lblResultsCount);
            Controls.Add(lblBrowseTitle);
            Controls.Add(lblSectionKicker);
            ForeColor = navyPrimary;
            Name = "ucBrowse";
            Size = new Size(1056, 750);
            Load += ucBrowse_Load;

            pnlFilterBar.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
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
        private ComboBox cmbSectionFilter;
        private ComboBox cmbAvailabilityFilter;
        private Button btnResetFilters;
        private FlowLayoutPanel flpCatalogGrid;
    }
}