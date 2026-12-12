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
            lblBorrowingBody = new Label();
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
            btnVerifyAddUser = new Button();
            pnlDeactivateCard = new Panel();
            lblDeactivateHeader = new Label();
            lblDeactivateBody = new Label();
            btnConfirmDeletion = new Button();

            pnlSearchUserCard.SuspendLayout();
            pnlBorrowingCard.SuspendLayout();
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
            pnlSearchUserCard.Location = new Point(36, 20);
            pnlSearchUserCard.Size = new Size(642, 290);

            lblSearchHeader.AutoSize = true;
            lblSearchHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblSearchHeader.ForeColor = navy;
            lblSearchHeader.Location = new Point(22, 20);
            lblSearchHeader.Text = "Search user";

            lblSearchQueryCaption.AutoSize = true;
            lblSearchQueryCaption.Font = capFont;
            lblSearchQueryCaption.ForeColor = capColor;
            lblSearchQueryCaption.Location = new Point(22, 54);
            lblSearchQueryCaption.Text = "ID NO. OR NAME";

            txtSearchUser.BorderStyle = BorderStyle.FixedSingle;
            txtSearchUser.Font = new Font("Segoe UI", 9.5F);
            txtSearchUser.Location = new Point(22, 72);
            txtSearchUser.Size = new Size(274, 28);
            txtSearchUser.Text = "2026-00123";

            btnSearchUser.BackColor = navy;
            btnSearchUser.Cursor = Cursors.Hand;
            btnSearchUser.FlatAppearance.BorderSize = 0;
            btnSearchUser.FlatStyle = FlatStyle.Flat;
            btnSearchUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearchUser.ForeColor = Color.White;
            btnSearchUser.Location = new Point(312, 70);
            btnSearchUser.Size = new Size(308, 32);
            btnSearchUser.Text = "Search";
            btnSearchUser.UseVisualStyleBackColor = false;

            lblProfileCaption.AutoSize = true;
            lblProfileCaption.Font = capFont;
            lblProfileCaption.ForeColor = capColor;
            lblProfileCaption.Location = new Point(22, 114);
            lblProfileCaption.Text = "PROFILE";

            lblUserFullName.AutoSize = true;
            lblUserFullName.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblUserFullName.ForeColor = navy;
            lblUserFullName.Location = new Point(22, 132);
            lblUserFullName.Text = "Juan Dela Cruz";

            lblUserSubInfo.AutoSize = true;
            lblUserSubInfo.Font = new Font("Segoe UI", 8.5F);
            lblUserSubInfo.ForeColor = capColor;
            lblUserSubInfo.Location = new Point(22, 154);
            lblUserSubInfo.Text = "2026-00123 · juan@email.com";

            lblRoleStatusCaption.AutoSize = true;
            lblRoleStatusCaption.Font = capFont;
            lblRoleStatusCaption.ForeColor = capColor;
            lblRoleStatusCaption.Location = new Point(196, 114);
            lblRoleStatusCaption.Text = "ROLE · STATUS";

            lblRoleBadge.AutoSize = true;
            lblRoleBadge.BackColor = Color.FromArgb(234, 240, 250);
            lblRoleBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblRoleBadge.ForeColor = navy;
            lblRoleBadge.Location = new Point(196, 134);
            lblRoleBadge.Padding = new Padding(6, 2, 6, 2);
            lblRoleBadge.Text = "Student";

            lblRegisteredLabel.AutoSize = true;
            lblRegisteredLabel.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblRegisteredLabel.ForeColor = Color.FromArgb(24, 128, 68);
            lblRegisteredLabel.Location = new Point(256, 136);
            lblRegisteredLabel.Text = "Registered";

            lblCreditCaption.AutoSize = true;
            lblCreditCaption.Font = capFont;
            lblCreditCaption.ForeColor = capColor;
            lblCreditCaption.Location = new Point(350, 114);
            lblCreditCaption.Text = "CREDIT SCORE";

            lblCreditScore.AutoSize = true;
            lblCreditScore.Font = new Font("Segoe UI", 8.75F);
            lblCreditScore.ForeColor = navy;
            lblCreditScore.Location = new Point(350, 136);
            lblCreditScore.Text = "92 · Good standing";

            lblEmailStatusCaption.AutoSize = true;
            lblEmailStatusCaption.Font = capFont;
            lblEmailStatusCaption.ForeColor = capColor;
            lblEmailStatusCaption.Location = new Point(494, 114);
            lblEmailStatusCaption.Text = "EMAIL";

            lblEmailVerified.AutoSize = true;
            lblEmailVerified.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblEmailVerified.ForeColor = Color.FromArgb(24, 128, 68);
            lblEmailVerified.Location = new Point(494, 136);
            lblEmailVerified.Text = "Verified";

            lblEditNameCaption.AutoSize = true;
            lblEditNameCaption.Font = capFont;
            lblEditNameCaption.ForeColor = capColor;
            lblEditNameCaption.Location = new Point(22, 192);
            lblEditNameCaption.Text = "NAME";

            txtEditName.BorderStyle = BorderStyle.FixedSingle;
            txtEditName.Font = new Font("Segoe UI", 9F);
            txtEditName.Location = new Point(22, 210);
            txtEditName.Size = new Size(176, 28);
            txtEditName.Text = "Juan Dela Cruz";

            lblEditEmailCaption.AutoSize = true;
            lblEditEmailCaption.Font = capFont;
            lblEditEmailCaption.ForeColor = capColor;
            lblEditEmailCaption.Location = new Point(210, 192);
            lblEditEmailCaption.Text = "EMAIL";

            txtEditEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEditEmail.Font = new Font("Segoe UI", 9F);
            txtEditEmail.Location = new Point(210, 210);
            txtEditEmail.Size = new Size(176, 28);
            txtEditEmail.Text = "juan@email.com";

            btnConfirmUpdate.BackColor = navy;
            btnConfirmUpdate.Cursor = Cursors.Hand;
            btnConfirmUpdate.FlatAppearance.BorderSize = 0;
            btnConfirmUpdate.FlatStyle = FlatStyle.Flat;
            btnConfirmUpdate.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmUpdate.ForeColor = Color.White;
            btnConfirmUpdate.Location = new Point(398, 208);
            btnConfirmUpdate.Size = new Size(222, 32);
            btnConfirmUpdate.Text = "Confirm update";
            btnConfirmUpdate.UseVisualStyleBackColor = false;

            //
            // pnlBorrowingCard (Left Bottom)
            //
            pnlBorrowingCard.BackColor = Color.White;
            pnlBorrowingCard.Controls.Add(lblBorrowingBody);
            pnlBorrowingCard.Controls.Add(lblBorrowingHeader);
            pnlBorrowingCard.Location = new Point(36, 328);
            pnlBorrowingCard.Size = new Size(642, 210);

            lblBorrowingHeader.AutoSize = true;
            lblBorrowingHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblBorrowingHeader.ForeColor = navy;
            lblBorrowingHeader.Location = new Point(22, 20);
            lblBorrowingHeader.Text = "Borrowing records";

            lblBorrowingBody.Font = new Font("Segoe UI", 8.75F);
            lblBorrowingBody.ForeColor = Color.FromArgb(55, 68, 90);
            lblBorrowingBody.Location = new Point(22, 58);
            lblBorrowingBody.Size = new Size(598, 130);
            lblBorrowingBody.Text =
                "BOOK                        BORROWED    DUE       STATUS      PENALTY\r\n\r\n" +
                "Physics for Scientists        Nov 30      Dec 5     Overdue     ₱20.00\r\n" +
                "Database Systems            Dec 4       Dec 9     Active      -\r\n" +
                "Astronomy                   Oct 12      Oct 17    Returned    -";

            //
            // pnlAddUserCard (Right Top)
            //
            pnlAddUserCard.BackColor = Color.White;
            pnlAddUserCard.Controls.Add(btnVerifyAddUser);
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
            pnlAddUserCard.Location = new Point(698, 20);
            pnlAddUserCard.Size = new Size(310, 446);

            lblAddUserHeader.AutoSize = true;
            lblAddUserHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAddUserHeader.ForeColor = navy;
            lblAddUserHeader.Location = new Point(20, 20);
            lblAddUserHeader.Text = "Add user";

            lblAddIdCaption.AutoSize = true;
            lblAddIdCaption.Font = capFont;
            lblAddIdCaption.ForeColor = capColor;
            lblAddIdCaption.Location = new Point(20, 54);
            lblAddIdCaption.Text = "ID NO.";

            txtAddIdNo.BorderStyle = BorderStyle.FixedSingle;
            txtAddIdNo.Font = new Font("Segoe UI", 9F);
            txtAddIdNo.Location = new Point(20, 72);
            txtAddIdNo.Size = new Size(270, 26);

            lblLastNameCaption.AutoSize = true;
            lblLastNameCaption.Font = capFont;
            lblLastNameCaption.ForeColor = capColor;
            lblLastNameCaption.Location = new Point(20, 106);
            lblLastNameCaption.Text = "LAST NAME";

            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 9F);
            txtLastName.Location = new Point(20, 124);
            txtLastName.Size = new Size(270, 26);

            lblFirstNameCaption.AutoSize = true;
            lblFirstNameCaption.Font = capFont;
            lblFirstNameCaption.ForeColor = capColor;
            lblFirstNameCaption.Location = new Point(20, 158);
            lblFirstNameCaption.Text = "FIRST NAME";

            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 9F);
            txtFirstName.Location = new Point(20, 176);
            txtFirstName.Size = new Size(270, 26);

            lblAddEmailCaption.AutoSize = true;
            lblAddEmailCaption.Font = capFont;
            lblAddEmailCaption.ForeColor = capColor;
            lblAddEmailCaption.Location = new Point(20, 210);
            lblAddEmailCaption.Text = "EMAIL";

            txtAddEmail.BorderStyle = BorderStyle.FixedSingle;
            txtAddEmail.Font = new Font("Segoe UI", 9F);
            txtAddEmail.Location = new Point(20, 228);
            txtAddEmail.Size = new Size(270, 26);

            lblRoleCaption.AutoSize = true;
            lblRoleCaption.Font = capFont;
            lblRoleCaption.ForeColor = capColor;
            lblRoleCaption.Location = new Point(20, 262);
            lblRoleCaption.Text = "ROLE";

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 9F);
            cmbRole.ForeColor = navy;
            cmbRole.Items.AddRange(new object[] { "Student", "Faculty", "Librarian" });
            cmbRole.SelectedIndex = 0;
            cmbRole.Location = new Point(20, 280);
            cmbRole.Size = new Size(270, 26);

            lblOtpCaption.AutoSize = true;
            lblOtpCaption.Font = capFont;
            lblOtpCaption.ForeColor = capColor;
            lblOtpCaption.Location = new Point(20, 314);
            lblOtpCaption.Text = "OTP CODE";

            txtOtpCode.BorderStyle = BorderStyle.FixedSingle;
            txtOtpCode.Font = new Font("Segoe UI", 9F);
            txtOtpCode.Location = new Point(20, 332);
            txtOtpCode.PlaceholderText = "6 digits";
            txtOtpCode.Size = new Size(134, 28);

            btnSendOtp.BackColor = Color.White;
            btnSendOtp.Cursor = Cursors.Hand;
            btnSendOtp.FlatAppearance.BorderColor = navy;
            btnSendOtp.FlatAppearance.BorderSize = 1;
            btnSendOtp.FlatStyle = FlatStyle.Flat;
            btnSendOtp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSendOtp.ForeColor = navy;
            btnSendOtp.Location = new Point(162, 331);
            btnSendOtp.Size = new Size(128, 30);
            btnSendOtp.Text = "Send OTP";
            btnSendOtp.UseVisualStyleBackColor = false;

            btnVerifyAddUser.BackColor = navy;
            btnVerifyAddUser.Cursor = Cursors.Hand;
            btnVerifyAddUser.FlatAppearance.BorderSize = 0;
            btnVerifyAddUser.FlatStyle = FlatStyle.Flat;
            btnVerifyAddUser.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnVerifyAddUser.ForeColor = Color.White;
            btnVerifyAddUser.Location = new Point(20, 376);
            btnVerifyAddUser.Size = new Size(270, 36);
            btnVerifyAddUser.Text = "Verify & add user";
            btnVerifyAddUser.UseVisualStyleBackColor = false;

            //
            // pnlDeactivateCard (Right Bottom)
            //
            pnlDeactivateCard.BackColor = Color.White;
            pnlDeactivateCard.Controls.Add(btnConfirmDeletion);
            pnlDeactivateCard.Controls.Add(lblDeactivateBody);
            pnlDeactivateCard.Controls.Add(lblDeactivateHeader);
            pnlDeactivateCard.Location = new Point(698, 484);
            pnlDeactivateCard.Size = new Size(310, 184);

            lblDeactivateHeader.AutoSize = true;
            lblDeactivateHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblDeactivateHeader.ForeColor = navy;
            lblDeactivateHeader.Location = new Point(20, 20);
            lblDeactivateHeader.Text = "Deactivate user";

            lblDeactivateBody.Font = new Font("Segoe UI", 8.5F);
            lblDeactivateBody.ForeColor = capColor;
            lblDeactivateBody.Location = new Point(20, 54);
            lblDeactivateBody.Size = new Size(270, 66);
            lblDeactivateBody.Text =
                "0 unreturned books\r\nBlocked: 1 unreturned\r\n\r\n" +
                "0 pending penalties\r\nBlocked: ₱20.00 pending";

            btnConfirmDeletion.BackColor = Color.FromArgb(228, 148, 140);
            btnConfirmDeletion.FlatAppearance.BorderSize = 0;
            btnConfirmDeletion.FlatStyle = FlatStyle.Flat;
            btnConfirmDeletion.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmDeletion.ForeColor = Color.White;
            btnConfirmDeletion.Location = new Point(20, 132);
            btnConfirmDeletion.Size = new Size(270, 34);
            btnConfirmDeletion.Text = "Confirm deletion";
            btnConfirmDeletion.UseVisualStyleBackColor = false;

            //
            // ucManageUsers
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlDeactivateCard);
            Controls.Add(pnlAddUserCard);
            Controls.Add(pnlBorrowingCard);
            Controls.Add(pnlSearchUserCard);
            Name = "ucManageUsers";
            Size = new Size(1048, 700);

            pnlSearchUserCard.ResumeLayout(false);
            pnlSearchUserCard.PerformLayout();
            pnlBorrowingCard.ResumeLayout(false);
            pnlBorrowingCard.PerformLayout();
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
        private Label lblBorrowingBody;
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
        private Button btnVerifyAddUser;
        private Panel pnlDeactivateCard;
        private Label lblDeactivateHeader;
        private Label lblDeactivateBody;
        private Button btnConfirmDeletion;
    }
}