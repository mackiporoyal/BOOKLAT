#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    partial class ucDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Color wireBg = Color.FromArgb(244, 246, 249);
            Color wireSurface = Color.FromArgb(255, 255, 255);
            Color wireSubtle = Color.FromArgb(248, 250, 252);
            Color wireBorder = Color.FromArgb(203, 213, 225);
            Color wireInk = Color.FromArgb(30, 41, 59);
            Color wireMuted = Color.FromArgb(100, 116, 139);

            pnlHero = new Panel();
            lblHeroTag = new Label();
            lblHeroTitle = new Label();
            lblHeroSub = new Label();
            btnHeroBrowse = new Button();
            btnHeroEligibility = new Button();

            lblOverviewLabel = new Label();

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
            flpMostBorrowed = new FlowLayoutPanel();

            pnlHero.SuspendLayout();
            pnlStatBooks.SuspendLayout();
            pnlStatBorrowed.SuspendLayout();
            pnlStatTheses.SuspendLayout();
            pnlStatStudents.SuspendLayout();
            pnlMostBorrowed.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHero
            // 
            pnlHero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHero.BackColor = wireSurface;
            pnlHero.BorderStyle = BorderStyle.FixedSingle;
            pnlHero.Controls.Add(btnHeroEligibility);
            pnlHero.Controls.Add(btnHeroBrowse);
            pnlHero.Controls.Add(lblHeroSub);
            pnlHero.Controls.Add(lblHeroTitle);
            pnlHero.Controls.Add(lblHeroTag);
            pnlHero.Location = new Point(28, 20);
            pnlHero.Name = "pnlHero";
            pnlHero.Size = new Size(1164, 176);
            pnlHero.TabIndex = 0;

            // 
            // lblHeroTag
            // 
            lblHeroTag.AutoSize = true;
            lblHeroTag.BackColor = wireSubtle;
            lblHeroTag.BorderStyle = BorderStyle.FixedSingle;
            lblHeroTag.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblHeroTag.ForeColor = wireMuted;
            lblHeroTag.Location = new Point(28, 18);
            lblHeroTag.Name = "lblHeroTag";
            lblHeroTag.Padding = new Padding(6, 2, 6, 2);
            lblHeroTag.TabIndex = 0;
            lblHeroTag.Text = "ICT Department • STI College Balagtas";

            // 
            // lblHeroTitle
            // 
            lblHeroTitle.AutoSize = true;
            lblHeroTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeroTitle.ForeColor = wireInk;
            lblHeroTitle.Location = new Point(26, 46);
            lblHeroTitle.Name = "lblHeroTitle";
            lblHeroTitle.TabIndex = 1;
            lblHeroTitle.Text = "Welcome to BOOKLAT";

            // 
            // lblHeroSub
            // 
            lblHeroSub.AutoSize = true;
            lblHeroSub.Font = new Font("Segoe UI", 9.5F);
            lblHeroSub.ForeColor = wireMuted;
            lblHeroSub.Location = new Point(28, 88);
            lblHeroSub.Name = "lblHeroSub";
            lblHeroSub.TabIndex = 2;
            lblHeroSub.Text = "Explore physical collections, check borrower eligibility, and browse digital thesis archives.";

            // 
            // btnHeroBrowse
            // 
            btnHeroBrowse.BackColor = wireSubtle;
            btnHeroBrowse.FlatAppearance.BorderColor = wireBorder;
            btnHeroBrowse.FlatStyle = FlatStyle.Flat;
            btnHeroBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHeroBrowse.ForeColor = wireInk;
            btnHeroBrowse.Location = new Point(28, 124);
            btnHeroBrowse.Name = "btnHeroBrowse";
            btnHeroBrowse.Size = new Size(136, 34);
            btnHeroBrowse.TabIndex = 3;
            btnHeroBrowse.Text = "Browse Catalog";
            btnHeroBrowse.Click += btnHeroBrowse_Click;

            // 
            // btnHeroEligibility
            // 
            btnHeroEligibility.BackColor = wireSurface;
            btnHeroEligibility.FlatAppearance.BorderColor = wireBorder;
            btnHeroEligibility.FlatStyle = FlatStyle.Flat;
            btnHeroEligibility.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHeroEligibility.ForeColor = wireInk;
            btnHeroEligibility.Location = new Point(174, 124);
            btnHeroEligibility.Name = "btnHeroEligibility";
            btnHeroEligibility.Size = new Size(146, 34);
            btnHeroEligibility.TabIndex = 4;
            btnHeroEligibility.Text = "Check Eligibility";
            btnHeroEligibility.Click += btnHeroEligibility_Click;

            // 
            // lblOverviewLabel
            // 
            lblOverviewLabel.AutoSize = true;
            lblOverviewLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblOverviewLabel.ForeColor = wireMuted;
            lblOverviewLabel.Location = new Point(28, 210);
            lblOverviewLabel.Name = "lblOverviewLabel";
            lblOverviewLabel.TabIndex = 1;
            lblOverviewLabel.Text = "LIBRARY STATISTICS OVERVIEW";

            // 
            // pnlStatBooks
            // 
            pnlStatBooks.BackColor = wireSurface;
            pnlStatBooks.BorderStyle = BorderStyle.FixedSingle;
            pnlStatBooks.Controls.Add(lblStatBooksHint);
            pnlStatBooks.Controls.Add(lblStatBooksValue);
            pnlStatBooks.Controls.Add(lblStatBooksTitle);
            pnlStatBooks.Location = new Point(28, 232);
            pnlStatBooks.Name = "pnlStatBooks";
            pnlStatBooks.Size = new Size(276, 116);
            pnlStatBooks.TabIndex = 2;

            lblStatBooksTitle.AutoSize = true;
            lblStatBooksTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatBooksTitle.ForeColor = wireMuted;
            lblStatBooksTitle.Location = new Point(16, 14);
            lblStatBooksTitle.Name = "lblStatBooksTitle";
            lblStatBooksTitle.Text = "Total Books";

            lblStatBooksValue.AutoSize = true;
            lblStatBooksValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStatBooksValue.ForeColor = wireInk;
            lblStatBooksValue.Location = new Point(16, 40);
            lblStatBooksValue.Name = "lblStatBooksValue";
            lblStatBooksValue.Text = "0";

            lblStatBooksHint.AutoSize = true;
            lblStatBooksHint.Font = new Font("Segoe UI", 8F);
            lblStatBooksHint.ForeColor = wireMuted;
            lblStatBooksHint.Location = new Point(16, 86);
            lblStatBooksHint.Name = "lblStatBooksHint";
            lblStatBooksHint.Text = "Cataloged copies";

            // 
            // pnlStatBorrowed
            // 
            pnlStatBorrowed.BackColor = wireSurface;
            pnlStatBorrowed.BorderStyle = BorderStyle.FixedSingle;
            pnlStatBorrowed.Controls.Add(lblStatBorrowedHint);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedValue);
            pnlStatBorrowed.Controls.Add(lblStatBorrowedTitle);
            pnlStatBorrowed.Location = new Point(324, 232);
            pnlStatBorrowed.Name = "pnlStatBorrowed";
            pnlStatBorrowed.Size = new Size(276, 116);
            pnlStatBorrowed.TabIndex = 3;

            lblStatBorrowedTitle.AutoSize = true;
            lblStatBorrowedTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatBorrowedTitle.ForeColor = wireMuted;
            lblStatBorrowedTitle.Location = new Point(16, 14);
            lblStatBorrowedTitle.Name = "lblStatBorrowedTitle";
            lblStatBorrowedTitle.Text = "Currently Borrowed";

            lblStatBorrowedValue.AutoSize = true;
            lblStatBorrowedValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStatBorrowedValue.ForeColor = wireInk;
            lblStatBorrowedValue.Location = new Point(16, 40);
            lblStatBorrowedValue.Name = "lblStatBorrowedValue";
            lblStatBorrowedValue.Text = "0";

            lblStatBorrowedHint.AutoSize = true;
            lblStatBorrowedHint.Font = new Font("Segoe UI", 8F);
            lblStatBorrowedHint.ForeColor = wireMuted;
            lblStatBorrowedHint.Location = new Point(16, 86);
            lblStatBorrowedHint.Name = "lblStatBorrowedHint";
            lblStatBorrowedHint.Text = "Active loans";

            // 
            // pnlStatTheses
            // 
            pnlStatTheses.BackColor = wireSurface;
            pnlStatTheses.BorderStyle = BorderStyle.FixedSingle;
            pnlStatTheses.Controls.Add(lblStatThesesHint);
            pnlStatTheses.Controls.Add(lblStatThesesValue);
            pnlStatTheses.Controls.Add(lblStatThesesTitle);
            pnlStatTheses.Location = new Point(620, 232);
            pnlStatTheses.Name = "pnlStatTheses";
            pnlStatTheses.Size = new Size(276, 116);
            pnlStatTheses.TabIndex = 4;

            lblStatThesesTitle.AutoSize = true;
            lblStatThesesTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatThesesTitle.ForeColor = wireMuted;
            lblStatThesesTitle.Location = new Point(16, 14);
            lblStatThesesTitle.Name = "lblStatThesesTitle";
            lblStatThesesTitle.Text = "Thesis Papers";

            lblStatThesesValue.AutoSize = true;
            lblStatThesesValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStatThesesValue.ForeColor = wireInk;
            lblStatThesesValue.Location = new Point(16, 40);
            lblStatThesesValue.Name = "lblStatThesesValue";
            lblStatThesesValue.Text = "0";

            lblStatThesesHint.AutoSize = true;
            lblStatThesesHint.Font = new Font("Segoe UI", 8F);
            lblStatThesesHint.ForeColor = wireMuted;
            lblStatThesesHint.Location = new Point(16, 86);
            lblStatThesesHint.Name = "lblStatThesesHint";
            lblStatThesesHint.Text = "Archive studies";

            // 
            // pnlStatStudents
            // 
            pnlStatStudents.BackColor = wireSurface;
            pnlStatStudents.BorderStyle = BorderStyle.FixedSingle;
            pnlStatStudents.Controls.Add(lblStatStudentsHint);
            pnlStatStudents.Controls.Add(lblStatStudentsValue);
            pnlStatStudents.Controls.Add(lblStatStudentsTitle);
            pnlStatStudents.Location = new Point(916, 232);
            pnlStatStudents.Name = "pnlStatStudents";
            pnlStatStudents.Size = new Size(276, 116);
            pnlStatStudents.TabIndex = 5;

            lblStatStudentsTitle.AutoSize = true;
            lblStatStudentsTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatStudentsTitle.ForeColor = wireMuted;
            lblStatStudentsTitle.Location = new Point(16, 14);
            lblStatStudentsTitle.Name = "lblStatStudentsTitle";
            lblStatStudentsTitle.Text = "Active Students";

            lblStatStudentsValue.AutoSize = true;
            lblStatStudentsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStatStudentsValue.ForeColor = wireInk;
            lblStatStudentsValue.Location = new Point(16, 40);
            lblStatStudentsValue.Name = "lblStatStudentsValue";
            lblStatStudentsValue.Text = "0";

            lblStatStudentsHint.AutoSize = true;
            lblStatStudentsHint.Font = new Font("Segoe UI", 8F);
            lblStatStudentsHint.ForeColor = wireMuted;
            lblStatStudentsHint.Location = new Point(16, 86);
            lblStatStudentsHint.Name = "lblStatStudentsHint";
            lblStatStudentsHint.Text = "Registered users";

            // 
            // pnlMostBorrowed
            // 
            pnlMostBorrowed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMostBorrowed.BackColor = wireSurface;
            pnlMostBorrowed.BorderStyle = BorderStyle.FixedSingle;
            pnlMostBorrowed.Controls.Add(flpMostBorrowed);
            pnlMostBorrowed.Controls.Add(lnkViewAll);
            pnlMostBorrowed.Controls.Add(lblMostBorrowedTitle);
            pnlMostBorrowed.Location = new Point(28, 366);
            pnlMostBorrowed.Name = "pnlMostBorrowed";
            pnlMostBorrowed.Size = new Size(1164, 318);
            pnlMostBorrowed.TabIndex = 6;

            lblMostBorrowedTitle.AutoSize = true;
            lblMostBorrowedTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMostBorrowedTitle.ForeColor = wireInk;
            lblMostBorrowedTitle.Location = new Point(18, 14);
            lblMostBorrowedTitle.Name = "lblMostBorrowedTitle";
            lblMostBorrowedTitle.Text = "Most Borrowed Titles (Top 5)";

            lnkViewAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnkViewAll.AutoSize = true;
            lnkViewAll.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkViewAll.ForeColor = wireMuted;
            lnkViewAll.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkViewAll.Location = new Point(1086, 18);
            lnkViewAll.Name = "lnkViewAll";
            lnkViewAll.Text = "View All";
            lnkViewAll.LinkClicked += lnkViewAll_LinkClicked;

            flpMostBorrowed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpMostBorrowed.AutoScroll = false;
            flpMostBorrowed.BackColor = wireSubtle;
            flpMostBorrowed.BorderStyle = BorderStyle.FixedSingle;
            flpMostBorrowed.FlowDirection = FlowDirection.LeftToRight;
            flpMostBorrowed.Location = new Point(16, 46);
            flpMostBorrowed.Name = "flpMostBorrowed";
            flpMostBorrowed.Padding = new Padding(8);
            flpMostBorrowed.Size = new Size(1132, 256);
            flpMostBorrowed.TabIndex = 2;
            flpMostBorrowed.WrapContents = false;

            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = wireBg;
            Controls.Add(pnlMostBorrowed);
            Controls.Add(pnlStatStudents);
            Controls.Add(pnlStatTheses);
            Controls.Add(pnlStatBorrowed);
            Controls.Add(pnlStatBooks);
            Controls.Add(lblOverviewLabel);
            Controls.Add(pnlHero);
            ForeColor = wireInk;
            Name = "ucDashboard";
            Size = new Size(1220, 706);
            Load += ucDashboard_Load;

            pnlHero.ResumeLayout(false);
            pnlHero.PerformLayout();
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHero;
        private Label lblHeroTag;
        private Label lblHeroTitle;
        private Label lblHeroSub;
        private Button btnHeroBrowse;
        private Button btnHeroEligibility;
        private Label lblOverviewLabel;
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
        private FlowLayoutPanel flpMostBorrowed;
    }
}