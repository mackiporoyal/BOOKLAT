#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageUsers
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
            pnlSearchUserCard = new Panel();
            lblSearchHeader = new Label();
            lblSearchQueryCaption = new Label();
            txtSearchUser = new TextBox();
            btnSearchUser = new Button();
            lblProfileCaption = new Label();
            lblUserFullName = new Label();
            lblUserSubInfo = new Label();
            lblRoleStatusCaption = new Label();
            lblRoleBadge = new Label();
            lblRegisteredLabel = new Label();
            lblCreditCaption = new Label();
            lblCreditScore = new Label();
            lblEmailStatusCaption = new Label();
            lblEmailVerified = new Label();
            lblEditNameCaption = new Label();
            txtEditName = new TextBox();
            lblEditEmailCaption = new Label();
            txtEditEmail = new TextBox();
            btnConfirmUpdate = new Button();

            pnlBorrowingCard = new Panel();
            lblBorrowingHeader = new Label();
            lblBorrowingSub = new Label();
            dgvBorrowing = new DataGridView();

            pnlAddUserCard = new Panel();
            lblAddUserHeader = new Label();
            lblAddIdCaption = new Label();
            txtAddIdNo = new TextBox();
            lblLastNameCaption = new Label();
            txtLastName = new TextBox();
            lblFirstNameCaption = new Label();
            txtFirstName = new TextBox();
            lblAddEmailCaption = new Label();
            txtAddEmail = new TextBox();
            lblRoleCaption = new Label();
            cmbRole = new ComboBox();
            lblOtpCaption = new Label();
            txtOtpCode = new TextBox();
            btnSendOtp = new Button();
            lblOtpStatus = new Label();
            btnVerifyAddUser = new Button();

            pnlDeactivateCard = new Panel();
            lblDeactivateHeader = new Label();
            lblDeactivateBody = new Label();
            btnConfirmDeletion = new Button();

            pnlSearchUserCard.SuspendLayout();
            pnlBorrowingCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowing).BeginInit();
            pnlAddUserCard.SuspendLayout();
            pnlDeactivateCard.SuspendLayout();
            SuspendLayout();

            Font capFont = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            Color capColor = Color.FromArgb(95, 108, 128);
            Color navy = Color.FromArgb(16, 35, 72);

            //
            // pnlSearchUserCard (Left Top)
            //
            pnlSearchUserCard.BackColor = Color.White;
            pnlSearchUserCard.Controls.Add(btnConfirmUpdate);
            pnlSearchUserCard.Controls.Add(txtEditEmail);
            pnlSearchUserCard.Controls.Add(lblEditEmailCaption);
            pnlSearchUserCard.Controls.Add(txtEditName);
            pnlSearchUserCard.Controls.Add(lblEditNameCaption);
            pnlSearchUserCard.Controls.Add(lblEmailVerified);
            pnlSearchUserCard.Controls.Add(lblEmailStatusCaption);
            pnlSearchUserCard.Controls.Add(lblCreditScore);
            pnlSearchUserCard.Controls.Add(lblCreditCaption);
            pnlSearchUserCard.Controls.Add(lblRegisteredLabel);
            pnlSearchUserCard.Controls.Add(lblRoleBadge);
            pnlSearchUserCard.Controls.Add(lblRoleStatusCaption);
            pnlSearchUserCard.Controls.Add(lblUserSubInfo);
            pnlSearchUserCard.Controls.Add(lblUserFullName);
            pnlSearchUserCard.Controls.Add(lblProfileCaption);
            pnlSearchUserCard.Controls.Add(btnSearchUser);
            pnlSearchUserCard.Controls.Add(txtSearchUser);
            pnlSearchUserCard.Controls.Add(lblSearchQueryCaption);
            pnlSearchUserCard.Controls.Add(lblSearchHeader);
            pnlSearchUserCard.Location = new Point(28, 16);
            pnlSearchUserCard.Name = "pnlSearchUserCard";
            pnlSearchUserCard.Size = new Size(654, 294);
            pnlSearchUserCard.TabIndex = 0;

            lblSearchHeader.AutoSize = true;
            lblSearchHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblSearchHeader.ForeColor = navy;
            lblSearchHeader.Location = new Point(22, 18);
            lblSearchHeader.Name = "lblSearchHeader";
            lblSearchHeader.Text = "Search user";

            lblSearchQueryCaption.AutoSize = true;
            lblSearchQueryCaption.Font = capFont;
            lblSearchQueryCaption.ForeColor = capColor;
            lblSearchQueryCaption.Location = new Point(22, 52);
            lblSearchQueryCaption.Name = "lblSearchQueryCaption";
            lblSearchQueryCaption.Text = "ID NO. OR NAME";

            txtSearchUser.BorderStyle = BorderStyle.FixedSingle;
            txtSearchUser.Font = new Font("Segoe UI", 9.5F);
            txtSearchUser.ForeColor = navy;
            txtSearchUser.Location = new Point(22, 70);
            txtSearchUser.Name = "txtSearchUser";
            txtSearchUser.PlaceholderText = "Search ID number or full name...";
            txtSearchUser.Size = new Size(292, 28);
            txtSearchUser.Text = "2026-00123";

            btnSearchUser.BackColor = navy;
            btnSearchUser.Cursor = Cursors.Hand;
            btnSearchUser.FlatAppearance.BorderSize = 0;
            btnSearchUser.FlatStyle = FlatStyle.Flat;
            btnSearchUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearchUser.ForeColor = Color.White;
            btnSearchUser.Location = new Point(326, 68);
            btnSearchUser.Name = "btnSearchUser";
            btnSearchUser.Size = new Size(306, 32);
            btnSearchUser.Text = "Search";
            btnSearchUser.UseVisualStyleBackColor = false;

            lblProfileCaption.AutoSize = true;
            lblProfileCaption.Font = capFont;
            lblProfileCaption.ForeColor = capColor;
            lblProfileCaption.Location = new Point(22, 112);
            lblProfileCaption.Name = "lblProfileCaption";
            lblProfileCaption.Text = "PROFILE";

            lblUserFullName.AutoSize = true;
            lblUserFullName.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblUserFullName.ForeColor = navy;
            lblUserFullName.Location = new Point(22, 130);
            lblUserFullName.Name = "lblUserFullName";
            lblUserFullName.Text = "Juan Dela Cruz";

            lblUserSubInfo.AutoSize = true;
            lblUserSubInfo.Font = new Font("Segoe UI", 8.5F);
            lblUserSubInfo.ForeColor = capColor;
            lblUserSubInfo.Location = new Point(22, 152);
            lblUserSubInfo.Name = "lblUserSubInfo";
            lblUserSubInfo.Text = "2026-00123 · juan@email.com";

            lblRoleStatusCaption.AutoSize = true;
            lblRoleStatusCaption.Font = capFont;
            lblRoleStatusCaption.ForeColor = capColor;
            lblRoleStatusCaption.Location = new Point(204, 112);
            lblRoleStatusCaption.Name = "lblRoleStatusCaption";
            lblRoleStatusCaption.Text = "ROLE · STATUS";

            lblRoleBadge.AutoSize = true;
            lblRoleBadge.BackColor = Color.FromArgb(234, 240, 250);
            lblRoleBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblRoleBadge.ForeColor = navy;
            lblRoleBadge.Location = new Point(204, 132);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Padding = new Padding(6, 2, 6, 2);
            lblRoleBadge.Text = "Student";

            lblRegisteredLabel.AutoSize = true;
            lblRegisteredLabel.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblRegisteredLabel.ForeColor = Color.FromArgb(24, 128, 68);
            lblRegisteredLabel.Location = new Point(264, 134);
            lblRegisteredLabel.Name = "lblRegisteredLabel";
            lblRegisteredLabel.Text = "Registered";

            lblCreditCaption.AutoSize = true;
            lblCreditCaption.Font = capFont;
            lblCreditCaption.ForeColor = capColor;
            lblCreditCaption.Location = new Point(362, 112);
            lblCreditCaption.Name = "lblCreditCaption";
            lblCreditCaption.Text = "CREDIT SCORE";

            lblCreditScore.AutoSize = true;
            lblCreditScore.Font = new Font("Segoe UI", 8.75F);
            lblCreditScore.ForeColor = navy;
            lblCreditScore.Location = new Point(362, 134);
            lblCreditScore.Name = "lblCreditScore";
            lblCreditScore.Text = "92 · Good standing";

            lblEmailStatusCaption.AutoSize = true;
            lblEmailStatusCaption.Font = capFont;
            lblEmailStatusCaption.ForeColor = capColor;
            lblEmailStatusCaption.Location = new Point(512, 112);
            lblEmailStatusCaption.Name = "lblEmailStatusCaption";
            lblEmailStatusCaption.Text = "EMAIL";

            lblEmailVerified.AutoSize = true;
            lblEmailVerified.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblEmailVerified.ForeColor = Color.FromArgb(24, 128, 68);
            lblEmailVerified.Location = new Point(512, 134);
            lblEmailVerified.Name = "lblEmailVerified";
            lblEmailVerified.Text = "Verified";

            lblEditNameCaption.AutoSize = true;
            lblEditNameCaption.Font = capFont;
            lblEditNameCaption.ForeColor = capColor;
            lblEditNameCaption.Location = new Point(22, 192);
            lblEditNameCaption.Name = "lblEditNameCaption";
            lblEditNameCaption.Text = "NAME";

            txtEditName.BorderStyle = BorderStyle.FixedSingle;
            txtEditName.Font = new Font("Segoe UI", 9F);
            txtEditName.ForeColor = navy;
            txtEditName.Location = new Point(22, 210);
            txtEditName.Name = "txtEditName";
            txtEditName.Size = new Size(184, 28);
            txtEditName.Text = "Juan Dela Cruz";

            lblEditEmailCaption.AutoSize = true;
            lblEditEmailCaption.Font = capFont;
            lblEditEmailCaption.ForeColor = capColor;
            lblEditEmailCaption.Location = new Point(218, 192);
            lblEditEmailCaption.Name = "lblEditEmailCaption";
            lblEditEmailCaption.Text = "EMAIL";

            txtEditEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEditEmail.Font = new Font("Segoe UI", 9F);
            txtEditEmail.ForeColor = navy;
            txtEditEmail.Location = new Point(218, 210);
            txtEditEmail.Name = "txtEditEmail";
            txtEditEmail.Size = new Size(184, 28);
            txtEditEmail.Text = "juan@email.com";

            btnConfirmUpdate.BackColor = navy;
            btnConfirmUpdate.Cursor = Cursors.Hand;
            btnConfirmUpdate.FlatAppearance.BorderSize = 0;
            btnConfirmUpdate.FlatStyle = FlatStyle.Flat;
            btnConfirmUpdate.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmUpdate.ForeColor = Color.White;
            btnConfirmUpdate.Location = new Point(414, 208);
            btnConfirmUpdate.Name = "btnConfirmUpdate";
            btnConfirmUpdate.Size = new Size(218, 32);
            btnConfirmUpdate.Text = "Confirm update";
            btnConfirmUpdate.UseVisualStyleBackColor = false;

            //
            // pnlBorrowingCard (Left Bottom)
            //
            pnlBorrowingCard.BackColor = Color.White;
            pnlBorrowingCard.Controls.Add(dgvBorrowing);
            pnlBorrowingCard.Controls.Add(lblBorrowingSub);
            pnlBorrowingCard.Controls.Add(lblBorrowingHeader);
            pnlBorrowingCard.Location = new Point(28, 326);
            pnlBorrowingCard.Name = "pnlBorrowingCard";
            pnlBorrowingCard.Size = new Size(654, 268);
            pnlBorrowingCard.TabIndex = 1;

            lblBorrowingHeader.AutoSize = true;
            lblBorrowingHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblBorrowingHeader.ForeColor = navy;
            lblBorrowingHeader.Location = new Point(22, 18);
            lblBorrowingHeader.Name = "lblBorrowingHeader";
            lblBorrowingHeader.Text = "Borrowing records";

            lblBorrowingSub.AutoSize = true;
            lblBorrowingSub.Font = new Font("Segoe UI", 8.25F);
            lblBorrowingSub.ForeColor = capColor;
            lblBorrowingSub.Location = new Point(22, 42);
            lblBorrowingSub.Name = "lblBorrowingSub";
            lblBorrowingSub.Text = "Active loans, due dates, return status, and penalties for the selected user.";

            dgvBorrowing.AllowUserToAddRows = false;
            dgvBorrowing.AllowUserToDeleteRows = false;
            dgvBorrowing.AllowUserToResizeColumns = false;
            dgvBorrowing.AllowUserToResizeRows = false;
            dgvBorrowing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowing.BackgroundColor = Color.White;
            dgvBorrowing.BorderStyle = BorderStyle.FixedSingle;
            dgvBorrowing.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBorrowing.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvBorrowing.ColumnHeadersHeight = 32;
            dgvBorrowing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBorrowing.EnableHeadersVisualStyles = false;
            dgvBorrowing.Font = new Font("Segoe UI", 8.75F);
            dgvBorrowing.GridColor = Color.FromArgb(215, 210, 198);
            dgvBorrowing.Location = new Point(22, 68);
            dgvBorrowing.MultiSelect = false;
            dgvBorrowing.Name = "dgvBorrowing";
            dgvBorrowing.ReadOnly = true;
            dgvBorrowing.RowHeadersVisible = false;
            dgvBorrowing.RowTemplate.Height = 36;
            dgvBorrowing.ScrollBars = ScrollBars.Vertical;
            dgvBorrowing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowing.Size = new Size(610, 178);
            dgvBorrowing.TabIndex = 2;

            //
            // pnlAddUserCard (Right Top)
            //
            pnlAddUserCard.BackColor = Color.White;
            pnlAddUserCard.Controls.Add(btnVerifyAddUser);
            pnlAddUserCard.Controls.Add(lblOtpStatus);
            pnlAddUserCard.Controls.Add(btnSendOtp);
            pnlAddUserCard.Controls.Add(txtOtpCode);
            pnlAddUserCard.Controls.Add(lblOtpCaption);
            pnlAddUserCard.Controls.Add(cmbRole);
            pnlAddUserCard.Controls.Add(lblRoleCaption);
            pnlAddUserCard.Controls.Add(txtAddEmail);
            pnlAddUserCard.Controls.Add(lblAddEmailCaption);
            pnlAddUserCard.Controls.Add(txtFirstName);
            pnlAddUserCard.Controls.Add(lblFirstNameCaption);
            pnlAddUserCard.Controls.Add(txtLastName);
            pnlAddUserCard.Controls.Add(lblLastNameCaption);
            pnlAddUserCard.Controls.Add(txtAddIdNo);
            pnlAddUserCard.Controls.Add(lblAddIdCaption);
            pnlAddUserCard.Controls.Add(lblAddUserHeader);
            pnlAddUserCard.Location = new Point(700, 16);
            pnlAddUserCard.Name = "pnlAddUserCard";
            pnlAddUserCard.Size = new Size(318, 466);
            pnlAddUserCard.TabIndex = 2;

            lblAddUserHeader.AutoSize = true;
            lblAddUserHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAddUserHeader.ForeColor = navy;
            lblAddUserHeader.Location = new Point(20, 18);
            lblAddUserHeader.Name = "lblAddUserHeader";
            lblAddUserHeader.Text = "Add user";

            lblAddIdCaption.AutoSize = true;
            lblAddIdCaption.Font = capFont;
            lblAddIdCaption.ForeColor = capColor;
            lblAddIdCaption.Location = new Point(20, 52);
            lblAddIdCaption.Name = "lblAddIdCaption";
            lblAddIdCaption.Text = "ID NO.";

            txtAddIdNo.BorderStyle = BorderStyle.FixedSingle;
            txtAddIdNo.Font = new Font("Segoe UI", 9F);
            txtAddIdNo.ForeColor = navy;
            txtAddIdNo.Location = new Point(20, 70);
            txtAddIdNo.Name = "txtAddIdNo";
            txtAddIdNo.Size = new Size(278, 26);

            lblLastNameCaption.AutoSize = true;
            lblLastNameCaption.Font = capFont;
            lblLastNameCaption.ForeColor = capColor;
            lblLastNameCaption.Location = new Point(20, 104);
            lblLastNameCaption.Name = "lblLastNameCaption";
            lblLastNameCaption.Text = "LAST NAME";

            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 9F);
            txtLastName.ForeColor = navy;
            txtLastName.Location = new Point(20, 122);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(278, 26);

            lblFirstNameCaption.AutoSize = true;
            lblFirstNameCaption.Font = capFont;
            lblFirstNameCaption.ForeColor = capColor;
            lblFirstNameCaption.Location = new Point(20, 156);
            lblFirstNameCaption.Name = "lblFirstNameCaption";
            lblFirstNameCaption.Text = "FIRST NAME";

            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 9F);
            txtFirstName.ForeColor = navy;
            txtFirstName.Location = new Point(20, 174);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(278, 26);

            lblAddEmailCaption.AutoSize = true;
            lblAddEmailCaption.Font = capFont;
            lblAddEmailCaption.ForeColor = capColor;
            lblAddEmailCaption.Location = new Point(20, 208);
            lblAddEmailCaption.Name = "lblAddEmailCaption";
            lblAddEmailCaption.Text = "EMAIL";

            txtAddEmail.BorderStyle = BorderStyle.FixedSingle;
            txtAddEmail.Font = new Font("Segoe UI", 9F);
            txtAddEmail.ForeColor = navy;
            txtAddEmail.Location = new Point(20, 226);
            txtAddEmail.Name = "txtAddEmail";
            txtAddEmail.Size = new Size(278, 26);

            lblRoleCaption.AutoSize = true;
            lblRoleCaption.Font = capFont;
            lblRoleCaption.ForeColor = capColor;
            lblRoleCaption.Location = new Point(20, 260);
            lblRoleCaption.Name = "lblRoleCaption";
            lblRoleCaption.Text = "ROLE";

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 9F);
            cmbRole.ForeColor = navy;
            cmbRole.Items.AddRange(new object[] { "Student", "Faculty", "Librarian" });
            cmbRole.SelectedIndex = 0;
            cmbRole.Location = new Point(20, 278);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(278, 26);

            lblOtpCaption.AutoSize = true;
            lblOtpCaption.Font = capFont;
            lblOtpCaption.ForeColor = capColor;
            lblOtpCaption.Location = new Point(20, 312);
            lblOtpCaption.Name = "lblOtpCaption";
            lblOtpCaption.Text = "OTP CODE";

            txtOtpCode.BorderStyle = BorderStyle.FixedSingle;
            txtOtpCode.Font = new Font("Segoe UI", 9F);
            txtOtpCode.ForeColor = navy;
            txtOtpCode.Location = new Point(20, 330);
            txtOtpCode.MaxLength = 6;
            txtOtpCode.Name = "txtOtpCode";
            txtOtpCode.PlaceholderText = "6 digits";
            txtOtpCode.Size = new Size(138, 28);

            btnSendOtp.BackColor = Color.White;
            btnSendOtp.Cursor = Cursors.Hand;
            btnSendOtp.FlatAppearance.BorderColor = navy;
            btnSendOtp.FlatAppearance.BorderSize = 1;
            btnSendOtp.FlatStyle = FlatStyle.Flat;
            btnSendOtp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSendOtp.ForeColor = navy;
            btnSendOtp.Location = new Point(166, 329);
            btnSendOtp.Name = "btnSendOtp";
            btnSendOtp.Size = new Size(132, 30);
            btnSendOtp.Text = "Send OTP";
            btnSendOtp.UseVisualStyleBackColor = false;

            lblOtpStatus.AutoSize = true;
            lblOtpStatus.Font = new Font("Segoe UI", 8F);
            lblOtpStatus.ForeColor = capColor;
            lblOtpStatus.Location = new Point(20, 364);
            lblOtpStatus.Name = "lblOtpStatus";
            lblOtpStatus.Text = "Enter email and request a 6-digit OTP.";

            btnVerifyAddUser.BackColor = navy;
            btnVerifyAddUser.Cursor = Cursors.Hand;
            btnVerifyAddUser.FlatAppearance.BorderSize = 0;
            btnVerifyAddUser.FlatStyle = FlatStyle.Flat;
            btnVerifyAddUser.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnVerifyAddUser.ForeColor = Color.White;
            btnVerifyAddUser.Location = new Point(20, 392);
            btnVerifyAddUser.Name = "btnVerifyAddUser";
            btnVerifyAddUser.Size = new Size(278, 38);
            btnVerifyAddUser.Text = "Verify & add user";
            btnVerifyAddUser.UseVisualStyleBackColor = false;

            //
            // pnlDeactivateCard (Right Bottom)
            //
            pnlDeactivateCard.BackColor = Color.White;
            pnlDeactivateCard.Controls.Add(btnConfirmDeletion);
            pnlDeactivateCard.Controls.Add(lblDeactivateBody);
            pnlDeactivateCard.Controls.Add(lblDeactivateHeader);
            pnlDeactivateCard.Location = new Point(700, 498);
            pnlDeactivateCard.Name = "pnlDeactivateCard";
            pnlDeactivateCard.Size = new Size(318, 192);
            pnlDeactivateCard.TabIndex = 3;

            lblDeactivateHeader.AutoSize = true;
            lblDeactivateHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblDeactivateHeader.ForeColor = navy;
            lblDeactivateHeader.Location = new Point(20, 18);
            lblDeactivateHeader.Name = "lblDeactivateHeader";
            lblDeactivateHeader.Text = "Deactivate user";

            lblDeactivateBody.AutoSize = true;
            lblDeactivateBody.Font = new Font("Segoe UI", 8.5F);
            lblDeactivateBody.ForeColor = capColor;
            lblDeactivateBody.Location = new Point(20, 52);
            lblDeactivateBody.MaximumSize = new Size(278, 0);
            lblDeactivateBody.Name = "lblDeactivateBody";
            lblDeactivateBody.Text =
                "• 0 unreturned books required (1 unreturned blocks deactivation)\r\n" +
                "• ₱0.00 pending penalties required (₱20.00 pending blocks deactivation)";

            btnConfirmDeletion.BackColor = Color.FromArgb(182, 54, 42);
            btnConfirmDeletion.Cursor = Cursors.Hand;
            btnConfirmDeletion.FlatAppearance.BorderSize = 0;
            btnConfirmDeletion.FlatStyle = FlatStyle.Flat;
            btnConfirmDeletion.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmDeletion.ForeColor = Color.White;
            btnConfirmDeletion.Location = new Point(20, 134);
            btnConfirmDeletion.Name = "btnConfirmDeletion";
            btnConfirmDeletion.Size = new Size(278, 36);
            btnConfirmDeletion.Text = "Confirm deletion";
            btnConfirmDeletion.UseVisualStyleBackColor = false;

            //
            // ucManageUsers
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlDeactivateCard);
            Controls.Add(pnlAddUserCard);
            Controls.Add(pnlBorrowingCard);
            Controls.Add(pnlSearchUserCard);
            Name = "ucManageUsers";
            Size = new Size(1048, 718);

            pnlSearchUserCard.ResumeLayout(false);
            pnlSearchUserCard.PerformLayout();
            pnlBorrowingCard.ResumeLayout(false);
            pnlBorrowingCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowing).EndInit();
            pnlAddUserCard.ResumeLayout(false);
            pnlAddUserCard.PerformLayout();
            pnlDeactivateCard.ResumeLayout(false);
            pnlDeactivateCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSearchUserCard;
        private Label lblSearchHeader;
        private Label lblSearchQueryCaption;
        private TextBox txtSearchUser;
        private Button btnSearchUser;
        private Label lblProfileCaption;
        private Label lblUserFullName;
        private Label lblUserSubInfo;
        private Label lblRoleStatusCaption;
        private Label lblRoleBadge;
        private Label lblRegisteredLabel;
        private Label lblCreditCaption;
        private Label lblCreditScore;
        private Label lblEmailStatusCaption;
        private Label lblEmailVerified;
        private Label lblEditNameCaption;
        private TextBox txtEditName;
        private Label lblEditEmailCaption;
        private TextBox txtEditEmail;
        private Button btnConfirmUpdate;

        private Panel pnlBorrowingCard;
        private Label lblBorrowingHeader;
        private Label lblBorrowingSub;
        private DataGridView dgvBorrowing;

        private Panel pnlAddUserCard;
        private Label lblAddUserHeader;
        private Label lblAddIdCaption;
        private TextBox txtAddIdNo;
        private Label lblLastNameCaption;
        private TextBox txtLastName;
        private Label lblFirstNameCaption;
        private TextBox txtFirstName;
        private Label lblAddEmailCaption;
        private TextBox txtAddEmail;
        private Label lblRoleCaption;
        private ComboBox cmbRole;
        private Label lblOtpCaption;
        private TextBox txtOtpCode;
        private Button btnSendOtp;
        private Label lblOtpStatus;
        private Button btnVerifyAddUser;

        private Panel pnlDeactivateCard;
        private Label lblDeactivateHeader;
        private Label lblDeactivateBody;
        private Button btnConfirmDeletion;
    }
}