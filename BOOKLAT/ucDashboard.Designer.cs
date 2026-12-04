#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    partial class ucDashboard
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
            lblWelcomeTitle = new Label();
            pnlEligibilityInput = new Panel();
            txtEligibilityId = new TextBox();
            btnCheckEligibility = new Button();

            pnlStatsStrip = new TableLayoutPanel();
            pnlStatBooks = new Panel();
            lblStatBooksTitle = new Label();
            lblStatBooksValue = new Label();
            lblStatBooksHint = new Label();

            pnlStatBorrowed = new Panel();
            lblStatBorrowedTitle = new Label();
            lblStatBorrowedValue = new Label();
            lblStatBorrowedHint = new Label();

            pnlStatTheses = new Panel();
            lblStatThesesTitle = new Label();
            lblStatThesesValue = new Label();
            lblStatThesesHint = new Label();

            pnlStatStudents = new Panel();
            lblStatStudentsTitle = new Label();
            lblStatStudentsValue = new Label();
            lblStatStudentsHint = new Label();

            pnlMostBorrowed = new Panel();
            lblMostBorrowedTitle = new Label();
            lnkViewAll = new LinkLabel();
            pnlTopListHost = new Panel();

            pnlQuickActions = new Panel();
            lblQuickActionsTitle = new Label();
            lblQuickActionsSub = new Label();
            btnQuickBrowse = new Button();
            btnQuickReturn = new Button();

            pnlRecentAdditions = new Panel();
            lblRecentAdditionsTitle = new Label();
            pnlRecentListHost = new Panel();

            pnlEligibilityInput.SuspendLayout();
            pnlStatsStrip.SuspendLayout();
            pnlStatBooks.SuspendLayout();
            pnlStatBorrowed.SuspendLayout();
            pnlStatTheses.SuspendLayout();
            pnlStatStudents.SuspendLayout();
            pnlMostBorrowed.SuspendLayout();
            pnlQuickActions.SuspendLayout();
            pnlRecentAdditions.SuspendLayout();
            SuspendLayout();

            // 
            // lblSectionKicker
            // 
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Font = new Font("Segoe UI", 8.5F);
            lblSectionKicker.ForeColor = textMuted;
            lblSectionKicker.Location = new Point(28, 22);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.TabIndex = 0;
            lblSectionKicker.Text = "Library overview";

            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblWelcomeTitle.ForeColor = navyPrimary;
            lblWelcomeTitle.Location = new Point(26, 40);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.TabIndex = 1;
            lblWelcomeTitle.Text = "Welcome to BOOKLAT";

            // 
            // pnlEligibilityInput
            // 
            pnlEligibilityInput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlEligibilityInput.BackColor = cardSurface;
            pnlEligibilityInput.Controls.Add(txtEligibilityId);
            pnlEligibilityInput.Location = new Point(544, 34);
            pnlEligibilityInput.Name = "pnlEligibilityInput";
            pnlEligibilityInput.Size = new Size(340, 38);
            pnlEligibilityInput.TabIndex = 2;
            pnlEligibilityInput.Paint += NavyBorder_Paint;

            // 
            // txtEligibilityId
            // 
            txtEligibilityId.BackColor = cardSurface;
            txtEligibilityId.BorderStyle = BorderStyle.None;
            txtEligibilityId.Font = new Font("Segoe UI", 9.5F);
            txtEligibilityId.ForeColor = navyPrimary;
            txtEligibilityId.Location = new Point(12, 10);
            txtEligibilityId.Name = "txtEligibilityId";
            txtEligibilityId.PlaceholderText = "Enter borrower ID to check eligibility";
            txtEligibilityId.Size = new Size(316, 17);
            txtEligibilityId.TabIndex = 0;

            // 
            // btnCheckEligibility
            // 
            btnCheckEligibility.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCheckEligibility.BackColor = cardSurface;
            btnCheckEligibility.FlatAppearance.BorderColor = navyPrimary;
            btnCheckEligibility.FlatAppearance.BorderSize = 1;
            btnCheckEligibility.FlatStyle = FlatStyle.Flat;
            btnCheckEligibility.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheckEligibility.ForeColor = navyPrimary;
            btnCheckEligibility.Location = new Point(894, 34);
            btnCheckEligibility.Name = "btnCheckEligibility";
            btnCheckEligibility.Size = new Size(134, 38);
            btnCheckEligibility.TabIndex = 3;
            btnCheckEligibility.Text = "Check eligibility";
            btnCheckEligibility.UseVisualStyleBackColor = false;
            btnCheckEligibility.Click += btnCheckEligibility_Click;

            // 
            // pnlStatsStrip
            // 
            pnlStatsStrip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStatsStrip.BackColor = borderWarm;
            pnlStatsStrip.ColumnCount = 4;
            pnlStatsStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsStrip.Controls.Add(pnlStatBooks, 0, 0);
            pnlStatsStrip.Controls.Add(pnlStatBorrowed, 1, 0);
            pnlStatsStrip.Controls.Add(pnlStatTheses, 2, 0);
            pnlStatsStrip.Controls.Add(pnlStatStudents, 3, 0);
            pnlStatsStrip.Location = new Point(28, 94);
            pnlStatsStrip.Name = "pnlStatsStrip";
            pnlStatsStrip.Padding = new Padding(1);
            pnlStatsStrip.RowCount = 1;
            pnlStatsStrip.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlStatsStrip.Size = new Size(1000, 106);
            pnlStatsStrip.TabIndex = 4;

            // 
            // pnlStatBooks
            // 
            pnlStatBooks.BackColor = cardSurface;
            pnlStatBooks.Controls.Add(lblStatBooksHint);
            pnlStatBooks.Controls.Add(lblStatBooksValue);
            pnlStatBooks.Controls.Add(lblStatBooksTitle);
            pnlStatBooks.Dock = DockStyle.Fill;
            pnlStatBooks.Margin = new Padding(0, 0, 1, 0);
            pnlStatBooks.Name = "pnlStatBooks";

            lblStatBooksTitle.AutoSize = true;
            lblStatBooksTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatBooksTitle.ForeColor = textMuted;
            lblStatBooksTitle.Location = new Point(18, 14);
            lblStatBooksTitle.Text = "Total books";

            lblStatBooksValue.AutoSize = true;
            lblStatBooksValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatBooksValue.ForeColor = navyPrimary;
            lblStatBooksValue.Location = new Point(16, 36);
            lblStatBooksValue.Text = "0";

            lblStatBooksHint.AutoSize = true;
            lblStatBooksHint.Font = new Font("Segoe UI", 8F);
            lblStatBooksHint.ForeColor = textMuted;
            lblStatBooksHint.Location = new Point(18, 76);
            lblStatBooksHint.Text = "Cataloged copies";

            // 
            // pnlStatBorrowed
            // 
            pnlStatBorrowed.BackColor = cardSurface;
            pnlStatBorrowed.Controls.Add(lblStatBorrowedHint);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedValue);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedTitle);
            pnlStatBorrowed.Dock = DockStyle.Fill;
            pnlStatBorrowed.Margin = new Padding(0, 0, 1, 0);
            pnlStatBorrowed.Name = "pnlStatBorrowed";

            lblStatBorrowedTitle.AutoSize = true;
            lblStatBorrowedTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatBorrowedTitle.ForeColor = textMuted;
            lblStatBorrowedTitle.Location = new Point(18, 14);
            lblStatBorrowedTitle.Text = "Currently borrowed";

            lblStatBorrowedValue.AutoSize = true;
            lblStatBorrowedValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatBorrowedValue.ForeColor = navyPrimary;
            lblStatBorrowedValue.Location = new Point(16, 36);
            lblStatBorrowedValue.Text = "0";

            lblStatBorrowedHint.AutoSize = true;
            lblStatBorrowedHint.Font = new Font("Segoe UI", 8F);
            lblStatBorrowedHint.ForeColor = textMuted;
            lblStatBorrowedHint.Location = new Point(18, 76);
            lblStatBorrowedHint.Text = "Active loans";

            // 
            // pnlStatTheses
            // 
            pnlStatTheses.BackColor = cardSurface;
            pnlStatTheses.Controls.Add(lblStatThesesHint);
            pnlStatTheses.Controls.Add(lblStatThesesValue);
            pnlStatTheses.Controls.Add(lblStatThesesTitle);
            pnlStatTheses.Dock = DockStyle.Fill;
            pnlStatTheses.Margin = new Padding(0, 0, 1, 0);
            pnlStatTheses.Name = "pnlStatTheses";

            lblStatThesesTitle.AutoSize = true;
            lblStatThesesTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatThesesTitle.ForeColor = textMuted;
            lblStatThesesTitle.Location = new Point(18, 14);
            lblStatThesesTitle.Text = "Thesis papers";

            lblStatThesesValue.AutoSize = true;
            lblStatThesesValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatThesesValue.ForeColor = navyPrimary;
            lblStatThesesValue.Location = new Point(16, 36);
            lblStatThesesValue.Text = "0";

            lblStatThesesHint.AutoSize = true;
            lblStatThesesHint.Font = new Font("Segoe UI", 8F);
            lblStatThesesHint.ForeColor = textMuted;
            lblStatThesesHint.Location = new Point(18, 76);
            lblStatThesesHint.Text = "Archive studies";

            // 
            // pnlStatStudents
            // 
            pnlStatStudents.BackColor = cardSurface;
            pnlStatStudents.Controls.Add(lblStatStudentsHint);
            pnlStatStudents.Controls.Add(lblStatStudentsValue);
            pnlStatStudents.Controls.Add(lblStatStudentsTitle);
            pnlStatStudents.Dock = DockStyle.Fill;
            pnlStatStudents.Margin = new Padding(0);
            pnlStatStudents.Name = "pnlStatStudents";

            lblStatStudentsTitle.AutoSize = true;
            lblStatStudentsTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatStudentsTitle.ForeColor = textMuted;
            lblStatStudentsTitle.Location = new Point(18, 14);
            lblStatStudentsTitle.Text = "Active students";

            lblStatStudentsValue.AutoSize = true;
            lblStatStudentsValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatStudentsValue.ForeColor = navyPrimary;
            lblStatStudentsValue.Location = new Point(16, 36);
            lblStatStudentsValue.Text = "0";

            lblStatStudentsHint.AutoSize = true;
            lblStatStudentsHint.Font = new Font("Segoe UI", 8F);
            lblStatStudentsHint.ForeColor = textMuted;
            lblStatStudentsHint.Location = new Point(18, 76);
            lblStatStudentsHint.Text = "Registered users";

            // 
            // pnlMostBorrowed
            // 
            pnlMostBorrowed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMostBorrowed.BackColor = cardSurface;
            pnlMostBorrowed.Controls.Add(pnlTopListHost);
            pnlMostBorrowed.Controls.Add(lnkViewAll);
            pnlMostBorrowed.Controls.Add(lblMostBorrowedTitle);
            pnlMostBorrowed.Location = new Point(28, 224);
            pnlMostBorrowed.Name = "pnlMostBorrowed";
            pnlMostBorrowed.Size = new Size(654, 492);
            pnlMostBorrowed.TabIndex = 5;
            pnlMostBorrowed.Paint += WarmBorder_Paint;

            lblMostBorrowedTitle.AutoSize = true;
            lblMostBorrowedTitle.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            lblMostBorrowedTitle.ForeColor = navyPrimary;
            lblMostBorrowedTitle.Location = new Point(22, 18);
            lblMostBorrowedTitle.Name = "lblMostBorrowedTitle";
            lblMostBorrowedTitle.Text = "Most borrowed";

            lnkViewAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnkViewAll.AutoSize = true;
            lnkViewAll.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkViewAll.LinkBehavior = LinkBehavior.AlwaysUnderline;
            lnkViewAll.LinkColor = navyPrimary;
            lnkViewAll.Location = new Point(584, 22);
            lnkViewAll.Name = "lnkViewAll";
            lnkViewAll.Text = "View all";
            lnkViewAll.LinkClicked += lnkViewAll_LinkClicked;

            pnlTopListHost.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopListHost.BackColor = cardSurface;
            pnlTopListHost.Location = new Point(22, 54);
            pnlTopListHost.Name = "pnlTopListHost";
            pnlTopListHost.Size = new Size(610, 420);
            pnlTopListHost.TabIndex = 2;

            // 
            // pnlQuickActions
            // 
            pnlQuickActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlQuickActions.BackColor = navyPrimary;
            pnlQuickActions.Controls.Add(btnQuickReturn);
            pnlQuickActions.Controls.Add(btnQuickBrowse);
            pnlQuickActions.Controls.Add(lblQuickActionsSub);
            pnlQuickActions.Controls.Add(lblQuickActionsTitle);
            pnlQuickActions.Location = new Point(704, 224);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(324, 214);
            pnlQuickActions.TabIndex = 6;

            lblQuickActionsTitle.AutoSize = true;
            lblQuickActionsTitle.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            lblQuickActionsTitle.ForeColor = Color.White;
            lblQuickActionsTitle.Location = new Point(22, 20);
            lblQuickActionsTitle.Name = "lblQuickActionsTitle";
            lblQuickActionsTitle.Text = "Quick actions";

            lblQuickActionsSub.Font = new Font("Segoe UI", 8.5F);
            lblQuickActionsSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblQuickActionsSub.Location = new Point(22, 48);
            lblQuickActionsSub.Name = "lblQuickActionsSub";
            lblQuickActionsSub.Size = new Size(280, 36);
            lblQuickActionsSub.Text = "Explore physical collections and browse digital thesis archives.";

            btnQuickBrowse.BackColor = goldAccent;
            btnQuickBrowse.FlatAppearance.BorderSize = 0;
            btnQuickBrowse.FlatStyle = FlatStyle.Flat;
            btnQuickBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuickBrowse.ForeColor = navyPrimary;
            btnQuickBrowse.Location = new Point(22, 98);
            btnQuickBrowse.Name = "btnQuickBrowse";
            btnQuickBrowse.Size = new Size(280, 38);
            btnQuickBrowse.TabIndex = 2;
            btnQuickBrowse.Text = "Browse catalog";
            btnQuickBrowse.UseVisualStyleBackColor = false;
            btnQuickBrowse.Click += btnQuickBrowse_Click;

            btnQuickReturn.BackColor = navyPrimary;
            btnQuickReturn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnQuickReturn.FlatAppearance.BorderSize = 1;
            btnQuickReturn.FlatStyle = FlatStyle.Flat;
            btnQuickReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuickReturn.ForeColor = Color.White;
            btnQuickReturn.Location = new Point(22, 146);
            btnQuickReturn.Name = "btnQuickReturn";
            btnQuickReturn.Size = new Size(280, 38);
            btnQuickReturn.TabIndex = 3;
            btnQuickReturn.Text = "Return a book";
            btnQuickReturn.UseVisualStyleBackColor = false;
            btnQuickReturn.Click += btnQuickReturn_Click;

            // 
            // pnlRecentAdditions
            // 
            pnlRecentAdditions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRecentAdditions.BackColor = cardSurface;
            pnlRecentAdditions.Controls.Add(pnlRecentListHost);
            pnlRecentAdditions.Controls.Add(lblRecentAdditionsTitle);
            pnlRecentAdditions.Location = new Point(704, 456);
            pnlRecentAdditions.Name = "pnlRecentAdditions";
            pnlRecentAdditions.Size = new Size(324, 260);
            pnlRecentAdditions.TabIndex = 7;
            pnlRecentAdditions.Paint += WarmBorder_Paint;

            lblRecentAdditionsTitle.AutoSize = true;
            lblRecentAdditionsTitle.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblRecentAdditionsTitle.ForeColor = navyPrimary;
            lblRecentAdditionsTitle.Location = new Point(22, 20);
            lblRecentAdditionsTitle.Name = "lblRecentAdditionsTitle";
            lblRecentAdditionsTitle.Text = "Recent additions";

            pnlRecentListHost.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRecentListHost.BackColor = cardSurface;
            pnlRecentListHost.Location = new Point(22, 54);
            pnlRecentListHost.Name = "pnlRecentListHost";
            pnlRecentListHost.Size = new Size(280, 188);
            pnlRecentListHost.TabIndex = 1;

            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = creamCanvas;
            Controls.Add(pnlRecentAdditions);
            Controls.Add(pnlQuickActions);
            Controls.Add(pnlMostBorrowed);
            Controls.Add(pnlStatsStrip);
            Controls.Add(btnCheckEligibility);
            Controls.Add(pnlEligibilityInput);
            Controls.Add(lblWelcomeTitle);
            Controls.Add(lblSectionKicker);
            ForeColor = navyPrimary;
            Name = "ucDashboard";
            Size = new Size(1056, 750);
            Load += ucDashboard_Load;

            pnlEligibilityInput.ResumeLayout(false);
            pnlEligibilityInput.PerformLayout();
            pnlStatsStrip.ResumeLayout(false);
            pnlStatBooks.ResumeLayout(false);
            pnlStatBooks.PerformLayout();
            pnlStatBorrowed.ResumeLayout(false);
            pnlStatBorrowed.PerformLayout();
            pnlStatTheses.ResumeLayout(false);
            pnlStatTheses.PerformLayout();
            pnlStatStudents.ResumeLayout(false);
            pnlStatStudents.PerformLayout();
            pnlMostBorrowed.ResumeLayout(false);
            pnlMostBorrowed.PerformLayout();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            pnlRecentAdditions.ResumeLayout(false);
            pnlRecentAdditions.PerformLayout();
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
        private Label lblWelcomeTitle;
        private Panel pnlEligibilityInput;
        private TextBox txtEligibilityId;
        private Button btnCheckEligibility;
        private TableLayoutPanel pnlStatsStrip;
        private Panel pnlStatBooks;
        private Label lblStatBooksTitle;
        private Label lblStatBooksValue;
        private Label lblStatBooksHint;
        private Panel pnlStatBorrowed;
        private Label lblStatBorrowedTitle;
        private Label lblStatBorrowedValue;
        private Label lblStatBorrowedHint;
        private Panel pnlStatTheses;
        private Label lblStatThesesTitle;
        private Label lblStatThesesValue;
        private Label lblStatThesesHint;
        private Panel pnlStatStudents;
        private Label lblStatStudentsTitle;
        private Label lblStatStudentsValue;
        private Label lblStatStudentsHint;
        private Panel pnlMostBorrowed;
        private Label lblMostBorrowedTitle;
        private LinkLabel lnkViewAll;
        private Panel pnlTopListHost;
        private Panel pnlQuickActions;
        private Label lblQuickActionsTitle;
        private Label lblQuickActionsSub;
        private Button btnQuickBrowse;
        private Button btnQuickReturn;
        private Panel pnlRecentAdditions;
        private Label lblRecentAdditionsTitle;
        private Panel pnlRecentListHost;
    }
}