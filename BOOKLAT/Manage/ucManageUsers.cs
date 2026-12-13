#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public sealed record SampleBorrowRow(
        string BookTitle,
        string BorrowedDate,
        string DueDate,
        string Status,
        string Penalty);

    public sealed record SampleUserRecord(
        string IdNo,
        string FirstName,
        string LastName,
        string Email,
        string Role,
        bool IsRegistered,
        bool IsEmailVerified,
        int CreditScore,
        int UnreturnedBooks,
        decimal PendingPenalty,
        IReadOnlyList<SampleBorrowRow> BorrowingRows)
    {
        public string FullName => $"{FirstName} {LastName}".Trim();
        public bool CanDeactivate => UnreturnedBooks == 0 && PendingPenalty <= 0m;
    }

    public sealed partial class ucManageUsers : UserControl
    {
        private enum ManageUserSection
        {
            SearchEdit,
            AddBorrower,
            BorrowDeactivate
        }

        private readonly List<SampleUserRecord> _users = new();
        private readonly ucAddBorrower _addBorrowerControl = new();
        private string? _selectedUserId;
        private ManageUserSection _activeSection = ManageUserSection.SearchEdit;

        public event EventHandler<string>? ActivityRecorded;

        public ucManageUsers()
        {
            InitializeComponent();
            ConfigureBorrowingGrid();
            HostAddBorrowerControl();
            SeedSampleUsers();
            WireEvents();

            if (_users.Count > 0)
            {
                SelectUser(_users[0]);
            }

            SwitchBottomSection(ManageUserSection.SearchEdit);
        }

        private void ConfigureBorrowingGrid()
        {
            if (dgvBorrowing.Parent != null)
            {
                dgvBorrowing.Parent.Padding = new Padding(16);
            }

            dgvBorrowing.Dock = DockStyle.Fill;
            dgvBorrowing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowing.BackgroundColor = Color.White;
            dgvBorrowing.BorderStyle = BorderStyle.FixedSingle;
            dgvBorrowing.RowHeadersVisible = false;
            dgvBorrowing.AllowUserToResizeRows = false;
            dgvBorrowing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBorrowing.Columns.Clear();
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Book",
                HeaderText = "BOOK",
                FillWeight = 38,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Borrowed",
                HeaderText = "BORROWED",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Due",
                HeaderText = "DUE",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "STATUS",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvBorrowing.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Penalty",
                HeaderText = "PENALTY",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            foreach (DataGridViewColumn col in dgvBorrowing.Columns)
            {
                col.HeaderCell.Style.Alignment = col.DefaultCellStyle.Alignment;
            }
        }

        private void HostAddBorrowerControl()
        {
            _addBorrowerControl.Dock = DockStyle.Fill;
            _addBorrowerControl.BackRequested += (_, _) => SwitchBottomSection(ManageUserSection.SearchEdit);
            _addBorrowerControl.BorrowerAdded += (_, borrower) =>
            {
                AddOrSelectBorrower(borrower);
                SwitchBottomSection(ManageUserSection.SearchEdit);
            };
            pnlAddBorrowerHost.Controls.Add(_addBorrowerControl);
        }

        public void AddOrSelectBorrower(SampleUserRecord borrower)
        {
            int existingIdx = _users.FindIndex(u => u.IdNo.Equals(borrower.IdNo, StringComparison.OrdinalIgnoreCase));
            if (existingIdx >= 0)
            {
                _users[existingIdx] = borrower;
                SelectUser(_users[existingIdx]);
                ActivityRecorded?.Invoke(this, $"Updated borrower: {borrower.FullName} ({borrower.IdNo})");
                MessageBox.Show(this, $"Updated existing user \"{borrower.IdNo}\".", "User updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _users.Insert(0, borrower);
            SelectUser(borrower);
            ActivityRecorded?.Invoke(this, $"Added borrower: {borrower.FullName} ({borrower.IdNo})");
            MessageBox.Show(this, $"Added borrower {borrower.FullName} ({borrower.Role}).", "Borrower added",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SwitchBottomSection(ManageUserSection section)
        {
            _activeSection = section;

            Color navy = Color.FromArgb(16, 35, 72);
            Color gold = Color.FromArgb(245, 180, 0);

            btnTabSearchEdit.BackColor = section == ManageUserSection.SearchEdit ? navy : Color.White;
            btnTabSearchEdit.ForeColor = section == ManageUserSection.SearchEdit ? Color.White : navy;

            btnTabAddBorrower.BackColor = section == ManageUserSection.AddBorrower ? navy : gold;
            btnTabAddBorrower.ForeColor = section == ManageUserSection.AddBorrower ? Color.White : navy;

            btnTabBorrowDeactivate.BackColor = section == ManageUserSection.BorrowDeactivate ? navy : Color.White;
            btnTabBorrowDeactivate.ForeColor = section == ManageUserSection.BorrowDeactivate ? Color.White : navy;

            if (section == ManageUserSection.AddBorrower)
            {
                _addBorrowerControl.ResetForm();
            }

            pnlSearchEditView.Visible = section == ManageUserSection.SearchEdit;
            pnlAddBorrowerHost.Visible = section == ManageUserSection.AddBorrower;
            pnlBorrowDeactivateView.Visible = section == ManageUserSection.BorrowDeactivate;
        }

        private void SeedSampleUsers()
        {
            _users.Clear();
            _users.AddRange(new[]
            {
                new SampleUserRecord(
                    IdNo: "02000123456",
                    FirstName: "Juan",
                    LastName: "Dela Cruz",
                    Email: "juan@email.com",
                    Role: "Student",
                    IsRegistered: true,
                    IsEmailVerified: true,
                    CreditScore: 92,
                    UnreturnedBooks: 0,
                    PendingPenalty: 0m,
                    BorrowingRows: new[]
                    {
                        new SampleBorrowRow("Physics for Scientists", "Nov 30", "Dec 5", "Returned", "₱0.00"),
                        new SampleBorrowRow("Database Systems", "Dec 4", "Dec 9", "Returned", "₱0.00"),
                        new SampleBorrowRow("Astronomy", "Oct 12", "Oct 17", "Returned", "₱0.00")
                    }),

                new SampleUserRecord(
                    IdNo: "2026-00456",
                    FirstName: "Maria",
                    LastName: "Santos",
                    Email: "maria.santos@email.com",
                    Role: "Student",
                    IsRegistered: true,
                    IsEmailVerified: true,
                    CreditScore: 74,
                    UnreturnedBooks: 1,
                    PendingPenalty: 20.00m,
                    BorrowingRows: new[]
                    {
                        new SampleBorrowRow("Clean Code", "Nov 28", "Dec 3", "Overdue", "₱20.00"),
                        new SampleBorrowRow("Discrete Mathematics", "Nov 10", "Nov 15", "Returned", "₱0.00")
                    }),

                new SampleUserRecord(
                    IdNo: "FAC-00019",
                    FirstName: "Roberto",
                    LastName: "Mendoza",
                    Email: "r.mendoza@email.com",
                    Role: "Faculty",
                    IsRegistered: true,
                    IsEmailVerified: true,
                    CreditScore: 98,
                    UnreturnedBooks: 0,
                    PendingPenalty: 0m,
                    BorrowingRows: new[]
                    {
                        new SampleBorrowRow("Kasaysayan ng Pilipinas", "Dec 1", "Dec 15", "Active", "₱0.00")
                    })
            });
        }

        private void WireEvents()
        {
            btnTabSearchEdit.Click += (_, _) => SwitchBottomSection(ManageUserSection.SearchEdit);
            btnTabAddBorrower.Click += (_, _) => SwitchBottomSection(ManageUserSection.AddBorrower);
            btnTabBorrowDeactivate.Click += (_, _) => SwitchBottomSection(ManageUserSection.BorrowDeactivate);

            btnSearchUser.Click += (_, _) => SearchUser();
            txtSearchUser.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SearchUser();
                }
            };

            btnConfirmUpdate.Click += (_, _) => UpdateSelectedUser();
            btnConfirmDeletion.Click += (_, _) => DeactivateSelectedUser();
        }

        private void SearchUser()
        {
            string query = txtSearchUser.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show(this, "Enter an ID No. or Name to search.", "Search user",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SampleUserRecord? match = _users.FirstOrDefault(u =>
                u.IdNo.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                u.FullName.Contains(query, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                MessageBox.Show(this, $"No user matched \"{query}\".", "Not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SelectUser(match);
        }

        private void SelectUser(SampleUserRecord user)
        {
            _selectedUserId = user.IdNo;

            txtSearchUser.Text = user.IdNo;
            lblUserFullName.Text = user.FullName;
            lblUserSubInfo.Text = $"{user.IdNo} · {user.Email}";
            lblRoleBadge.Text = user.Role;

            lblRegisteredLabel.Text = user.IsRegistered ? "Registered" : "Inactive";
            lblRegisteredLabel.ForeColor = user.IsRegistered
                ? Color.FromArgb(24, 128, 68)
                : Color.FromArgb(182, 54, 42);

            string standing = user.CreditScore >= 85 ? "Good standing" : "Watchlist";
            lblCreditScore.Text = $"{user.CreditScore} · {standing}";

            lblEmailVerified.Text = user.IsEmailVerified ? "Verified" : "Unverified";
            lblEmailVerified.ForeColor = user.IsEmailVerified
                ? Color.FromArgb(24, 128, 68)
                : Color.FromArgb(180, 110, 0);

            txtEditName.Text = user.FullName;
            txtEditEmail.Text = user.Email;

            dgvBorrowing.Rows.Clear();
            foreach (SampleBorrowRow row in user.BorrowingRows)
            {
                int rowIdx = dgvBorrowing.Rows.Add(row.BookTitle, row.BorrowedDate, row.DueDate, row.Status, row.Penalty);
                if (string.Equals(row.Status, "Overdue", StringComparison.OrdinalIgnoreCase))
                {
                    dgvBorrowing.Rows[rowIdx].Cells["Status"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                    dgvBorrowing.Rows[rowIdx].Cells["Status"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (string.Equals(row.Status, "Returned", StringComparison.OrdinalIgnoreCase))
                {
                    dgvBorrowing.Rows[rowIdx].Cells["Status"].Style.ForeColor = Color.FromArgb(24, 128, 68);
                }
            }

            string bookWord = user.UnreturnedBooks == 1 ? "book" : "books";
            lblDeactivateBody.Text =
                $"• {user.UnreturnedBooks} unreturned {bookWord}  (Blocked at 1+)\r\n\r\n" +
                $"• ₱{user.PendingPenalty:0.00} pending penalties  (Blocked at ₱20.00+)";

            btnConfirmDeletion.BackColor = user.CanDeactivate
                ? Color.FromArgb(182, 54, 42)
                : Color.FromArgb(228, 148, 140);
        }

        private void UpdateSelectedUser()
        {
            if (string.IsNullOrWhiteSpace(_selectedUserId))
                return;

            int idx = _users.FindIndex(u => u.IdNo == _selectedUserId);
            if (idx < 0) return;

            string updatedName = txtEditName.Text.Trim();
            string updatedEmail = txtEditEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(updatedName) || string.IsNullOrWhiteSpace(updatedEmail))
            {
                MessageBox.Show(this, "Name and Email cannot be empty.", "Update user",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] parts = updatedName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string first = parts.Length > 0 ? parts[0] : updatedName;
            string last = parts.Length > 1 ? parts[1] : string.Empty;

            _users[idx] = _users[idx] with
            {
                FirstName = first,
                LastName = last,
                Email = updatedEmail
            };

            SelectUser(_users[idx]);
            ActivityRecorded?.Invoke(this, $"Updated user profile: {updatedName} ({_users[idx].IdNo})");
            MessageBox.Show(this, "User profile updated.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeactivateSelectedUser()
        {
            if (string.IsNullOrWhiteSpace(_selectedUserId))
                return;

            SampleUserRecord? current = _users.FirstOrDefault(u => u.IdNo == _selectedUserId);
            if (current == null) return;

            if (!current.CanDeactivate)
            {
                MessageBox.Show(
                    this,
                    $"Cannot deactivate {current.FullName} while unreturned books ({current.UnreturnedBooks}) or pending penalties (₱{current.PendingPenalty:0.00}) remain.",
                    "Deactivation blocked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                this,
                $"Deactivate user \"{current.FullName}\" ({current.IdNo})?",
                "Confirm deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes) return;

            int idx = _users.FindIndex(u => u.IdNo == current.IdNo);
            if (idx >= 0)
            {
                _users[idx] = current with { IsRegistered = false };
                SelectUser(_users[idx]);
                ActivityRecorded?.Invoke(this, $"Deactivated user: {current.FullName} ({current.IdNo})");
            }
        }
    }
}