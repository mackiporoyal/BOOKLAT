#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    partial class frmMain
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
            components = new System.ComponentModel.Container();

            Color navySidebar = Color.FromArgb(16, 35, 72);
            Color navyDivider = Color.FromArgb(42, 65, 112);
            Color goldBadgeBg = Color.FromArgb(245, 184, 0);
            Color creamCanvas = Color.FromArgb(250, 246, 238);
            Color mutedOnNavy = Color.FromArgb(198, 210, 232);

            pnlSidebar = new Panel();
            lblBrandTitle = new Label();
            lblBrandSub = new Label();
            lblCampusBadge = new Label();
            btnDashboard = new Button();
            btnBrowse = new Button();
            btnScan = new Button();
            btnReturn = new Button();
            btnManage = new Button();
            pnlSidebarFooter = new Panel();
            lblFooterDivider = new Label();
            lblDateTime = new Label();
            lblDepartment = new Label();
            pnlContent = new Panel();
            tmrClock = new System.Windows.Forms.Timer(components);

            pnlSidebar.SuspendLayout();
            pnlSidebarFooter.SuspendLayout();
            SuspendLayout();

            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = navySidebar;
            pnlSidebar.Controls.Add(pnlSidebarFooter);
            pnlSidebar.Controls.Add(btnManage);
            pnlSidebar.Controls.Add(btnReturn);
            pnlSidebar.Controls.Add(btnScan);
            pnlSidebar.Controls.Add(btnBrowse);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblCampusBadge);
            pnlSidebar.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(lblBrandTitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(224, 780);
            pnlSidebar.TabIndex = 0;

            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Georgia", 16.5F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(18, 22);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "BOOKLAT";

            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8F);
            lblBrandSub.ForeColor = mutedOnNavy;
            lblBrandSub.Location = new Point(20, 52);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Library Cataloging & Archive System";

            // 
            // lblCampusBadge
            // 
            lblCampusBadge.AutoSize = true;
            lblCampusBadge.BackColor = goldBadgeBg;
            lblCampusBadge.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblCampusBadge.ForeColor = navySidebar;
            lblCampusBadge.Location = new Point(20, 74);
            lblCampusBadge.Name = "lblCampusBadge";
            lblCampusBadge.Padding = new Padding(7, 2, 7, 2);
            lblCampusBadge.TabIndex = 2;
            lblCampusBadge.Text = "STI BALAGTAS";

            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = creamCanvas;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = creamCanvas;
            btnDashboard.FlatAppearance.MouseOverBackColor = creamCanvas;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDashboard.ForeColor = navySidebar;
            btnDashboard.Location = new Point(18, 122);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(12, 0, 0, 0);
            btnDashboard.Size = new Size(188, 38);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;

            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = navySidebar;
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatAppearance.MouseDownBackColor = navyDivider;
            btnBrowse.FlatAppearance.MouseOverBackColor = navyDivider;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 9.5F);
            btnBrowse.ForeColor = Color.White;
            btnBrowse.Location = new Point(18, 164);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Padding = new Padding(12, 0, 0, 0);
            btnBrowse.Size = new Size(188, 38);
            btnBrowse.TabIndex = 4;
            btnBrowse.Text = "Browse catalog";
            btnBrowse.TextAlign = ContentAlignment.MiddleLeft;
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;

            // 
            // btnScan
            // 
            btnScan.BackColor = navySidebar;
            btnScan.FlatAppearance.BorderSize = 0;
            btnScan.FlatAppearance.MouseDownBackColor = navyDivider;
            btnScan.FlatAppearance.MouseOverBackColor = navyDivider;
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.Font = new Font("Segoe UI", 9.5F);
            btnScan.ForeColor = Color.White;
            btnScan.Location = new Point(18, 206);
            btnScan.Name = "btnScan";
            btnScan.Padding = new Padding(12, 0, 0, 0);
            btnScan.Size = new Size(188, 38);
            btnScan.TabIndex = 5;
            btnScan.Text = "Scan ISBN";
            btnScan.TextAlign = ContentAlignment.MiddleLeft;
            btnScan.UseVisualStyleBackColor = false;
            btnScan.Click += btnScan_Click;

            // 
            // btnReturn
            // 
            btnReturn.BackColor = navySidebar;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatAppearance.MouseDownBackColor = navyDivider;
            btnReturn.FlatAppearance.MouseOverBackColor = navyDivider;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 9.5F);
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(18, 248);
            btnReturn.Name = "btnReturn";
            btnReturn.Padding = new Padding(12, 0, 0, 0);
            btnReturn.Size = new Size(188, 38);
            btnReturn.TabIndex = 6;
            btnReturn.Text = "Return book";
            btnReturn.TextAlign = ContentAlignment.MiddleLeft;
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;

            // 
            // btnManage
            // 
            btnManage.BackColor = navySidebar;
            btnManage.FlatAppearance.BorderSize = 0;
            btnManage.FlatAppearance.MouseDownBackColor = navyDivider;
            btnManage.FlatAppearance.MouseOverBackColor = navyDivider;
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Font = new Font("Segoe UI", 9.5F);
            btnManage.ForeColor = Color.White;
            btnManage.Location = new Point(18, 290);
            btnManage.Name = "btnManage";
            btnManage.Padding = new Padding(12, 0, 0, 0);
            btnManage.Size = new Size(188, 38);
            btnManage.TabIndex = 7;
            btnManage.Text = "Manage";
            btnManage.TextAlign = ContentAlignment.MiddleLeft;
            btnManage.UseVisualStyleBackColor = false;
            btnManage.Click += btnManage_Click;

            // 
            // pnlSidebarFooter
            // 
            pnlSidebarFooter.BackColor = navySidebar;
            pnlSidebarFooter.Controls.Add(lblDepartment);
            pnlSidebarFooter.Controls.Add(lblDateTime);
            pnlSidebarFooter.Controls.Add(lblFooterDivider);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(0, 704);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Size = new Size(224, 76);
            pnlSidebarFooter.TabIndex = 8;

            // 
            // lblFooterDivider
            // 
            lblFooterDivider.BackColor = navyDivider;
            lblFooterDivider.Location = new Point(18, 8);
            lblFooterDivider.Name = "lblFooterDivider";
            lblFooterDivider.Size = new Size(188, 1);
            lblFooterDivider.TabIndex = 0;

            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblDateTime.ForeColor = Color.White;
            lblDateTime.Location = new Point(18, 20);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.TabIndex = 1;
            lblDateTime.Text = "Thu, Dec 3, 2026";

            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 8F);
            lblDepartment.ForeColor = mutedOnNavy;
            lblDepartment.Location = new Point(18, 40);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.TabIndex = 2;
            lblDepartment.Text = "ICT Department";

            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = creamCanvas;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(224, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1056, 780);
            pnlContent.TabIndex = 1;

            // 
            // tmrClock
            // 
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;

            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = creamCanvas;
            ClientSize = new Size(1280, 780);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 700);
            Name = "frmMain";
            Text = "BOOKLAT — Library Management, Cataloging & Archive System";
            Load += frmMain_Load;
            FormClosed += frmMain_FormClosed;

            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlSidebarFooter.ResumeLayout(false);
            pnlSidebarFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblBrandTitle;
        private Label lblBrandSub;
        private Label lblCampusBadge;
        private Button btnDashboard;
        private Button btnBrowse;
        private Button btnScan;
        private Button btnReturn;
        private Button btnManage;
        private Panel pnlSidebarFooter;
        private Label lblFooterDivider;
        private Label lblDateTime;
        private Label lblDepartment;
        private Panel pnlContent;
        private System.Windows.Forms.Timer tmrClock;
    }
}