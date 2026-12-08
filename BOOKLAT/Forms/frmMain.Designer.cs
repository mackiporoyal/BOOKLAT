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
            pnlSidebar = new Panel();
            pnlSidebarFooter = new Panel();
            lblDepartment = new Label();
            lblDateTime = new Label();
            lblFooterDivider = new Label();
            btnManage = new Button();
            btnReturn = new Button();
            btnScan = new Button();
            btnBrowse = new Button();
            btnDashboard = new Button();
            lblCampusBadge = new Label();
            lblBrandSub = new Label();
            lblBrandTitle = new Label();
            pnlContent = new Panel();
            tmrClock = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlSidebarFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(16, 35, 72);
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
            // pnlSidebarFooter
            // 
            pnlSidebarFooter.BackColor = Color.FromArgb(16, 35, 72);
            pnlSidebarFooter.Controls.Add(lblDepartment);
            pnlSidebarFooter.Controls.Add(lblDateTime);
            pnlSidebarFooter.Controls.Add(lblFooterDivider);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(0, 704);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Size = new Size(224, 76);
            pnlSidebarFooter.TabIndex = 8;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 8F);
            lblDepartment.ForeColor = Color.FromArgb(198, 210, 232);
            lblDepartment.Location = new Point(18, 40);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(86, 13);
            lblDepartment.TabIndex = 2;
            lblDepartment.Text = "ICT Department";
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblDateTime.ForeColor = Color.White;
            lblDateTime.Location = new Point(18, 20);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(91, 13);
            lblDateTime.TabIndex = 1;
            lblDateTime.Text = "Thu, Dec 3, 2026";
            // 
            // lblFooterDivider
            // 
            lblFooterDivider.BackColor = Color.FromArgb(42, 65, 112);
            lblFooterDivider.Location = new Point(18, 8);
            lblFooterDivider.Name = "lblFooterDivider";
            lblFooterDivider.Size = new Size(188, 1);
            lblFooterDivider.TabIndex = 0;
            // 
            // btnManage
            // 
            btnManage.BackColor = Color.FromArgb(16, 35, 72);
            btnManage.FlatAppearance.BorderSize = 0;
            btnManage.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 65, 112);
            btnManage.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 65, 112);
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
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(16, 35, 72);
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 65, 112);
            btnReturn.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 65, 112);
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
            // 
            // btnScan
            // 
            btnScan.BackColor = Color.FromArgb(16, 35, 72);
            btnScan.FlatAppearance.BorderSize = 0;
            btnScan.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 65, 112);
            btnScan.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 65, 112);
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
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.FromArgb(16, 35, 72);
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 65, 112);
            btnBrowse.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 65, 112);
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
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(250, 246, 238);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(250, 246, 238);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 246, 238);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(16, 35, 72);
            btnDashboard.Location = new Point(18, 122);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(12, 0, 0, 0);
            btnDashboard.Size = new Size(188, 38);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblCampusBadge
            // 
            lblCampusBadge.AutoSize = true;
            lblCampusBadge.BackColor = Color.FromArgb(245, 184, 0);
            lblCampusBadge.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblCampusBadge.ForeColor = Color.FromArgb(16, 35, 72);
            lblCampusBadge.Location = new Point(20, 74);
            lblCampusBadge.Name = "lblCampusBadge";
            lblCampusBadge.Padding = new Padding(7, 2, 7, 2);
            lblCampusBadge.Size = new Size(87, 16);
            lblCampusBadge.TabIndex = 2;
            lblCampusBadge.Text = "STI BALAGTAS";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8F);
            lblBrandSub.ForeColor = Color.FromArgb(198, 210, 232);
            lblBrandSub.Location = new Point(20, 52);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(182, 13);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Library Cataloging & Archive System";
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Georgia", 16.5F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(18, 22);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(130, 27);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "BOOKLAT";
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = Color.FromArgb(250, 246, 238);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(224, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1056, 780);
            pnlContent.TabIndex = 1;
            // 
            // tmrClock
            // 
            tmrClock.Interval = 1000;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            ClientSize = new Size(1280, 780);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 700);
            Name = "frmMain";
            Text = "BOOKLAT — Library Management, Cataloging & Archive System";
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