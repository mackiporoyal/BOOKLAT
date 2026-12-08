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
            lblSectionKicker = new Label();
            lblWelcomeTitle = new Label();
            pnlEligibilityInput = new Panel();
            txtEligibilityId = new TextBox();
            btnCheckEligibility = new Button();
            pnlStatsStrip = new TableLayoutPanel();
            pnlStatBooks = new Panel();
            lblStatBooksHint = new Label();
            lblStatBooksValue = new Label();
            lblStatBooksTitle = new Label();
            pnlStatBorrowed = new Panel();
            lblStatBorrowedHint = new Label();
            lblStatBorrowedValue = new Label();
            lblStatBorrowedTitle = new Label();
            pnlStatTheses = new Panel();
            lblStatThesesHint = new Label();
            lblStatThesesValue = new Label();
            lblStatThesesTitle = new Label();
            pnlStatStudents = new Panel();
            lblStatStudentsHint = new Label();
            lblStatStudentsValue = new Label();
            lblStatStudentsTitle = new Label();
            pnlMostBorrowed = new Panel();
            pnlTopListHost = new Panel();
            lnkViewAll = new LinkLabel();
            lblMostBorrowedTitle = new Label();
            pnlQuickActions = new Panel();
            btnQuickReturn = new Button();
            btnQuickBrowse = new Button();
            lblQuickActionsSub = new Label();
            lblQuickActionsTitle = new Label();
            pnlRecentAdditions = new Panel();
            pnlRecentListHost = new Panel();
            lblRecentAdditionsTitle = new Label();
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
            lblSectionKicker.ForeColor = Color.FromArgb(95, 108, 128);
            lblSectionKicker.Location = new Point(28, 22);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.Size = new Size(93, 15);
            lblSectionKicker.TabIndex = 0;
            lblSectionKicker.Text = "Library overview";
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblWelcomeTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblWelcomeTitle.Location = new Point(26, 40);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(341, 32);
            lblWelcomeTitle.TabIndex = 1;
            lblWelcomeTitle.Text = "Welcome to BOOKLAT";
            // 
            // pnlEligibilityInput
            // 
            pnlEligibilityInput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlEligibilityInput.BackColor = Color.FromArgb(255, 253, 249);
            pnlEligibilityInput.Controls.Add(txtEligibilityId);
            pnlEligibilityInput.Location = new Point(544, 34);
            pnlEligibilityInput.Name = "pnlEligibilityInput";
            pnlEligibilityInput.Size = new Size(340, 38);
            pnlEligibilityInput.TabIndex = 2;
            pnlEligibilityInput.Paint += NavyBorder_Paint;
            // 
            // txtEligibilityId
            // 
            txtEligibilityId.BackColor = Color.FromArgb(255, 253, 249);
            txtEligibilityId.BorderStyle = BorderStyle.None;
            txtEligibilityId.Font = new Font("Segoe UI", 9.5F);
            txtEligibilityId.ForeColor = Color.FromArgb(16, 35, 72);
            txtEligibilityId.Location = new Point(12, 10);
            txtEligibilityId.Name = "txtEligibilityId";
            txtEligibilityId.PlaceholderText = "Enter borrower ID to check eligibility";
            txtEligibilityId.Size = new Size(316, 17);
            txtEligibilityId.TabIndex = 0;
            // 
            // btnCheckEligibility
            // 
            btnCheckEligibility.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCheckEligibility.BackColor = Color.FromArgb(255, 253, 249);
            btnCheckEligibility.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnCheckEligibility.FlatStyle = FlatStyle.Flat;
            btnCheckEligibility.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheckEligibility.ForeColor = Color.FromArgb(16, 35, 72);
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
            pnlStatsStrip.BackColor = Color.FromArgb(224, 219, 208);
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
            pnlStatBooks.BackColor = Color.FromArgb(255, 253, 249);
            pnlStatBooks.Controls.Add(lblStatBooksHint);
            pnlStatBooks.Controls.Add(lblStatBooksValue);
            pnlStatBooks.Controls.Add(lblStatBooksTitle);
            pnlStatBooks.Dock = DockStyle.Fill;
            pnlStatBooks.Location = new Point(1, 1);
            pnlStatBooks.Margin = new Padding(0, 0, 1, 0);
            pnlStatBooks.Name = "pnlStatBooks";
            pnlStatBooks.Size = new Size(248, 104);
            pnlStatBooks.TabIndex = 0;
            // 
            // lblStatBooksHint
            // 
            lblStatBooksHint.AutoSize = true;
            lblStatBooksHint.Font = new Font("Segoe UI", 8F);
            lblStatBooksHint.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatBooksHint.Location = new Point(18, 76);
            lblStatBooksHint.Name = "lblStatBooksHint";
            lblStatBooksHint.Size = new Size(96, 13);
            lblStatBooksHint.TabIndex = 0;
            lblStatBooksHint.Text = "Cataloged copies";
            // 
            // lblStatBooksValue
            // 
            lblStatBooksValue.AutoSize = true;
            lblStatBooksValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatBooksValue.ForeColor = Color.FromArgb(16, 35, 72);
            lblStatBooksValue.Location = new Point(16, 36);
            lblStatBooksValue.Name = "lblStatBooksValue";
            lblStatBooksValue.Size = new Size(33, 31);
            lblStatBooksValue.TabIndex = 1;
            lblStatBooksValue.Text = "0";
            // 
            // lblStatBooksTitle
            // 
            lblStatBooksTitle.AutoSize = true;
            lblStatBooksTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatBooksTitle.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatBooksTitle.Location = new Point(18, 14);
            lblStatBooksTitle.Name = "lblStatBooksTitle";
            lblStatBooksTitle.Size = new Size(68, 15);
            lblStatBooksTitle.TabIndex = 2;
            lblStatBooksTitle.Text = "Total books";
            // 
            // pnlStatBorrowed
            // 
            pnlStatBorrowed.BackColor = Color.FromArgb(255, 253, 249);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedHint);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedValue);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedTitle);
            pnlStatBorrowed.Dock = DockStyle.Fill;
            pnlStatBorrowed.Location = new Point(250, 1);
            pnlStatBorrowed.Margin = new Padding(0, 0, 1, 0);
            pnlStatBorrowed.Name = "pnlStatBorrowed";
            pnlStatBorrowed.Size = new Size(248, 104);
            pnlStatBorrowed.TabIndex = 1;
            // 
            // lblStatBorrowedHint
            // 
            lblStatBorrowedHint.AutoSize = true;
            lblStatBorrowedHint.Font = new Font("Segoe UI", 8F);
            lblStatBorrowedHint.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatBorrowedHint.Location = new Point(18, 76);
            lblStatBorrowedHint.Name = "lblStatBorrowedHint";
            lblStatBorrowedHint.Size = new Size(68, 13);
            lblStatBorrowedHint.TabIndex = 0;
            lblStatBorrowedHint.Text = "Active loans";
            // 
            // lblStatBorrowedValue
            // 
            lblStatBorrowedValue.AutoSize = true;
            lblStatBorrowedValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatBorrowedValue.ForeColor = Color.FromArgb(16, 35, 72);
            lblStatBorrowedValue.Location = new Point(16, 36);
            lblStatBorrowedValue.Name = "lblStatBorrowedValue";
            lblStatBorrowedValue.Size = new Size(33, 31);
            lblStatBorrowedValue.TabIndex = 1;
            lblStatBorrowedValue.Text = "0";
            // 
            // lblStatBorrowedTitle
            // 
            lblStatBorrowedTitle.AutoSize = true;
            lblStatBorrowedTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatBorrowedTitle.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatBorrowedTitle.Location = new Point(18, 14);
            lblStatBorrowedTitle.Name = "lblStatBorrowedTitle";
            lblStatBorrowedTitle.Size = new Size(110, 15);
            lblStatBorrowedTitle.TabIndex = 2;
            lblStatBorrowedTitle.Text = "Currently borrowed";
            // 
            // pnlStatTheses
            // 
            pnlStatTheses.BackColor = Color.FromArgb(255, 253, 249);
            pnlStatTheses.Controls.Add(lblStatThesesHint);
            pnlStatTheses.Controls.Add(lblStatThesesValue);
            pnlStatTheses.Controls.Add(lblStatThesesTitle);
            pnlStatTheses.Dock = DockStyle.Fill;
            pnlStatTheses.Location = new Point(499, 1);
            pnlStatTheses.Margin = new Padding(0, 0, 1, 0);
            pnlStatTheses.Name = "pnlStatTheses";
            pnlStatTheses.Size = new Size(248, 104);
            pnlStatTheses.TabIndex = 2;
            // 
            // lblStatThesesHint
            // 
            lblStatThesesHint.AutoSize = true;
            lblStatThesesHint.Font = new Font("Segoe UI", 8F);
            lblStatThesesHint.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatThesesHint.Location = new Point(18, 76);
            lblStatThesesHint.Name = "lblStatThesesHint";
            lblStatThesesHint.Size = new Size(84, 13);
            lblStatThesesHint.TabIndex = 0;
            lblStatThesesHint.Text = "Archive studies";
            // 
            // lblStatThesesValue
            // 
            lblStatThesesValue.AutoSize = true;
            lblStatThesesValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatThesesValue.ForeColor = Color.FromArgb(16, 35, 72);
            lblStatThesesValue.Location = new Point(16, 36);
            lblStatThesesValue.Name = "lblStatThesesValue";
            lblStatThesesValue.Size = new Size(33, 31);
            lblStatThesesValue.TabIndex = 1;
            lblStatThesesValue.Text = "0";
            // 
            // lblStatThesesTitle
            // 
            lblStatThesesTitle.AutoSize = true;
            lblStatThesesTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatThesesTitle.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatThesesTitle.Location = new Point(18, 14);
            lblStatThesesTitle.Name = "lblStatThesesTitle";
            lblStatThesesTitle.Size = new Size(78, 15);
            lblStatThesesTitle.TabIndex = 2;
            lblStatThesesTitle.Text = "Thesis papers";
            // 
            // pnlStatStudents
            // 
            pnlStatStudents.BackColor = Color.FromArgb(255, 253, 249);
            pnlStatStudents.Controls.Add(lblStatStudentsHint);
            pnlStatStudents.Controls.Add(lblStatStudentsValue);
            pnlStatStudents.Controls.Add(lblStatStudentsTitle);
            pnlStatStudents.Dock = DockStyle.Fill;
            pnlStatStudents.Location = new Point(748, 1);
            pnlStatStudents.Margin = new Padding(0);
            pnlStatStudents.Name = "pnlStatStudents";
            pnlStatStudents.Size = new Size(251, 104);
            pnlStatStudents.TabIndex = 3;
            // 
            // lblStatStudentsHint
            // 
            lblStatStudentsHint.AutoSize = true;
            lblStatStudentsHint.Font = new Font("Segoe UI", 8F);
            lblStatStudentsHint.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatStudentsHint.Location = new Point(18, 76);
            lblStatStudentsHint.Name = "lblStatStudentsHint";
            lblStatStudentsHint.Size = new Size(92, 13);
            lblStatStudentsHint.TabIndex = 0;
            lblStatStudentsHint.Text = "Registered users";
            // 
            // lblStatStudentsValue
            // 
            lblStatStudentsValue.AutoSize = true;
            lblStatStudentsValue.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblStatStudentsValue.ForeColor = Color.FromArgb(16, 35, 72);
            lblStatStudentsValue.Location = new Point(16, 36);
            lblStatStudentsValue.Name = "lblStatStudentsValue";
            lblStatStudentsValue.Size = new Size(33, 31);
            lblStatStudentsValue.TabIndex = 1;
            lblStatStudentsValue.Text = "0";
            // 
            // lblStatStudentsTitle
            // 
            lblStatStudentsTitle.AutoSize = true;
            lblStatStudentsTitle.Font = new Font("Segoe UI", 8.5F);
            lblStatStudentsTitle.ForeColor = Color.FromArgb(95, 108, 128);
            lblStatStudentsTitle.Location = new Point(18, 14);
            lblStatStudentsTitle.Name = "lblStatStudentsTitle";
            lblStatStudentsTitle.Size = new Size(88, 15);
            lblStatStudentsTitle.TabIndex = 2;
            lblStatStudentsTitle.Text = "Active students";
            // 
            // pnlMostBorrowed
            // 
            pnlMostBorrowed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMostBorrowed.BackColor = Color.FromArgb(255, 253, 249);
            pnlMostBorrowed.Controls.Add(pnlTopListHost);
            pnlMostBorrowed.Controls.Add(lnkViewAll);
            pnlMostBorrowed.Controls.Add(lblMostBorrowedTitle);
            pnlMostBorrowed.Location = new Point(28, 224);
            pnlMostBorrowed.Name = "pnlMostBorrowed";
            pnlMostBorrowed.Size = new Size(654, 492);
            pnlMostBorrowed.TabIndex = 5;
            pnlMostBorrowed.Paint += WarmBorder_Paint;
            // 
            // pnlTopListHost
            // 
            pnlTopListHost.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopListHost.BackColor = Color.FromArgb(255, 253, 249);
            pnlTopListHost.BackgroundImageLayout = ImageLayout.None;
            pnlTopListHost.Location = new Point(22, 54);
            pnlTopListHost.Name = "pnlTopListHost";
            pnlTopListHost.Size = new Size(610, 420);
            pnlTopListHost.TabIndex = 2;
            // 
            // lnkViewAll
            // 
            lnkViewAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnkViewAll.AutoSize = true;
            lnkViewAll.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkViewAll.LinkBehavior = LinkBehavior.AlwaysUnderline;
            lnkViewAll.LinkColor = Color.FromArgb(16, 35, 72);
            lnkViewAll.Location = new Point(584, 22);
            lnkViewAll.Name = "lnkViewAll";
            lnkViewAll.Size = new Size(50, 15);
            lnkViewAll.TabIndex = 3;
            lnkViewAll.TabStop = true;
            lnkViewAll.Text = "View all";
            lnkViewAll.LinkClicked += lnkViewAll_LinkClicked;
            // 
            // lblMostBorrowedTitle
            // 
            lblMostBorrowedTitle.AutoSize = true;
            lblMostBorrowedTitle.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            lblMostBorrowedTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblMostBorrowedTitle.Location = new Point(22, 18);
            lblMostBorrowedTitle.Name = "lblMostBorrowedTitle";
            lblMostBorrowedTitle.Size = new Size(146, 20);
            lblMostBorrowedTitle.TabIndex = 4;
            lblMostBorrowedTitle.Text = "Most borrowed";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlQuickActions.BackColor = Color.FromArgb(16, 35, 72);
            pnlQuickActions.Controls.Add(btnQuickReturn);
            pnlQuickActions.Controls.Add(btnQuickBrowse);
            pnlQuickActions.Controls.Add(lblQuickActionsSub);
            pnlQuickActions.Controls.Add(lblQuickActionsTitle);
            pnlQuickActions.Location = new Point(704, 224);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(324, 214);
            pnlQuickActions.TabIndex = 6;
            // 
            // btnQuickReturn
            // 
            btnQuickReturn.BackColor = Color.FromArgb(16, 35, 72);
            btnQuickReturn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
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
            // btnQuickBrowse
            // 
            btnQuickBrowse.BackColor = Color.FromArgb(245, 184, 0);
            btnQuickBrowse.FlatAppearance.BorderSize = 0;
            btnQuickBrowse.FlatStyle = FlatStyle.Flat;
            btnQuickBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuickBrowse.ForeColor = Color.FromArgb(16, 35, 72);
            btnQuickBrowse.Location = new Point(22, 98);
            btnQuickBrowse.Name = "btnQuickBrowse";
            btnQuickBrowse.Size = new Size(280, 38);
            btnQuickBrowse.TabIndex = 2;
            btnQuickBrowse.Text = "Browse catalog";
            btnQuickBrowse.UseVisualStyleBackColor = false;
            btnQuickBrowse.Click += btnQuickBrowse_Click;
            // 
            // lblQuickActionsSub
            // 
            lblQuickActionsSub.Font = new Font("Segoe UI", 8.5F);
            lblQuickActionsSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblQuickActionsSub.Location = new Point(22, 48);
            lblQuickActionsSub.Name = "lblQuickActionsSub";
            lblQuickActionsSub.Size = new Size(280, 36);
            lblQuickActionsSub.TabIndex = 4;
            lblQuickActionsSub.Text = "Explore physical collections and browse digital thesis archives.";
            // 
            // lblQuickActionsTitle
            // 
            lblQuickActionsTitle.AutoSize = true;
            lblQuickActionsTitle.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            lblQuickActionsTitle.ForeColor = Color.White;
            lblQuickActionsTitle.Location = new Point(22, 20);
            lblQuickActionsTitle.Name = "lblQuickActionsTitle";
            lblQuickActionsTitle.Size = new Size(132, 20);
            lblQuickActionsTitle.TabIndex = 5;
            lblQuickActionsTitle.Text = "Quick actions";
            // 
            // pnlRecentAdditions
            // 
            pnlRecentAdditions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRecentAdditions.BackColor = Color.FromArgb(255, 253, 249);
            pnlRecentAdditions.Controls.Add(pnlRecentListHost);
            pnlRecentAdditions.Controls.Add(lblRecentAdditionsTitle);
            pnlRecentAdditions.Location = new Point(704, 456);
            pnlRecentAdditions.Name = "pnlRecentAdditions";
            pnlRecentAdditions.Size = new Size(324, 260);
            pnlRecentAdditions.TabIndex = 7;
            pnlRecentAdditions.Paint += WarmBorder_Paint;
            // 
            // pnlRecentListHost
            // 
            pnlRecentListHost.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRecentListHost.BackColor = Color.FromArgb(255, 253, 249);
            pnlRecentListHost.Location = new Point(22, 54);
            pnlRecentListHost.Name = "pnlRecentListHost";
            pnlRecentListHost.Size = new Size(280, 188);
            pnlRecentListHost.TabIndex = 1;
            // 
            // lblRecentAdditionsTitle
            // 
            lblRecentAdditionsTitle.AutoSize = true;
            lblRecentAdditionsTitle.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblRecentAdditionsTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblRecentAdditionsTitle.Location = new Point(22, 20);
            lblRecentAdditionsTitle.Name = "lblRecentAdditionsTitle";
            lblRecentAdditionsTitle.Size = new Size(149, 18);
            lblRecentAdditionsTitle.TabIndex = 2;
            lblRecentAdditionsTitle.Text = "Recent additions";
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlRecentAdditions);
            Controls.Add(pnlQuickActions);
            Controls.Add(pnlMostBorrowed);
            Controls.Add(pnlStatsStrip);
            Controls.Add(btnCheckEligibility);
            Controls.Add(pnlEligibilityInput);
            Controls.Add(lblWelcomeTitle);
            Controls.Add(lblSectionKicker);
            ForeColor = Color.FromArgb(16, 35, 72);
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