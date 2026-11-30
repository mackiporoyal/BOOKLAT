#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlNav = null!;
        private Panel pnlHeader = null!;
        private Panel pnlContent = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private Label lblActiveView = null!;
        private Label lblFooterHint = null!;
        private Button btnDashboard = null!;
        private Button btnBrowse = null!;
        private Button btnScan = null!;
        private Button btnReturn = null!;
        private Button btnManage = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlNav = new Panel();
            pnlHeader = new Panel();
            pnlContent = new Panel();
            lblBrandTitle = new Label();
            lblBrandSubtitle = new Label();
            lblActiveView = new Label();
            lblFooterHint = new Label();
            btnDashboard = new Button();
            btnBrowse = new Button();
            btnScan = new Button();
            btnReturn = new Button();
            btnManage = new Button();

            pnlNav.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            // pnlNav
            pnlNav.BackColor = Color.FromArgb(15, 23, 42);
            pnlNav.Controls.Add(lblFooterHint);
            pnlNav.Controls.Add(btnManage);
            pnlNav.Controls.Add(btnReturn);
            pnlNav.Controls.Add(btnScan);
            pnlNav.Controls.Add(btnBrowse);
            pnlNav.Controls.Add(btnDashboard);
            pnlNav.Controls.Add(lblBrandSubtitle);
            pnlNav.Controls.Add(lblBrandTitle);
            pnlNav.Dock = DockStyle.Left;
            pnlNav.Location = new Point(0, 0);
            pnlNav.Name = "pnlNav";
            pnlNav.Padding = new Padding(12);
            pnlNav.Size = new Size(228, 720);
            pnlNav.TabIndex = 0;

            // lblBrandTitle
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(16, 20);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(118, 30);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "BOOKLAT";

            // lblBrandSubtitle
            lblBrandSubtitle.AutoSize = true;
            lblBrandSubtitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblBrandSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSubtitle.Location = new Point(18, 52);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(165, 15);
            lblBrandSubtitle.TabIndex = 1;
            lblBrandSubtitle.Text = "Library & Archive System";

            // btnDashboard
            btnDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(59, 130, 246);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(14, 92);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(14, 0, 0, 0);
            btnDashboard.Size = new Size(200, 44);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;

            // btnBrowse
            btnBrowse.BackColor = Color.FromArgb(15, 23, 42);
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnBrowse.ForeColor = Color.FromArgb(203, 213, 225);
            btnBrowse.Location = new Point(14, 144);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Padding = new Padding(14, 0, 0, 0);
            btnBrowse.Size = new Size(200, 44);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse";
            btnBrowse.TextAlign = ContentAlignment.MiddleLeft;
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;

            // btnScan
            btnScan.BackColor = Color.FromArgb(15, 23, 42);
            btnScan.FlatAppearance.BorderSize = 0;
            btnScan.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnScan.ForeColor = Color.FromArgb(203, 213, 225);
            btnScan.Location = new Point(14, 196);
            btnScan.Name = "btnScan";
            btnScan.Padding = new Padding(14, 0, 0, 0);
            btnScan.Size = new Size(200, 44);
            btnScan.TabIndex = 4;
            btnScan.Text = "Scan";
            btnScan.TextAlign = ContentAlignment.MiddleLeft;
            btnScan.UseVisualStyleBackColor = false;
            btnScan.Click += btnScan_Click;

            // btnReturn
            btnReturn.BackColor = Color.FromArgb(15, 23, 42);
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnReturn.ForeColor = Color.FromArgb(203, 213, 225);
            btnReturn.Location = new Point(14, 248);
            btnReturn.Name = "btnReturn";
            btnReturn.Padding = new Padding(14, 0, 0, 0);
            btnReturn.Size = new Size(200, 44);
            btnReturn.TabIndex = 5;
            btnReturn.Text = "Return";
            btnReturn.TextAlign = ContentAlignment.MiddleLeft;
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;

            // btnManage
            btnManage.BackColor = Color.FromArgb(15, 23, 42);
            btnManage.FlatAppearance.BorderSize = 0;
            btnManage.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnManage.ForeColor = Color.FromArgb(203, 213, 225);
            btnManage.Location = new Point(14, 300);
            btnManage.Name = "btnManage";
            btnManage.Padding = new Padding(14, 0, 0, 0);
            btnManage.Size = new Size(200, 44);
            btnManage.TabIndex = 6;
            btnManage.Text = "Manage";
            btnManage.TextAlign = ContentAlignment.MiddleLeft;
            btnManage.UseVisualStyleBackColor = false;
            btnManage.Click += btnManage_Click;

            // lblFooterHint
            lblFooterHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooterHint.AutoSize = true;
            lblFooterHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooterHint.Location = new Point(16, 684);
            lblFooterHint.Name = "lblFooterHint";
            lblFooterHint.Size = new Size(118, 15);
            lblFooterHint.TabIndex = 7;
            lblFooterHint.Text = "BOOKLAT • BSCS 2-A";

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblActiveView);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(228, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(24, 0, 24, 0);
            pnlHeader.Size = new Size(1036, 64);
            pnlHeader.TabIndex = 2;

            // lblActiveView
            lblActiveView.AutoSize = true;
            lblActiveView.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblActiveView.ForeColor = Color.FromArgb(15, 23, 42);
            lblActiveView.Location = new Point(24, 18);
            lblActiveView.Name = "lblActiveView";
            lblActiveView.Size = new Size(114, 25);
            lblActiveView.TabIndex = 0;
            lblActiveView.Text = "Dashboard";

            // pnlContent
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(228, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(1036, 656);
            pnlContent.TabIndex = 1;

            // frmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1264, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlNav);
            MinimumSize = new Size(960, 600);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BOOKLAT — Library Management, Cataloging & Archive System";

            pnlNav.ResumeLayout(false);
            pnlNav.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }
    }
}