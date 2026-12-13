#nullable enable
using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public sealed partial class ucAddBorrower : UserControl
    {
        private string? _pendingOtp;
        private DateTime _otpExpiresAt;

        public event EventHandler<SampleUserRecord>? BorrowerAdded;
        public event EventHandler? BackRequested;

        public ucAddBorrower()
        {
            InitializeComponent();
            WireEvents();
        }

        public void ResetForm()
        {
            txtIdNo.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtPassword.UseSystemPasswordChar = true;
            btnShowPassword.Text = "Show";
            cmbRole.SelectedIndex = 0;

            _pendingOtp = null;
            _otpExpiresAt = DateTime.MinValue;
            txtOtpCode.Clear();
            pnlOtpBox.Visible = false;
            lblOtpHint.Text = string.Empty;
            lblValidation.Text = string.Empty;
            SetDetailsEditable(true);
        }

        private void WireEvents()
        {
            btnShowPassword.Click += (_, _) =>
            {
                bool reveal = txtPassword.UseSystemPasswordChar;
                txtPassword.UseSystemPasswordChar = !reveal;
                btnShowPassword.Text = reveal ? "Hide" : "Show";
            };

            btnRequestOtp.Click += (_, _) => RequestOtp();
            btnResendOtp.Click += (_, _) => RequestOtp();
            btnVerifyAndSave.Click += (_, _) => VerifyOtpAndSave();
            btnBackToUsers.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void RequestOtp()
        {
            lblValidation.Text = string.Empty;

            if (!ValidateBorrowerFields(out string idNo, out string firstName, out string lastName,
                out string email, out string role, out string password))
            {
                return;
            }

            _ = (idNo, firstName, lastName, role, password);

            int code = RandomNumberGenerator.GetInt32(100000, 1000000);
            _pendingOtp = code.ToString("D6");
            _otpExpiresAt = DateTime.Now.AddMinutes(5);

            SetDetailsEditable(false);
            pnlOtpBox.Visible = true;
            txtOtpCode.Clear();
            lblOtpHint.Text = $"Sample OTP sent to {email}: {_pendingOtp} (valid for 5 minutes)";
            txtOtpCode.Focus();
        }

        private void VerifyOtpAndSave()
        {
            lblValidation.Text = string.Empty;

            if (!ValidateBorrowerFields(out string idNo, out string firstName, out string lastName,
                out string email, out string role, out string password))
            {
                return;
            }

            _ = password;

            string enteredOtp = txtOtpCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(_pendingOtp) || DateTime.Now > _otpExpiresAt)
            {
                lblValidation.Text = "OTP expired. Click Resend OTP to generate a new code.";
                return;
            }

            if (!string.Equals(enteredOtp, _pendingOtp, StringComparison.Ordinal))
            {
                lblValidation.Text = "Invalid 6-digit OTP code. Please check and try again.";
                return;
            }

            var created = new SampleUserRecord(
                IdNo: idNo,
                FirstName: firstName,
                LastName: lastName,
                Email: email,
                Role: role,
                IsRegistered: true,
                IsEmailVerified: true,
                CreditScore: 100,
                UnreturnedBooks: 0,
                PendingPenalty: 0m,
                BorrowingRows: Array.Empty<SampleBorrowRow>());

            BorrowerAdded?.Invoke(this, created);
            ResetForm();
        }

        private bool ValidateBorrowerFields(
            out string idNo,
            out string firstName,
            out string lastName,
            out string email,
            out string role,
            out string password)
        {
            idNo = txtIdNo.Text.Trim();
            firstName = txtFirstName.Text.Trim();
            lastName = txtLastName.Text.Trim();
            email = txtEmail.Text.Trim();
            role = cmbRole.SelectedItem?.ToString() ?? "Student";
            password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(idNo) ||
                string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblValidation.Text = "Please fill out ID No., Role, First Name, Last Name, Email, and Password.";
                return false;
            }

            return true;
        }

        private void SetDetailsEditable(bool editable)
        {
            txtIdNo.ReadOnly = !editable;
            cmbRole.Enabled = editable;
            txtFirstName.ReadOnly = !editable;
            txtLastName.ReadOnly = !editable;
            txtEmail.ReadOnly = !editable;
            txtPassword.ReadOnly = !editable;
            btnRequestOtp.Enabled = editable;
        }
    }
}