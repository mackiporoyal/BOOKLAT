#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManage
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblEyebrow = new Label();
            lblPageTitle = new Label();
            lblPermissionBadge = new Label();
            pnlTabBar = new Panel();
            btnTabBooksThesis = new Button();
            btnTabUsers = new Button();
            btnTabRequests = new Button();
            btnTabReports = new Button();
            btnTabActivityLog = new Button();
            pnlTabBottomBorder = new Panel();
            pnlSubViewHost = new Panel();

            pnlHeader.SuspendLayout();
            pnlTabBar.SuspendLayout();
            SuspendLayout();

            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(250, 246, 238);
            pnlHeader.Controls.Add(lblPermissionBadge);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(lblEyebrow);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1060, 96);
            pnlHeader.TabIndex = 0;

            //
            // lblEyebrow
            //
            lblEyebrow.AutoSize = true;
            lblEyebrow.Font = new Font("Segoe UI", 9F);
            lblEyebrow.ForeColor = Color.FromArgb(95, 108, 128);
            lblEyebrow.Location = new Point(36, 20);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.TabIndex = 0;
            lblEyebrow.Text = "Library administration";

            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblPageTitle.Location = new Point(34, 42);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Manage";

            //
            // lblPermissionBadge
            //
            lblPermissionBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPermissionBadge.AutoSize = true;
            lblPermissionBadge.BackColor = Color.FromArgb(16, 35, 72);
            lblPermissionBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPermissionBadge.ForeColor = Color.White;
            lblPermissionBadge.Location = new Point(724, 44);
            lblPermissionBadge.Name = "lblPermissionBadge";
            lblPermissionBadge.Padding = new Padding(12, 8, 12, 8);
            lblPermissionBadge.TabIndex = 2;
            lblPermissionBadge.Text = "●  bSales · Librarian · Permission confirmed";
            lblPermissionBadge.UseMnemonic = false;

            //
            // pnlTabBar
            //
            pnlTabBar.BackColor = Color.FromArgb(250, 246, 238);
            pnlTabBar.Controls.Add(pnlTabBottomBorder);
            pnlTabBar.Controls.Add(btnTabActivityLog);
            pnlTabBar.Controls.Add(btnTabReports);
            pnlTabBar.Controls.Add(btnTabRequests);
            pnlTabBar.Controls.Add(btnTabUsers);
            pnlTabBar.Controls.Add(btnTabBooksThesis);
            pnlTabBar.Dock = DockStyle.Top;
            pnlTabBar.Location = new Point(0, 96);
            pnlTabBar.Name = "pnlTabBar";
            pnlTabBar.Size = new Size(1060, 44);
            pnlTabBar.TabIndex = 1;

            //
            // btnTabBooksThesis
            //
            btnTabBooksThesis.BackColor = Color.FromArgb(16, 35, 72);
            btnTabBooksThesis.Cursor = Cursors.Hand;
            btnTabBooksThesis.FlatAppearance.BorderSize = 0;
            btnTabBooksThesis.FlatStyle = FlatStyle.Flat;
            btnTabBooksThesis.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnTabBooksThesis.ForeColor = Color.White;
            btnTabBooksThesis.Location = new Point(36, 4);
            btnTabBooksThesis.Name = "btnTabBooksThesis";
            btnTabBooksThesis.Size = new Size(134, 39);
            btnTabBooksThesis.TabIndex = 0;
            btnTabBooksThesis.Text = "Books & Thesis";
            btnTabBooksThesis.UseMnemonic = false;
            btnTabBooksThesis.UseVisualStyleBackColor = false;

            //
            // btnTabUsers
            //
            btnTabUsers.BackColor = Color.FromArgb(244, 240, 232);
            btnTabUsers.Cursor = Cursors.Hand;
            btnTabUsers.FlatAppearance.BorderSize = 0;
            btnTabUsers.FlatStyle = FlatStyle.Flat;
            btnTabUsers.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnTabUsers.ForeColor = Color.FromArgb(16, 35, 72);
            btnTabUsers.Location = new Point(174, 4);
            btnTabUsers.Name = "btnTabUsers";
            btnTabUsers.Size = new Size(86, 39);
            btnTabUsers.TabIndex = 1;
            btnTabUsers.Text = "Users";
            btnTabUsers.UseMnemonic = false;
            btnTabUsers.UseVisualStyleBackColor = false;

            //
            // btnTabRequests
            //
            btnTabRequests.BackColor = Color.FromArgb(244, 240, 232);
            btnTabRequests.Cursor = Cursors.Hand;
            btnTabRequests.FlatAppearance.BorderSize = 0;
            btnTabRequests.FlatStyle = FlatStyle.Flat;
            btnTabRequests.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnTabRequests.ForeColor = Color.FromArgb(16, 35, 72);
            btnTabRequests.Location = new Point(264, 4);
            btnTabRequests.Name = "btnTabRequests";
            btnTabRequests.Size = new Size(122, 39);
            btnTabRequests.TabIndex = 2;
            btnTabRequests.Text = "Requests  4";
            btnTabRequests.UseMnemonic = false;
            btnTabRequests.UseVisualStyleBackColor = false;

            //
            // btnTabReports
            //
            btnTabReports.BackColor = Color.FromArgb(244, 240, 232);
            btnTabReports.Cursor = Cursors.Hand;
            btnTabReports.FlatAppearance.BorderSize = 0;
            btnTabReports.FlatStyle = FlatStyle.Flat;
            btnTabReports.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnTabReports.ForeColor = Color.FromArgb(16, 35, 72);
            btnTabReports.Location = new Point(390, 4);
            btnTabReports.Name = "btnTabReports";
            btnTabReports.Size = new Size(98, 39);
            btnTabReports.TabIndex = 3;
            btnTabReports.Text = "Reports";
            btnTabReports.UseMnemonic = false;
            btnTabReports.UseVisualStyleBackColor = false;

            //
            // btnTabActivityLog
            //
            btnTabActivityLog.BackColor = Color.FromArgb(244, 240, 232);
            btnTabActivityLog.Cursor = Cursors.Hand;
            btnTabActivityLog.FlatAppearance.BorderSize = 0;
            btnTabActivityLog.FlatStyle = FlatStyle.Flat;
            btnTabActivityLog.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnTabActivityLog.ForeColor = Color.FromArgb(16, 35, 72);
            btnTabActivityLog.Location = new Point(492, 4);
            btnTabActivityLog.Name = "btnTabActivityLog";
            btnTabActivityLog.Size = new Size(116, 39);
            btnTabActivityLog.TabIndex = 4;
            btnTabActivityLog.Text = "Activity Log";
            btnTabActivityLog.UseMnemonic = false;
            btnTabActivityLog.UseVisualStyleBackColor = false;

            //
            // pnlTabBottomBorder
            //
            pnlTabBottomBorder.BackColor = Color.FromArgb(215, 210, 198);
            pnlTabBottomBorder.Dock = DockStyle.Bottom;
            pnlTabBottomBorder.Location = new Point(0, 43);
            pnlTabBottomBorder.Name = "pnlTabBottomBorder";
            pnlTabBottomBorder.Size = new Size(1060, 1);
            pnlTabBottomBorder.TabIndex = 5;

            //
            // pnlSubViewHost
            //
            pnlSubViewHost.AutoScroll = true;
            pnlSubViewHost.BackColor = Color.FromArgb(250, 246, 238);
            pnlSubViewHost.Dock = DockStyle.Fill;
            pnlSubViewHost.Location = new Point(0, 140);
            pnlSubViewHost.Name = "pnlSubViewHost";
            pnlSubViewHost.Size = new Size(1060, 660);
            pnlSubViewHost.TabIndex = 2;

            //
            // ucManage
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlSubViewHost);
            Controls.Add(pnlTabBar);
            Controls.Add(pnlHeader);
            Name = "ucManage";
            Size = new Size(1060, 800);

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlTabBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblEyebrow;
        private Label lblPageTitle;
        private Label lblPermissionBadge;
        private Panel pnlTabBar;
        private Button btnTabBooksThesis;
        private Button btnTabUsers;
        private Button btnTabRequests;
        private Button btnTabReports;
        private Button btnTabActivityLog;
        private Panel pnlTabBottomBorder;
        private Panel pnlSubViewHost;
    }
}