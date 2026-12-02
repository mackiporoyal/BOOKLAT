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

            pnlTopNav = new Panel();
            lblBrandTitle = new Label();
            lblCampusBadge = new Label();
            lblBrandSub = new Label();
            btnDashboard = new Button();
            btnBrowse = new Button();
            btnScan = new Button();
            btnReturn = new Button();
            btnManage = new Button();
            lblDateTime = new Label();
            pnlContent = new Panel();
            tmrClock = new System.Windows.Forms.Timer(components);

            pnlTopNav.SuspendLayout();
            SuspendLayout();

            // 
            // pnlTopNav
            // 
            pnlTopNav.BackColor = SystemColors.Window;
            pnlTopNav.BorderStyle = BorderStyle.FixedSingle;
            pnlTopNav.Controls.Add(lblDateTime);
            pnlTopNav.Controls.Add(btnManage);
            pnlTopNav.Controls.Add(btnReturn);
            pnlTopNav.Controls.Add(btnScan);
            pnlTopNav.Controls.Add(btnBrowse);
            pnlTopNav.Controls.Add(btnDashboard);
            pnlTopNav.Controls.Add(lblBrandSub);
            pnlTopNav.Controls.Add(lblCampusBadge);
            pnlTopNav.Controls.Add(lblBrandTitle);
            pnlTopNav.Dock = DockStyle.Top;
            pnlTopNav.Location = new Point(0, 0);
            pnlTopNav.Name = "pnlTopNav";
            pnlTopNav.Size = new Size(1220, 64);
            pnlTopNav.TabIndex = 0;

            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrandTitle.Location = new Point(24, 12);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "BOOKLAT";

            // 
            // lblCampusBadge
            // 
            lblCampusBadge.AutoSize = true;
            lblCampusBadge.BackColor = SystemColors.Control;
            lblCampusBadge.BorderStyle = BorderStyle.FixedSingle;
            lblCampusBadge.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblCampusBadge.Location = new Point(124, 16);
            lblCampusBadge.Name = "lblCampusBadge";
            lblCampusBadge.Padding = new Padding(6, 2, 6, 2);
            lblCampusBadge.TabIndex = 1;
            lblCampusBadge.Text = "STI BALAGTAS";

            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8F);
            lblBrandSub.Location = new Point(24, 38);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.TabIndex = 2;
            lblBrandSub.Text = "Library Cataloging & Archive System";

            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = SystemColors.Control;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDashboard.Location = new Point(360, 15);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(102, 34);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.Click += btnDashboard_Click;

            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = SystemColors.Window;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 9F);
            btnBrowse.Location = new Point(468, 15);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(84, 34);
            btnBrowse.TabIndex = 4;
            btnBrowse.Text = "Browse";
            btnBrowse.Click += btnBrowse_Click;

            // 
            // btnScan
            // 
            btnScan.BackColor = SystemColors.Window;
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.Font = new Font("Segoe UI", 9F);
            btnScan.Location = new Point(558, 15);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(102, 34);
            btnScan.TabIndex = 5;
            btnScan.Text = "Scan ISBN";
            btnScan.Click += btnScan_Click;

            // 
            // btnReturn
            // 
            btnReturn.BackColor = SystemColors.Window;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 9F);
            btnReturn.Location = new Point(666, 15);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(106, 34);
            btnReturn.TabIndex = 6;
            btnReturn.Text = "Return Book";
            btnReturn.Click += btnReturn_Click;

            // 
            // btnManage
            // 
            btnManage.BackColor = SystemColors.Window;
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Font = new Font("Segoe UI", 9F);
            btnManage.Location = new Point(778, 15);
            btnManage.Name = "btnManage";
            btnManage.Size = new Size(92, 34);
            btnManage.TabIndex = 7;
            btnManage.Text = "Manage";
            btnManage.Click += btnManage_Click;

            // 
            // lblDateTime
            // 
            lblDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDateTime.AutoSize = true;
            lblDateTime.BackColor = SystemColors.Control;
            lblDateTime.BorderStyle = BorderStyle.FixedSingle;
            lblDateTime.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDateTime.Location = new Point(986, 19);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Padding = new Padding(10, 5, 10, 5);
            lblDateTime.TabIndex = 8;
            lblDateTime.Text = "[Date & Time]";

            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = SystemColors.ControlLight;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1220, 676);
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
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopNav);
            MinimumSize = new Size(1024, 680);
            Name = "frmMain";
            Text = "BOOKLAT — Library Management, Cataloging & Archive System";
            Load += frmMain_Load;
            FormClosed += frmMain_FormClosed;

            pnlTopNav.ResumeLayout(false);
            pnlTopNav.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopNav;
        private Label lblBrandTitle;
        private Label lblCampusBadge;
        private Label lblBrandSub;
        private Button btnDashboard;
        private Button btnBrowse;
        private Button btnScan;
        private Button btnReturn;
        private Button btnManage;
        private Label lblDateTime;
        private Panel pnlContent;
        private System.Windows.Forms.Timer tmrClock;
    }
}