#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManageUsers : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldAccent = Color.FromArgb(245, 184, 0);
        private static readonly Color DangerRed = Color.FromArgb(182, 54, 42);
        private static readonly Color SuccessGreen = Color.FromArgb(24, 128, 68);
        private static readonly Color CardBorder = Color.FromArgb(168, 178, 198);
        private static readonly Color SubtleFill = Color.FromArgb(244, 240, 232);
        private static readonly Color WarmBorder = Color.FromArgb(215, 210, 198);

        private sealed record UserAccount(
            string IdNo,
            string FullName,
            string Email,
            string Role,
            string Status,
            int CreditScore,
            bool EmailVerified,
            List<LoanItem> Loans);

        private sealed record LoanItem(
            string BookTitle,
            DateTime Borrowed,
            DateTime Due,
            string Status,
            decimal Penalty);

        private readonly List<UserAccount> _users = CreateSampleUsers();
        private UserAccount? _selectedUser;
        private string? _issuedOtp;

        public ucManageUsers()
        {
            InitializeComponent();

            AttachCardStyle(pnlSearchUserCard, Navy);
            AttachCardStyle(pnlBorrowingCard, Navy);
            AttachCardStyle(pnlAddUserCard, Navy);
            AttachCardStyle(pnlDeactivateCard, DangerRed);

            StyleBorrowingGrid();
            WireEvents();

            LoadUserByQuery(txtSearchUser.Text);
        }

        private static List<UserAccount> CreateSampleUsers() => new()
        {
            new UserAccount(
                "2026-00123",
                "Juan Dela Cruz",
                "juan@email.com",
                "Student",
                "Registered",
                92,
                true,
                new List<LoanItem>
                {
                    new("Physics for Scientists", new DateTime(2026, 11, 30), new DateTime(2026, 12, 5), "Overdue", 20m),
                    new("Database Systems", new DateTime(2026, 12, 4), new DateTime(2026, 12, 9), "Active", 0m),
                    new("Astronomy", new DateTime(2026, 10, 12), new DateTime(2026, 10, 17), "Returned", 0m)
                }),
            new UserAccount(
                "2026-00148",
                "Maria Lopez",
                "maria.lopez@email.com",
                "Student",
                "Registered",
                98,
                true,
                new List<LoanItem>
                {
                    new("Web Development", new DateTime(2026, 12, 6), new DateTime(2026, 12, 11), "Active", 0m)
                }),
            new UserAccount(
                "2026-00161",
                "Ana Cruz",
                "ana.cruz@email.com",
                "Faculty",
                "Registered",
                100,
                true,
                new List<LoanItem>())
        };

        private static void AttachCardStyle(Panel card, Color accentColor)
        {
            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(Control).GetProperty("DoubleBuffered", flags)?.SetValue(card, true, null);
            typeof(Control).GetProperty("ResizeRedraw", flags)?.SetValue(card, true, null);

            card.Paint += (_, e) =>
            {
                using var borderPen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);

                using var accentBrush = new SolidBrush(accentColor);
                e.Graphics.FillRectangle(accentBrush, 0, 0, card.Width, 3);
            };
        }

        private void StyleBorrowingGrid()
        {
            dgvBorrowing.ColumnHeadersDefaultCellStyle.BackColor = SubtleFill;
            dgvBorrowing.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
            dgvBorrowing.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            dgvBorrowing.ColumnHeadersDefaultCellStyle.SelectionBackColor = SubtleFill;
            dgvBorrowing.ColumnHeadersDefaultCellStyle.SelectionForeColor = Navy;
            dgvBorrowing.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

            dgvBorrowing.DefaultCellStyle.BackColor = Color.White;
            dgvBorrowing.DefaultCellStyle.ForeColor = Navy;
            dgvBorrowing.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 241, 249);
            dgvBorrowing.DefaultCellStyle.SelectionForeColor = Navy;
            dgvBorrowing.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            dgvBorrowing.GridColor = WarmBorder;

            dgvBorrowing.Columns.Clear();
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "BOOK", FillWeight = 32f, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "BORROWED", FillWeight = 16f, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "DUE", FillWeight = 16f, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "STATUS", FillWeight = 18f, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "PENALTY", FillWeight = 18f, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        private void WireEvents()
        {
            btnSearchUser.Click += (_, _) => LoadUserByQuery(txtSearchUser.Text);
            txtSearchUser.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadUserByQuery(txtSearchUser.Text);
                }
            };

            btnConfirmUpdate.Click += (_, _) =>
            {
                if (_selectedUser == null) return;

                string updatedName = txtEditName.Text.Trim();
                string updatedEmail = txtEditEmail.Text.Trim();
                if (string.IsNullOrWhiteSpace(updatedName) || string.IsNullOrWhiteSpace(updatedEmail))
                {
                    MessageBox.Show(this, "Name and Email cannot be blank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int index = _users.FindIndex(u => string.Equals(u.IdNo, _selectedUser.IdNo, StringComparison.OrdinalIgnoreCase));
                var updated = _selectedUser with { FullName = updatedName, Email = updatedEmail };
                if (index >= 0) _users[index] = updated;
                _selectedUser = updated;

                BindSelectedUser(updated);
                MessageBox.Show(this, $"Updated profile for {updated.FullName} ({updated.IdNo}).", "Profile Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnSendOtp.Click += (_, _) =>
            {
                string email = txtAddEmail.Text.Trim();
                if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                {
                    lblOtpStatus.ForeColor = DangerRed;
                    lblOtpStatus.Text = "Enter a valid email address first.";
                    return;
                }

                _issuedOtp = Random.Shared.Next(100000, 999999).ToString();
                txtOtpCode.Text = _issuedOtp;
                lblOtpStatus.ForeColor = SuccessGreen;
                lblOtpStatus.Text = $"OTP sent to {email} (preview: {_issuedOtp}).";
            };

            btnVerifyAddUser.Click += (_, _) =>
            {
                string idNo = txtAddIdNo.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string firstName = txtFirstName.Text.Trim();
                string email = txtAddEmail.Text.Trim();
                string otp = txtOtpCode.Text.Trim();

                if (string.IsNullOrWhiteSpace(idNo) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show(this, "Complete ID No., First Name, Last Name, and Email.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (otp.Length != 6 || (_issuedOtp != null && !string.Equals(otp, _issuedOtp, StringComparison.Ordinal)))
                {
                    MessageBox.Show(this, "Please enter a valid 6-digit OTP code.", "OTP Verification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fullName = $"{firstName} {lastName}";
                string role = cmbRole.SelectedItem?.ToString() ?? "Student";
                var newUser = new UserAccount(idNo, fullName, email, role, "Registered", 100, true, new List<LoanItem>());
                _users.Add(newUser);
                _issuedOtp = null;

                txtAddIdNo.Clear();
                txtLastName.Clear();
                txtFirstName.Clear();
                txtAddEmail.Clear();
                txtOtpCode.Clear();
                lblOtpStatus.ForeColor = SuccessGreen;
                lblOtpStatus.Text = $"Added {fullName} ({idNo}).";

                txtSearchUser.Text = idNo;
                LoadUserByQuery(idNo);
            };

            btnConfirmDeletion.Click += (_, _) =>
            {
                if (_selectedUser == null) return;

                int unreturnedCount = _selectedUser.Loans.Count(l => !string.Equals(l.Status, "Returned", StringComparison.OrdinalIgnoreCase));
                decimal pendingPenalty = _selectedUser.Loans.Sum(l => string.Equals(l.Status, "Returned", StringComparison.OrdinalIgnoreCase) ? 0m : l.Penalty);

                if (unreturnedCount > 0 || pendingPenalty > 0m)
                {
                    MessageBox.Show(
                        this,
                        $"Cannot deactivate {_selectedUser.FullName}: {unreturnedCount} unreturned book(s) and ₱{pendingPenalty:N2} pending penalty.",
                        "Deactivation Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Account {_selectedUser.FullName} ({_selectedUser.IdNo}) is eligible for deactivation.",
                    "Deactivate User",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };
        }

        private void LoadUserByQuery(string query)
        {
            string trimmed = (query ?? string.Empty).Trim();
            UserAccount? user = string.IsNullOrWhiteSpace(trimmed)
                ? _users.FirstOrDefault()
                : _users.FirstOrDefault(u =>
                    u.IdNo.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                    u.FullName.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(trimmed, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                MessageBox.Show(this, $"No user found matching \"{trimmed}\".", "User Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _selectedUser = user;
            BindSelectedUser(user);
        }

        private void BindSelectedUser(UserAccount user)
        {
            lblUserFullName.Text = user.FullName;
            lblUserSubInfo.Text = $"{user.IdNo} · {user.Email}";
            lblRoleBadge.Text = user.Role;
            lblRegisteredLabel.Text = user.Status;
            lblRegisteredLabel.ForeColor = string.Equals(user.Status, "Registered", StringComparison.OrdinalIgnoreCase) ? SuccessGreen : DangerRed;

            string standing = user.CreditScore >= 80 ? "Good standing" : user.CreditScore >= 60 ? "Warning" : "Suspended";
            lblCreditScore.Text = $"{user.CreditScore} · {standing}";
            lblCreditScore.ForeColor = user.CreditScore >= 80 ? Navy : user.CreditScore >= 60 ? GoldAccent : DangerRed;

            lblEmailVerified.Text = user.EmailVerified ? "Verified" : "Unverified";
            lblEmailVerified.ForeColor = user.EmailVerified ? SuccessGreen : DangerRed;

            txtEditName.Text = user.FullName;
            txtEditEmail.Text = user.Email;

            dgvBorrowing.Rows.Clear();
            foreach (LoanItem loan in user.Loans)
            {
                dgvBorrowing.Rows.Add(
                    loan.BookTitle,
                    loan.Borrowed.ToString("MMM d"),
                    loan.Due.ToString("MMM d"),
                    loan.Status,
                    loan.Penalty > 0m ? $"₱{loan.Penalty:N2}" : "-");
            }

            int unreturnedCount = user.Loans.Count(l => !string.Equals(l.Status, "Returned", StringComparison.OrdinalIgnoreCase));
            decimal pendingPenalty = user.Loans.Sum(l => string.Equals(l.Status, "Returned", StringComparison.OrdinalIgnoreCase) ? 0m : l.Penalty);
            bool blocked = unreturnedCount > 0 || pendingPenalty > 0m;

            lblDeactivateBody.ForeColor = blocked ? DangerRed : SuccessGreen;
            lblDeactivateBody.Text =
                $"• {unreturnedCount} unreturned {(unreturnedCount == 1 ? "book" : "books")}\r\n" +
                $"• ₱{pendingPenalty:N2} pending penalties";

            btnConfirmDeletion.BackColor = blocked ? Color.FromArgb(228, 148, 140) : DangerRed;
        }
    }
}