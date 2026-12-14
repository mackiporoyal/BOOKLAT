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
            btnBackToUsers = new Button();
            lblValidation = new Label();
            pnlOtpBox = new Panel();
            lblOtpHint = new Label();
            btnResendOtp = new Button();
            btnVerifyAndSave = new Button();
            txtOtpCode = new TextBox();
            lblOtpCaption = new Label();
            btnRequestOtp = new Button();
            btnShowPassword = new Button();
            txtPassword = new TextBox();
            lblPasswordCaption = new Label();
            txtEmail = new TextBox();
            lblEmailCaption = new Label();
            txtLastName = new TextBox();
            lblLastNameCaption = new Label();
            txtFirstName = new TextBox();
            lblFirstNameCaption = new Label();
            cmbRole = new ComboBox();
            lblRoleCaption = new Label();
            txtIdNo = new TextBox();
            lblIdCaption = new Label();
            lblSub = new Label();
            lblHeader = new Label();
            pnlCard.SuspendLayout();
            pnlOtpBox.SuspendLayout();
            SuspendLayout();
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
            pnlCard.TabIndex = 0;
            // 
            // btnBackToUsers
            // 
            btnBackToUsers.BackColor = Color.White;
            btnBackToUsers.Cursor = Cursors.Hand;
            btnBackToUsers.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnBackToUsers.FlatStyle = FlatStyle.Flat;
            btnBackToUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBackToUsers.ForeColor = Color.FromArgb(16, 35, 72);
            btnBackToUsers.Location = new Point(204, 314);
            btnBackToUsers.Name = "btnBackToUsers";
            btnBackToUsers.Size = new Size(136, 38);
            btnBackToUsers.TabIndex = 0;
            btnBackToUsers.Text = "Back to Users";
            btnBackToUsers.UseVisualStyleBackColor = false;
            // 
            // lblValidation
            // 
            lblValidation.Font = new Font("Segoe UI", 8.5F);
            lblValidation.ForeColor = Color.FromArgb(182, 54, 42);
            lblValidation.Location = new Point(24, 486);
            lblValidation.Name = "lblValidation";
            lblValidation.Size = new Size(510, 22);
            lblValidation.TabIndex = 1;
            // 
            // pnlOtpBox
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
            pnlOtpBox.TabIndex = 2;
            pnlOtpBox.Visible = false;
            // 
            // lblOtpHint
            // 
            lblOtpHint.Font = new Font("Segoe UI", 8.25F);
            lblOtpHint.ForeColor = Color.FromArgb(24, 128, 68);
            lblOtpHint.Location = new Point(14, 72);
            lblOtpHint.Name = "lblOtpHint";
            lblOtpHint.Size = new Size(480, 32);
            lblOtpHint.TabIndex = 0;
            // 
            // btnResendOtp
            // 
            btnResendOtp.BackColor = Color.White;
            btnResendOtp.Cursor = Cursors.Hand;
            btnResendOtp.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnResendOtp.FlatStyle = FlatStyle.Flat;
            btnResendOtp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnResendOtp.ForeColor = Color.FromArgb(16, 35, 72);
            btnResendOtp.Location = new Point(360, 31);
            btnResendOtp.Name = "btnResendOtp";
            btnResendOtp.Size = new Size(134, 32);
            btnResendOtp.TabIndex = 1;
            btnResendOtp.Text = "Resend OTP";
            btnResendOtp.UseVisualStyleBackColor = false;
            // 
            // btnVerifyAndSave
            // 
            btnVerifyAndSave.BackColor = Color.FromArgb(16, 35, 72);
            btnVerifyAndSave.Cursor = Cursors.Hand;
            btnVerifyAndSave.FlatAppearance.BorderSize = 0;
            btnVerifyAndSave.FlatStyle = FlatStyle.Flat;
            btnVerifyAndSave.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnVerifyAndSave.ForeColor = Color.White;
            btnVerifyAndSave.Location = new Point(164, 31);
            btnVerifyAndSave.Name = "btnVerifyAndSave";
            btnVerifyAndSave.Size = new Size(188, 32);
            btnVerifyAndSave.TabIndex = 2;
            btnVerifyAndSave.Text = "Verify & Save user";
            btnVerifyAndSave.UseMnemonic = false;
            btnVerifyAndSave.UseVisualStyleBackColor = false;
            // 
            // txtOtpCode
            // 
            txtOtpCode.BorderStyle = BorderStyle.FixedSingle;
            txtOtpCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtOtpCode.ForeColor = Color.FromArgb(16, 35, 72);
            txtOtpCode.Location = new Point(14, 32);
            txtOtpCode.MaxLength = 6;
            txtOtpCode.Name = "txtOtpCode";
            txtOtpCode.PlaceholderText = "000000";
            txtOtpCode.Size = new Size(140, 25);
            txtOtpCode.TabIndex = 3;
            // 
            // lblOtpCaption
            // 
            lblOtpCaption.AutoSize = true;
            lblOtpCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblOtpCaption.ForeColor = Color.FromArgb(16, 35, 72);
            lblOtpCaption.Location = new Point(14, 12);
            lblOtpCaption.Name = "lblOtpCaption";
            lblOtpCaption.Size = new Size(93, 12);
            lblOtpCaption.TabIndex = 4;
            lblOtpCaption.Text = "6-DIGIT OTP CODE";
            // 
            // btnRequestOtp
            // 
            btnRequestOtp.BackColor = Color.FromArgb(16, 35, 72);
            btnRequestOtp.Cursor = Cursors.Hand;
            btnRequestOtp.FlatAppearance.BorderSize = 0;
            btnRequestOtp.FlatStyle = FlatStyle.Flat;
            btnRequestOtp.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnRequestOtp.ForeColor = Color.White;
            btnRequestOtp.Location = new Point(24, 314);
            btnRequestOtp.Name = "btnRequestOtp";
            btnRequestOtp.Size = new Size(170, 38);
            btnRequestOtp.TabIndex = 3;
            btnRequestOtp.Text = "Request OTP";
            btnRequestOtp.UseVisualStyleBackColor = false;
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = Color.White;
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnShowPassword.ForeColor = Color.FromArgb(16, 35, 72);
            btnShowPassword.Location = new Point(462, 272);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(72, 28);
            btnShowPassword.TabIndex = 4;
            btnShowPassword.Text = "Show";
            btnShowPassword.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.25F);
            txtPassword.Location = new Point(24, 272);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Set account password";
            txtPassword.Size = new Size(430, 24);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPasswordCaption
            // 
            lblPasswordCaption.AutoSize = true;
            lblPasswordCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblPasswordCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblPasswordCaption.Location = new Point(24, 254);
            lblPasswordCaption.Name = "lblPasswordCaption";
            lblPasswordCaption.Size = new Size(61, 12);
            lblPasswordCaption.TabIndex = 6;
            lblPasswordCaption.Text = "PASSWORD";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.25F);
            txtEmail.Location = new Point(24, 214);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "user@email.com";
            txtEmail.Size = new Size(510, 24);
            txtEmail.TabIndex = 7;
            // 
            // lblEmailCaption
            // 
            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblEmailCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblEmailCaption.Location = new Point(24, 196);
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.Size = new Size(35, 12);
            lblEmailCaption.TabIndex = 8;
            lblEmailCaption.Text = "EMAIL";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 9.25F);
            txtLastName.Location = new Point(286, 156);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(248, 24);
            txtLastName.TabIndex = 9;
            // 
            // lblLastNameCaption
            // 
            lblLastNameCaption.AutoSize = true;
            lblLastNameCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblLastNameCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblLastNameCaption.Location = new Point(286, 138);
            lblLastNameCaption.Name = "lblLastNameCaption";
            lblLastNameCaption.Size = new Size(62, 12);
            lblLastNameCaption.TabIndex = 10;
            lblLastNameCaption.Text = "LAST NAME";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 9.25F);
            txtFirstName.Location = new Point(24, 156);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(246, 24);
            txtFirstName.TabIndex = 11;
            // 
            // lblFirstNameCaption
            // 
            lblFirstNameCaption.AutoSize = true;
            lblFirstNameCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblFirstNameCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblFirstNameCaption.Location = new Point(24, 138);
            lblFirstNameCaption.Name = "lblFirstNameCaption";
            lblFirstNameCaption.Size = new Size(65, 12);
            lblFirstNameCaption.TabIndex = 12;
            lblFirstNameCaption.Text = "FIRST NAME";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 9.25F);
            cmbRole.ForeColor = Color.FromArgb(16, 35, 72);
            cmbRole.Items.AddRange(new object[] { "Student", "Teacher" });
            cmbRole.Location = new Point(286, 98);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(248, 23);
            cmbRole.TabIndex = 13;
            // 
            // lblRoleCaption
            // 
            lblRoleCaption.AutoSize = true;
            lblRoleCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblRoleCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblRoleCaption.Location = new Point(286, 80);
            lblRoleCaption.Name = "lblRoleCaption";
            lblRoleCaption.Size = new Size(30, 12);
            lblRoleCaption.TabIndex = 14;
            lblRoleCaption.Text = "ROLE";
            // 
            // txtIdNo
            // 
            txtIdNo.BorderStyle = BorderStyle.FixedSingle;
            txtIdNo.Font = new Font("Segoe UI", 9.25F);
            txtIdNo.Location = new Point(24, 98);
            txtIdNo.Name = "txtIdNo";
            txtIdNo.PlaceholderText = "11-digit ID number";
            txtIdNo.Size = new Size(246, 24);
            txtIdNo.TabIndex = 15;
            // 
            // lblIdCaption
            // 
            lblIdCaption.AutoSize = true;
            lblIdCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblIdCaption.ForeColor = Color.FromArgb(95, 108, 128);
            lblIdCaption.Location = new Point(24, 80);
            lblIdCaption.Name = "lblIdCaption";
            lblIdCaption.Size = new Size(37, 12);
            lblIdCaption.TabIndex = 16;
            lblIdCaption.Text = "ID NO.";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 8.75F);
            lblSub.ForeColor = Color.FromArgb(95, 108, 128);
            lblSub.Location = new Point(24, 46);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(358, 15);
            lblSub.TabIndex = 17;
            lblSub.Text = "Create a borrower account. A staff member must verify the borrower's identity before borrowing.";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(16, 35, 72);
            lblHeader.Location = new Point(24, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(99, 23);
            lblHeader.TabIndex = 18;
            lblHeader.Text = "Add borrower";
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