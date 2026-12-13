#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucAddBorrower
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
            pnlCard = new Panel();
            lblHeader = new Label();
            lblSub = new Label();
            lblIdCaption = new Label();
            txtIdNo = new TextBox();
            lblRoleCaption = new Label();
            cmbRole = new ComboBox();
            lblFirstNameCaption = new Label();
            txtFirstName = new TextBox();
            lblLastNameCaption = new Label();
            txtLastName = new TextBox();
            lblEmailCaption = new Label();
            txtEmail = new TextBox();
            lblPasswordCaption = new Label();
            txtPassword = new TextBox();
            btnShowPassword = new Button();
            btnRequestOtp = new Button();
            pnlOtpBox = new Panel();
            lblOtpCaption = new Label();
            txtOtpCode = new TextBox();
            btnVerifyAndSave = new Button();
            btnResendOtp = new Button();
            lblOtpHint = new Label();
            lblValidation = new Label();
            btnBackToUsers = new Button();

            pnlCard.SuspendLayout();
            pnlOtpBox.SuspendLayout();
            SuspendLayout();

            Font capFont = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            Color capColor = Color.FromArgb(95, 108, 128);
            Color navy = Color.FromArgb(16, 35, 72);

            //
            // pnlCard
            //
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnBackToUsers);
            pnlCard.Controls.Add(lblValidation);
            pnlCard.Controls.Add(pnlOtpBox);
            pnlCard.Controls.Add(btnRequestOtp);
            pnlCard.Controls.Add(btnShowPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblPasswordCaption);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(lblEmailCaption);
            pnlCard.Controls.Add(txtLastName);
            pnlCard.Controls.Add(lblLastNameCaption);
            pnlCard.Controls.Add(txtFirstName);
            pnlCard.Controls.Add(lblFirstNameCaption);
            pnlCard.Controls.Add(cmbRole);
            pnlCard.Controls.Add(lblRoleCaption);
            pnlCard.Controls.Add(txtIdNo);
            pnlCard.Controls.Add(lblIdCaption);
            pnlCard.Controls.Add(lblSub);
            pnlCard.Controls.Add(lblHeader);
            pnlCard.Location = new Point(32, 16);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(560, 565);

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblHeader.ForeColor = navy;
            lblHeader.Location = new Point(24, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.Text = "Add user";

            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 8.75F);
            lblSub.ForeColor = capColor;
            lblSub.Location = new Point(24, 46);
            lblSub.Name = "lblSub";
            lblSub.Text = "Enter user details, request an OTP, and verify to create the account.";

            lblIdCaption.AutoSize = true;
            lblIdCaption.Font = capFont;
            lblIdCaption.ForeColor = capColor;
            lblIdCaption.Location = new Point(24, 80);
            lblIdCaption.Name = "lblIdCaption";
            lblIdCaption.Text = "ID NO.";

            txtIdNo.BorderStyle = BorderStyle.FixedSingle;
            txtIdNo.Font = new Font("Segoe UI", 9.25F);
            txtIdNo.Location = new Point(24, 98);
            txtIdNo.Name = "txtIdNo";
            txtIdNo.PlaceholderText = "e.g. 2026-00999";
            txtIdNo.Size = new Size(246, 28);

            lblRoleCaption.AutoSize = true;
            lblRoleCaption.Font = capFont;
            lblRoleCaption.ForeColor = capColor;
            lblRoleCaption.Location = new Point(286, 80);
            lblRoleCaption.Name = "lblRoleCaption";
            lblRoleCaption.Text = "ROLE";

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 9.25F);
            cmbRole.ForeColor = navy;
            cmbRole.Items.AddRange(new object[] { "Student", "Faculty", "Librarian" });
            cmbRole.Location = new Point(286, 98);
            cmbRole.Name = "cmbRole";
            cmbRole.SelectedIndex = 0;
            cmbRole.Size = new Size(248, 28);

            lblFirstNameCaption.AutoSize = true;
            lblFirstNameCaption.Font = capFont;
            lblFirstNameCaption.ForeColor = capColor;
            lblFirstNameCaption.Location = new Point(24, 138);
            lblFirstNameCaption.Name = "lblFirstNameCaption";
            lblFirstNameCaption.Text = "FIRST NAME";

            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 9.25F);
            txtFirstName.Location = new Point(24, 156);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(246, 28);

            lblLastNameCaption.AutoSize = true;
            lblLastNameCaption.Font = capFont;
            lblLastNameCaption.ForeColor = capColor;
            lblLastNameCaption.Location = new Point(286, 138);
            lblLastNameCaption.Name = "lblLastNameCaption";
            lblLastNameCaption.Text = "LAST NAME";

            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 9.25F);
            txtLastName.Location = new Point(286, 156);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(248, 28);

            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Font = capFont;
            lblEmailCaption.ForeColor = capColor;
            lblEmailCaption.Location = new Point(24, 196);
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.Text = "EMAIL";

            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.25F);
            txtEmail.Location = new Point(24, 214);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "user@email.com";
            txtEmail.Size = new Size(510, 28);

            lblPasswordCaption.AutoSize = true;
            lblPasswordCaption.Font = capFont;
            lblPasswordCaption.ForeColor = capColor;
            lblPasswordCaption.Location = new Point(24, 254);
            lblPasswordCaption.Name = "lblPasswordCaption";
            lblPasswordCaption.Text = "PASSWORD";

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.25F);
            txtPassword.Location = new Point(24, 272);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Set account password";
            txtPassword.Size = new Size(430, 28);
            txtPassword.UseSystemPasswordChar = true;

            btnShowPassword.BackColor = Color.White;
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.FlatAppearance.BorderColor = navy;
            btnShowPassword.FlatAppearance.BorderSize = 1;
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnShowPassword.ForeColor = navy;
            btnShowPassword.Location = new Point(462, 272);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(72, 28);
            btnShowPassword.Text = "Show";
            btnShowPassword.UseVisualStyleBackColor = false;

            btnRequestOtp.BackColor = navy;
            btnRequestOtp.Cursor = Cursors.Hand;
            btnRequestOtp.FlatAppearance.BorderSize = 0;
            btnRequestOtp.FlatStyle = FlatStyle.Flat;
            btnRequestOtp.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnRequestOtp.ForeColor = Color.White;
            btnRequestOtp.Location = new Point(24, 314);
            btnRequestOtp.Name = "btnRequestOtp";
            btnRequestOtp.Size = new Size(170, 38);
            btnRequestOtp.Text = "Request OTP";
            btnRequestOtp.UseVisualStyleBackColor = false;

            //
            // pnlOtpBox (Shown after Request OTP)
            //
            pnlOtpBox.BackColor = Color.FromArgb(250, 246, 238);
            pnlOtpBox.BorderStyle = BorderStyle.FixedSingle;
            pnlOtpBox.Controls.Add(lblOtpHint);
            pnlOtpBox.Controls.Add(btnResendOtp);
            pnlOtpBox.Controls.Add(btnVerifyAndSave);
            pnlOtpBox.Controls.Add(txtOtpCode);
            pnlOtpBox.Controls.Add(lblOtpCaption);
            pnlOtpBox.Location = new Point(24, 362);
            pnlOtpBox.Name = "pnlOtpBox";
            pnlOtpBox.Size = new Size(510, 116);
            pnlOtpBox.Visible = false;

            lblOtpCaption.AutoSize = true;
            lblOtpCaption.Font = capFont;
            lblOtpCaption.ForeColor = navy;
            lblOtpCaption.Location = new Point(14, 12);
            lblOtpCaption.Name = "lblOtpCaption";
            lblOtpCaption.Text = "6-DIGIT OTP CODE";

            txtOtpCode.BorderStyle = BorderStyle.FixedSingle;
            txtOtpCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtOtpCode.ForeColor = navy;
            txtOtpCode.Location = new Point(14, 32);
            txtOtpCode.MaxLength = 6;
            txtOtpCode.Name = "txtOtpCode";
            txtOtpCode.PlaceholderText = "000000";
            txtOtpCode.Size = new Size(140, 30);

            btnVerifyAndSave.BackColor = navy;
            btnVerifyAndSave.Cursor = Cursors.Hand;
            btnVerifyAndSave.FlatAppearance.BorderSize = 0;
            btnVerifyAndSave.FlatStyle = FlatStyle.Flat;
            btnVerifyAndSave.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnVerifyAndSave.ForeColor = Color.White;
            btnVerifyAndSave.Location = new Point(164, 31);
            btnVerifyAndSave.Name = "btnVerifyAndSave";
            btnVerifyAndSave.Size = new Size(188, 32);
            btnVerifyAndSave.Text = "Verify & Save user";
            btnVerifyAndSave.UseVisualStyleBackColor = false;

            btnResendOtp.BackColor = Color.White;
            btnResendOtp.Cursor = Cursors.Hand;
            btnResendOtp.FlatAppearance.BorderColor = navy;
            btnResendOtp.FlatAppearance.BorderSize = 1;
            btnResendOtp.FlatStyle = FlatStyle.Flat;
            btnResendOtp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnResendOtp.ForeColor = navy;
            btnResendOtp.Location = new Point(360, 31);
            btnResendOtp.Name = "btnResendOtp";
            btnResendOtp.Size = new Size(134, 32);
            btnResendOtp.Text = "Resend OTP";
            btnResendOtp.UseVisualStyleBackColor = false;

            lblOtpHint.Font = new Font("Segoe UI", 8.25F);
            lblOtpHint.ForeColor = Color.FromArgb(24, 128, 68);
            lblOtpHint.Location = new Point(14, 72);
            lblOtpHint.Name = "lblOtpHint";
            lblOtpHint.Size = new Size(480, 32);

            lblValidation.Font = new Font("Segoe UI", 8.5F);
            lblValidation.ForeColor = Color.FromArgb(182, 54, 42);
            lblValidation.Location = new Point(24, 486);
            lblValidation.Name = "lblValidation";
            lblValidation.Size = new Size(510, 22);

            btnBackToUsers.BackColor = Color.White;
            btnBackToUsers.Cursor = Cursors.Hand;
            btnBackToUsers.FlatAppearance.BorderColor = navy;
            btnBackToUsers.FlatAppearance.BorderSize = 1;
            btnBackToUsers.FlatStyle = FlatStyle.Flat;
            btnBackToUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBackToUsers.ForeColor = navy;
            btnBackToUsers.Location = new Point(204, 314);
            btnBackToUsers.Name = "btnBackToUsers";
            btnBackToUsers.Size = new Size(136, 38);
            btnBackToUsers.Text = "Back to Users";
            btnBackToUsers.UseVisualStyleBackColor = false;

            //
            // ucAddBorrower
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlCard);
            Name = "ucAddBorrower";
            Size = new Size(1048, 700);

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlOtpBox.ResumeLayout(false);
            pnlOtpBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblHeader;
        private Label lblSub;
        private Label lblIdCaption;
        private TextBox txtIdNo;
        private Label lblRoleCaption;
        private ComboBox cmbRole;
        private Label lblFirstNameCaption;
        private TextBox txtFirstName;
        private Label lblLastNameCaption;
        private TextBox txtLastName;
        private Label lblEmailCaption;
        private TextBox txtEmail;
        private Label lblPasswordCaption;
        private TextBox txtPassword;
        private Button btnShowPassword;
        private Button btnRequestOtp;
        private Panel pnlOtpBox;
        private Label lblOtpCaption;
        private TextBox txtOtpCode;
        private Button btnVerifyAndSave;
        private Button btnResendOtp;
        private Label lblOtpHint;
        private Label lblValidation;
        private Button btnBackToUsers;
    }
}