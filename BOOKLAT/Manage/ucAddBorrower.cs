#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;

namespace BOOKLAT.UI.Manage
{
    public sealed partial class ucAddBorrower : UserControl
    {
        private readonly BorrowerEmailOtpService _otpService = new();
        private BorrowerEmailOtpChallenge? _otpChallenge;
        private bool _emailVerified;
        private bool _isSendingOtp;

        public event EventHandler<ManageBorrowerCommand>? BorrowerAdded;
        public event EventHandler? BackRequested;

        public ucAddBorrower()
        {
            InitializeComponent();
            HideUnusedCredentialControls();
            WireEvents();
            Resize += (_, _) => CenterCard();
            CenterCard();
        }

        private void CenterCard()
        {
            pnlCard.Location = new Point(
                Math.Max(0, (ClientSize.Width - pnlCard.Width) / 2),
                16);
        }

        public void ResetForm()
        {
            txtIdNo.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtEmail.ReadOnly = false;
            txtIdNo.ReadOnly = false;
            txtFirstName.ReadOnly = false;
            txtLastName.ReadOnly = false;
            cmbRole.Enabled = true;
            txtOtpCode.Clear();
            txtOtpCode.ReadOnly = false;
            btnVerifyAndSave.Text = "Verify & create account";
            btnVerifyAndSave.Enabled = false;
            btnResendOtp.Enabled = true;
            pnlOtpBox.Visible = false;
            btnRequestOtp.Visible = true;
            btnRequestOtp.Enabled = true;
            _otpChallenge = null;
            _emailVerified = false;
            lblOtpHint.Text = string.Empty;
            lblValidation.Text = string.Empty;
            cmbRole.SelectedIndex = 0;
        }

        private void HideUnusedCredentialControls()
        {
            lblPasswordCaption.Visible = false;
            txtPassword.Visible = false;
            btnShowPassword.Visible = false;
            btnRequestOtp.Visible = true;
            btnRequestOtp.Location = new Point(24, 254);
            btnRequestOtp.Size = new Size(180, 38);
            btnRequestOtp.Text = "Send email code";
            pnlOtpBox.Location = new Point(24, 304);
            pnlOtpBox.Size = new Size(510, 116);
            pnlOtpBox.Visible = false;
            txtOtpCode.KeyPress += (_, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            txtOtpCode.TextChanged += (_, _) =>
            {
                if (!_emailVerified) btnVerifyAndSave.Enabled = txtOtpCode.Text.Length == 6;
            };
            btnVerifyAndSave.Text = "Verify & create account";
            btnVerifyAndSave.Enabled = false;
            btnBackToUsers.SetBounds(214, 478, 136, 38);
            btnBackToUsers.Text = "Cancel";
            lblValidation.SetBounds(24, 430, 510, 40);
        }

        private void WireEvents()
        {
            btnRequestOtp.Click += async (_, _) => await SendOtpAsync();
            btnResendOtp.Click += async (_, _) => await SendOtpAsync();
            btnVerifyAndSave.Click += (_, _) => VerifyOtpAndSave();
            btnBackToUsers.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private async Task SendOtpAsync()
        {
            lblValidation.Text = string.Empty;
            if (!TryValidateBorrowerFields(out _, out _, out _, out _, out string email, out _)) return;

            SetSendingOtp(true);
            try
            {
                BorrowerEmailOtpChallenge challenge = await _otpService.SendCodeAsync(email);
                _otpChallenge = challenge;
                _emailVerified = false;
                txtEmail.ReadOnly = true;
                txtOtpCode.ReadOnly = false;
                txtOtpCode.Clear();
                btnVerifyAndSave.Enabled = false;
                btnRequestOtp.Visible = false;
                pnlOtpBox.Visible = true;
                lblOtpHint.ForeColor = Color.FromArgb(24, 128, 68);
                lblOtpHint.Text = $"Verification code sent to {email}. It expires in 10 minutes.";
                txtOtpCode.Focus();
            }
            catch (Exception ex)
            {
                lblValidation.Text = $"Unable to send the verification email. {ex.Message}";
            }
            finally
            {
                SetSendingOtp(false);
            }
        }

        private void SetSendingOtp(bool sending)
        {
            _isSendingOtp = sending;
            btnRequestOtp.Enabled = !sending;
            btnResendOtp.Enabled = !sending;
            btnRequestOtp.Text = sending ? "Sending..." : "Send email code";
            Cursor = sending ? Cursors.WaitCursor : Cursors.Default;
        }

        private void VerifyOtpAndSave()
        {
            lblValidation.Text = string.Empty;
            if (_emailVerified)
            {
                RaiseBorrowerAdded();
                return;
            }

            if (_otpChallenge == null)
            {
                lblValidation.Text = "Send an email verification code first.";
                return;
            }

            OtpVerificationResult result = _otpChallenge.Verify(txtOtpCode.Text, DateTimeOffset.UtcNow);
            if (result != OtpVerificationResult.Verified)
            {
                lblValidation.Text = result switch
                {
                    OtpVerificationResult.Expired => "That code has expired. Send a new code to continue.",
                    OtpVerificationResult.LockedOut => "Too many incorrect attempts. Send a new code to continue.",
                    _ => "The verification code is incorrect. Check the email and try again."
                };
                if (result is OtpVerificationResult.Expired or OtpVerificationResult.LockedOut)
                {
                    _otpChallenge = null;
                    pnlOtpBox.Visible = false;
                    btnRequestOtp.Visible = true;
                    btnRequestOtp.Enabled = true;
                    txtEmail.ReadOnly = false;
                }
                return;
            }

            _emailVerified = true;
            txtOtpCode.ReadOnly = true;
            btnResendOtp.Enabled = false;
            btnVerifyAndSave.Text = "Email verified — create account";
            lblOtpHint.ForeColor = Color.FromArgb(24, 128, 68);
            lblOtpHint.Text = "Email verified. You can now create the borrower account.";
            RaiseBorrowerAdded();
        }

        private void RaiseBorrowerAdded()
        {
            if (!TryValidateBorrowerFields(out string id, out string firstName, out string lastName,
                    out string email, out _, out string role)) return;
            BorrowerAdded?.Invoke(this, new ManageBorrowerCommand(id, firstName, lastName, email, role));
        }

        private bool TryValidateBorrowerFields(
            out string id,
            out string firstName,
            out string lastName,
            out string email,
            out string normalizedEmail,
            out string role)
        {
            lblValidation.Text = string.Empty;
            id = txtIdNo.Text.Trim();
            firstName = txtFirstName.Text.Trim();
            lastName = txtLastName.Text.Trim();
            email = txtEmail.Text.Trim();
            normalizedEmail = email;
            role = cmbRole.SelectedItem?.ToString() ?? string.Empty;

            if (id.Length != 11 || id.Any(character => !char.IsDigit(character)))
            {
                lblValidation.Text = "Enter the borrower's 11-digit ID number.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(role))
            {
                lblValidation.Text = "Complete the ID, role, first name, last name, and email fields.";
                return false;
            }
            try
            {
                normalizedEmail = new System.Net.Mail.MailAddress(email).Address;
            }
            catch (FormatException)
            {
                lblValidation.Text = "Enter a valid email address.";
                return false;
            }
            return true;
        }

    }
}