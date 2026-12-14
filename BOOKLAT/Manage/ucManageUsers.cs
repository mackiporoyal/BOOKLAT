#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;
using BOOKLAT.Models;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Manage
{
    public sealed partial class ucManageUsers : UserControl
    {
        private enum ManageUserSection
        {
            SearchEdit,
            AddAdmin,
            AddBorrower,
            BorrowDeactivate
        }

        private readonly List<ManageUserAccount> _users = new();
        private readonly ManageUsersService _service = new();
        private readonly ucAddBorrower _addBorrowerControl = new();
        private readonly ucAddAdmin _addAdminControl = new();
        private readonly DataGridView _directoryGrid = new();
        private readonly Label _directoryCaption = new();
        private readonly SegmentedPillToggle _directoryFilter = new();
        private readonly SplitContainer _directoryDetailsSplit = new();
        private readonly Label _currentBorrowingHeader = new();
        private readonly Label _currentBorrowingSub = new();
        private readonly DataGridView _currentBorrowingGrid = new();
        private ManageUserAccount? _selectedUser;
        private string _currentStaffRole = string.Empty;
        private ManageUserSection _activeSection = ManageUserSection.SearchEdit;

        public event EventHandler<string>? ActivityRecorded;

        public ucManageUsers()
        {
            InitializeComponent();
            BooklatTheme.ApplySearchField(txtSearchUser, height: 38);
            BooklatTheme.ApplyButtonStyle(btnSearchUser, ButtonRole.Primary);
            BooklatTheme.ApplySearchField(txtDeactivateSearch, height: 38);
            BooklatTheme.ApplyButtonStyle(btnDeactivateSearch, ButtonRole.Primary);
            ConfigureBorrowingGrid();
            ConfigureDirectory();
            HostAddAdminControl();
            HostAddBorrowerControl();
            WireEvents();
            SwitchBottomSection(ManageUserSection.SearchEdit);
        }

        public void SetCurrentStaffRole(string role)
        {
            _currentStaffRole = role?.Trim() ?? string.Empty;
            _addAdminControl.SetLibrarianAccess(
                string.Equals(_currentStaffRole, "Librarian", StringComparison.OrdinalIgnoreCase));
            btnTabAddAdmin.Enabled = string.Equals(_currentStaffRole, "Librarian", StringComparison.OrdinalIgnoreCase);
            btnTabAddAdmin.BackColor = btnTabAddAdmin.Enabled ? Color.White : Color.FromArgb(238, 238, 238);
            btnTabAddAdmin.ForeColor = btnTabAddAdmin.Enabled
                ? Color.FromArgb(16, 35, 72)
                : Color.FromArgb(130, 130, 130);
        }

        public async Task<bool> LoadUsersAsync(bool preserveSelection = true)
        {
            try
            {
                IReadOnlyList<ManageUserAccount> accounts = await _service.GetUsersAsync();
                _users.Clear();
                _users.AddRange(accounts);
                RefreshDirectory();
                if (preserveSelection && _selectedUser != null)
                {
                    ManageUserAccount? refreshed = _users.FirstOrDefault(account =>
                        account.AccountType == _selectedUser.AccountType && account.Id == _selectedUser.Id);
                    if (refreshed != null)
                    {
                        SelectUser(refreshed);
                        return true;
                    }
                }

                ClearSelectedUser();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to load user accounts from the database.\r\n{ex.Message}",
                    "Manage users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ConfigureBorrowingGrid()
        {
            dgvBorrowing.Dock = DockStyle.None;
            dgvBorrowing.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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

        private void ConfigureCurrentBorrowingGrid()
        {
            _currentBorrowingHeader.AutoSize = true;
            _currentBorrowingHeader.Font = new Font("Georgia", 11F, FontStyle.Bold);
            _currentBorrowingHeader.ForeColor = Color.FromArgb(16, 35, 72);
            _currentBorrowingHeader.Text = "Current borrowed books";

            _currentBorrowingSub.AutoSize = true;
            _currentBorrowingSub.Font = new Font("Segoe UI", 8.75F);
            _currentBorrowingSub.ForeColor = Color.FromArgb(95, 108, 128);

            _currentBorrowingGrid.AllowUserToAddRows = false;
            _currentBorrowingGrid.AllowUserToDeleteRows = false;
            _currentBorrowingGrid.AllowUserToResizeRows = false;
            _currentBorrowingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _currentBorrowingGrid.BackgroundColor = Color.White;
            _currentBorrowingGrid.BorderStyle = BorderStyle.FixedSingle;
            _currentBorrowingGrid.ColumnHeadersHeight = 28;
            _currentBorrowingGrid.EnableHeadersVisualStyles = false;
            _currentBorrowingGrid.ReadOnly = true;
            _currentBorrowingGrid.RowHeadersVisible = false;
            _currentBorrowingGrid.RowTemplate.Height = 26;
            _currentBorrowingGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _currentBorrowingGrid.MultiSelect = false;
            _currentBorrowingGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 35, 72);
            _currentBorrowingGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _currentBorrowingGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            _currentBorrowingGrid.DefaultCellStyle.Font = new Font("Segoe UI", 8.75F);
            _currentBorrowingGrid.DefaultCellStyle.ForeColor = Color.FromArgb(16, 35, 72);
            _currentBorrowingGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 240, 250);
            _currentBorrowingGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(16, 35, 72);
            _currentBorrowingGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Book",
                HeaderText = "BOOK",
                FillWeight = 46
            });
            _currentBorrowingGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Borrowed",
                HeaderText = "DATE BORROWED",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            _currentBorrowingGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Due",
                HeaderText = "DUE DATE",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            _currentBorrowingGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "STATUS",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            foreach (DataGridViewColumn col in _currentBorrowingGrid.Columns)
                col.HeaderCell.Style.Alignment = col.DefaultCellStyle.Alignment;
        }

        private void ConfigureDirectory()
        {
            _directoryDetailsSplit.Orientation = Orientation.Horizontal;
            _directoryDetailsSplit.FixedPanel = FixedPanel.None;
            _directoryDetailsSplit.IsSplitterFixed = false;
            _directoryDetailsSplit.SplitterWidth = 8;
            _directoryDetailsSplit.Location = new Point(20, 156);
            _directoryDetailsSplit.Size = new Size(
                Math.Max(320, pnlSearchEditView.ClientSize.Width - 40),
                Math.Max(268, pnlSearchEditView.ClientSize.Height - 176));
            _directoryDetailsSplit.Panel1MinSize = 130;
            _directoryDetailsSplit.Panel2MinSize = 130;
            _directoryDetailsSplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchEditView.Controls.Add(_directoryDetailsSplit);
            pnlSearchEditView.Resize += (_, _) => LayoutDirectory();

            pnlSearchEditView.Controls.Remove(pnlProfileStrip);
            pnlSearchEditView.Controls.Remove(pnlEditDivider);
            pnlSearchEditView.Controls.Remove(lblEditSectionTitle);
            pnlSearchEditView.Controls.Remove(lblEditNameCaption);
            pnlSearchEditView.Controls.Remove(txtEditName);
            pnlSearchEditView.Controls.Remove(lblEditEmailCaption);
            pnlSearchEditView.Controls.Remove(txtEditEmail);
            pnlSearchEditView.Controls.Remove(btnConfirmUpdate);
            _directoryDetailsSplit.Panel2.AutoScroll = true;
            _directoryDetailsSplit.Panel2.BackColor = Color.White;
            _directoryDetailsSplit.Panel2.Controls.AddRange(new Control[]
            {
                pnlProfileStrip,
                pnlEditDivider,
                lblEditSectionTitle,
                lblEditNameCaption,
                txtEditName,
                lblEditEmailCaption,
                txtEditEmail,
                btnConfirmUpdate,
                _currentBorrowingHeader,
                _currentBorrowingSub,
                _currentBorrowingGrid
            });

            _directoryCaption.AutoSize = true;
            _directoryCaption.Font = new Font("Georgia", 11F, FontStyle.Bold);
            _directoryCaption.ForeColor = Color.FromArgb(16, 35, 72);
            _directoryCaption.Location = new Point(8, 8);
            _directoryCaption.Text = "Account directory · select a row to open";
            _directoryDetailsSplit.Panel1.Controls.Add(_directoryCaption);

            _directoryFilter.Segments = new[] { "All accounts", "Admins", "Borrowers" };
            _directoryFilter.SelectedIndex = 0;
            _directoryFilter.Size = new Size(360, 32);
            _directoryFilter.SelectedIndexChanged += (_, _) => RefreshDirectory();
            _directoryDetailsSplit.Panel1.Controls.Add(_directoryFilter);
            ConfigureCurrentBorrowingGrid();

            _directoryGrid.AllowUserToAddRows = false;
            _directoryGrid.AllowUserToDeleteRows = false;
            _directoryGrid.AllowUserToResizeRows = false;
            _directoryGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _directoryGrid.BackgroundColor = Color.White;
            _directoryGrid.BorderStyle = BorderStyle.FixedSingle;
            _directoryGrid.ColumnHeadersHeight = 28;
            _directoryGrid.EnableHeadersVisualStyles = false;
            _directoryGrid.ReadOnly = true;
            _directoryGrid.RowHeadersVisible = false;
            _directoryGrid.RowTemplate.Height = 24;
            _directoryGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _directoryGrid.MultiSelect = false;
            _directoryGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 35, 72);
            _directoryGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _directoryGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            _directoryGrid.DefaultCellStyle.Font = new Font("Segoe UI", 8.75F);
            _directoryGrid.DefaultCellStyle.ForeColor = Color.FromArgb(16, 35, 72);
            _directoryGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 240, 250);
            _directoryGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(16, 35, 72);
            _directoryGrid.Columns.Add("Name", "NAME");
            _directoryGrid.Columns.Add("Id", "ID");
            _directoryGrid.Columns.Add("Type", "ACCOUNT TYPE");
            _directoryGrid.Columns.Add("Role", "ROLE");
            _directoryGrid.Columns.Add("Status", "STATUS");
            _directoryGrid.Columns["Name"]!.FillWeight = 25;
            _directoryGrid.Columns["Id"]!.FillWeight = 20;
            _directoryGrid.Columns["Type"]!.FillWeight = 18;
            _directoryGrid.Columns["Role"]!.FillWeight = 22;
            _directoryGrid.Columns["Status"]!.FillWeight = 15;
            _directoryGrid.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && _directoryGrid.Rows[e.RowIndex].Tag is ManageUserAccount account)
                    SelectUser(account);
            };
            txtSearchUser.TextChanged += (_, _) =>
            {
                RefreshDirectory();
                if (_selectedUser != null &&
                    !string.Equals(txtSearchUser.Text.Trim(), _selectedUser.Id, StringComparison.OrdinalIgnoreCase))
                {
                    ClearSelectedUser();
                }
            };
            _directoryDetailsSplit.Panel1.Controls.Add(_directoryGrid);
            LayoutDirectory();
        }

        private void LayoutDirectory()
        {
            int width = Math.Max(320, pnlSearchEditView.ClientSize.Width - 40);
            int height = Math.Max(268, pnlSearchEditView.ClientSize.Height - 176);
            _directoryDetailsSplit.Bounds = new Rectangle(20, 156, width, height);
            int targetDistance = Math.Clamp((height - _directoryDetailsSplit.SplitterWidth) * 44 / 100,
                _directoryDetailsSplit.Panel1MinSize,
                height - _directoryDetailsSplit.Panel2MinSize - _directoryDetailsSplit.SplitterWidth);
            if (_directoryDetailsSplit.SplitterDistance != targetDistance)
                _directoryDetailsSplit.SplitterDistance = targetDistance;

            _directoryFilter.Location = new Point(
                Math.Max(8, _directoryDetailsSplit.Panel1.ClientSize.Width - _directoryFilter.Width - 8), 4);
            _directoryGrid.Location = new Point(8, 40);
            _directoryGrid.Size = new Size(
                Math.Max(120, _directoryDetailsSplit.Panel1.ClientSize.Width - 16),
                Math.Max(60, _directoryDetailsSplit.Panel1.ClientSize.Height - 48));

            int detailsWidth = Math.Max(320, _directoryDetailsSplit.Panel2.ClientSize.Width - 24);
            pnlProfileStrip.Location = new Point(12, 10);
            pnlProfileStrip.Size = new Size(detailsWidth, 82);
            lblUserFullName.Location = new Point(18, 32);
            lblUserSubInfo.Location = new Point(18, 58);
            lblRoleStatusCaption.Location = new Point(320, 12);
            lblRoleBadge.Location = new Point(320, 34);
            lblRegisteredLabel.Location = new Point(320, 59);
            lblCreditCaption.Location = new Point(540, 12);
            lblCreditScore.Location = new Point(540, 36);
            lblEmailStatusCaption.Location = new Point(750, 12);
            lblEmailVerified.Location = new Point(750, 36);
            txtEditName.Width = Math.Max(160, detailsWidth / 2 - 24);
            _currentBorrowingHeader.Location = new Point(12, 112);
            _currentBorrowingSub.Location = new Point(12, 138);
            _currentBorrowingGrid.Location = new Point(12, 160);
            _currentBorrowingGrid.Size = new Size(detailsWidth, 142);
            pnlEditDivider.Location = new Point(12, 314);
            pnlEditDivider.Size = new Size(detailsWidth, 1);
            lblEditSectionTitle.Location = new Point(12, 324);
            lblEditNameCaption.Location = new Point(12, 354);
            txtEditName.Location = new Point(12, 372);
            lblEditEmailCaption.Location = new Point(detailsWidth / 2, 354);
            txtEditEmail.Location = new Point(detailsWidth / 2, 372);
            txtEditEmail.Width = Math.Max(160, detailsWidth / 2 - 12);
            btnConfirmUpdate.Location = new Point(12, 412);
            btnConfirmUpdate.Size = new Size(180, 34);
            _directoryDetailsSplit.Panel2.AutoScrollMinSize = new Size(0, 458);
        }

        private void RefreshDirectory()
        {
            if (_directoryGrid.Columns.Count == 0)
                return;

            string query = txtSearchUser.Text.Trim();
            string filter = _directoryFilter.SelectedText;
            IEnumerable<ManageUserAccount> matches = _users.Where(account => account.IsActive);
            if (filter == "Admins")
                matches = matches.Where(account => account.AccountType == "Admin");
            else if (filter == "Borrowers")
                matches = matches.Where(account => account.AccountType == "Borrower");

            if (!string.IsNullOrWhiteSpace(query))
            {
                matches = matches.Where(account =>
                    account.Id.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    account.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    account.Email.Contains(query, StringComparison.OrdinalIgnoreCase));
            }

            List<ManageUserAccount> visibleAccounts = matches.ToList();
            _directoryCaption.Text = visibleAccounts.Count == 0
                ? "Account directory · no matching accounts"
                : $"Account directory · {visibleAccounts.Count} account{(visibleAccounts.Count == 1 ? string.Empty : "s")} · select a row to open";
            _directoryGrid.Rows.Clear();
            foreach (ManageUserAccount account in visibleAccounts)
            {
                int rowIndex = _directoryGrid.Rows.Add(
                    account.FullName,
                    account.Id,
                    account.AccountType,
                    account.Role,
                    account.AccountType == "Borrower" && !account.IsVerified ? "For approval" : "Active");
                _directoryGrid.Rows[rowIndex].Tag = account;
            }
        }

        private void HostAddAdminControl()
        {
            _addAdminControl.Dock = DockStyle.Fill;
            _addAdminControl.BackRequested += (_, _) => SwitchBottomSection(ManageUserSection.SearchEdit);
            _addAdminControl.StaffAdded += AddAdminStaffAsync;
            pnlAddAdminHost.Controls.Add(_addAdminControl);
            _addAdminControl.SetLibrarianAccess(false);
        }

        private async void AddAdminStaffAsync(object? sender, AdminStaffCommand command)
        {
            try
            {
                await _service.AddAdminStaffAsync(command, _currentStaffRole);
                txtSearchUser.Clear();
                if (!await LoadUsersAsync(preserveSelection: false))
                {
                    SwitchBottomSection(ManageUserSection.SearchEdit);
                    MessageBox.Show(this, "The admin account was created, but the account directory could not be refreshed.",
                        "Admin created", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SwitchBottomSection(ManageUserSection.SearchEdit);
                MessageBox.Show(this, $"Admin account '{command.Username}' created. Share the username and temporary password securely with the staff member.",
                    "Admin account created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActivityRecorded?.Invoke(this, $"Added admin account: {command.Username} ({command.Role})");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to create admin account.\r\n{ex.Message}",
                    "Admin not created", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HostAddBorrowerControl()
        {
            _addBorrowerControl.Dock = DockStyle.Fill;
            _addBorrowerControl.BackRequested += (_, _) => SwitchBottomSection(ManageUserSection.SearchEdit);
            _addBorrowerControl.BorrowerAdded += AddBorrowerAsync;
            pnlAddBorrowerHost.Controls.Add(_addBorrowerControl);
        }

        private async void AddBorrowerAsync(object? sender, ManageBorrowerCommand command)
        {
            try
            {
                await _service.AddBorrowerAsync(command);
                if (!await LoadUsersAsync())
                {
                    SwitchBottomSection(ManageUserSection.SearchEdit);
                    MessageBox.Show(this, "The borrower was created, but the account list could not be refreshed.",
                        "Borrower created", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ManageUserAccount? added = _users.FirstOrDefault(account =>
                    account.AccountType == "Borrower" && account.Id == command.Id);
                if (added != null)
                {
                    SelectUser(added);
                    ActivityRecorded?.Invoke(this, $"Added borrower: {added.FullName} ({added.Id})");
                }
                SwitchBottomSection(ManageUserSection.SearchEdit);
                MessageBox.Show(this,
                    "Borrower account created after email verification. Verify the borrower's identity before they borrow.",
                    "Borrower added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to add borrower.\r\n{ex.Message}",
                    "Borrower not added", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SwitchBottomSection(ManageUserSection section)
        {
            _activeSection = section;

            Color navy = Color.FromArgb(16, 35, 72);
            Color gold = Color.FromArgb(245, 180, 0);

            btnTabSearchEdit.BackColor = section == ManageUserSection.SearchEdit ? navy : Color.White;
            btnTabSearchEdit.ForeColor = section == ManageUserSection.SearchEdit ? Color.White : navy;

            btnTabAddAdmin.BackColor = section == ManageUserSection.AddAdmin ? navy : Color.White;
            btnTabAddAdmin.ForeColor = section == ManageUserSection.AddAdmin ? Color.White : navy;
            btnTabAddAdmin.Enabled = string.Equals(_currentStaffRole, "Librarian", StringComparison.OrdinalIgnoreCase);
            if (!btnTabAddAdmin.Enabled)
            {
                btnTabAddAdmin.BackColor = Color.FromArgb(238, 238, 238);
                btnTabAddAdmin.ForeColor = Color.FromArgb(130, 130, 130);
            }

            btnTabAddBorrower.BackColor = section == ManageUserSection.AddBorrower ? navy : gold;
            btnTabAddBorrower.ForeColor = section == ManageUserSection.AddBorrower ? Color.White : navy;

            btnTabBorrowDeactivate.BackColor = section == ManageUserSection.BorrowDeactivate ? navy : Color.White;
            btnTabBorrowDeactivate.ForeColor = section == ManageUserSection.BorrowDeactivate ? Color.White : navy;

            if (section == ManageUserSection.AddAdmin)
            {
                if (!string.Equals(_currentStaffRole, "Librarian", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this, "Only a librarian can create admin accounts.", "Librarian access required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    section = ManageUserSection.SearchEdit;
                    _activeSection = section;
                }
                else
                {
                    _addAdminControl.ResetForm();
                }
            }
            if (section == ManageUserSection.AddBorrower)
            {
                _addBorrowerControl.ResetForm();
            }

            pnlSearchEditView.Visible = section == ManageUserSection.SearchEdit;
            pnlAddAdminHost.Visible = section == ManageUserSection.AddAdmin;
            pnlAddBorrowerHost.Visible = section == ManageUserSection.AddBorrower;
            pnlBorrowDeactivateView.Visible = section == ManageUserSection.BorrowDeactivate;
        }

        private void WireEvents()
        {
            btnTabSearchEdit.Click += (_, _) => SwitchBottomSection(ManageUserSection.SearchEdit);
            btnTabAddAdmin.Click += (_, _) => SwitchBottomSection(ManageUserSection.AddAdmin);
            btnTabAddBorrower.Click += (_, _) => SwitchBottomSection(ManageUserSection.AddBorrower);
            btnTabBorrowDeactivate.Click += (_, _) => SwitchBottomSection(ManageUserSection.BorrowDeactivate);
            btnSearchUser.Click += async (_, _) => await SearchUserAsync(txtSearchUser.Text);
            txtSearchUser.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await SearchUserAsync(txtSearchUser.Text);
                }
            };
            btnDeactivateSearch.Click += async (_, _) => await FindBorrowerToDeactivateAsync();
            txtDeactivateSearch.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await FindBorrowerToDeactivateAsync();
                }
            };
            btnConfirmUpdate.Click += async (_, _) => await UpdateSelectedUserAsync();
            btnConfirmDeletion.Click += async (_, _) => await DeactivateSelectedBorrowerAsync();
        }

        private async Task SearchUserAsync(string searchText)
        {
            string query = searchText.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show(this, "Enter an ID, name, or email to search.", "Search user",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!await LoadUsersAsync(preserveSelection: false))
                return;

            List<ManageUserAccount> matches = _users.Where(account =>
                account.Id.Equals(query, StringComparison.OrdinalIgnoreCase)).ToList();
            if (matches.Count == 0)
            {
                matches = _users.Where(account =>
                    account.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    account.Email.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (matches.Count == 0)
            {
                MessageBox.Show(this, $"No account matched \"{query}\".", "Not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (matches.Count > 1)
            {
                MessageBox.Show(this, $"{matches.Count} accounts matched. Choose the correct account from the directory or search by ID.",
                    "Multiple matches", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SelectUser(matches[0]);
        }

        private async Task FindBorrowerToDeactivateAsync()
        {
            string query = txtDeactivateSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show(this, "Enter a borrower ID, name, or email.", "Find borrower",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!await LoadUsersAsync(preserveSelection: false))
                return;

            List<ManageUserAccount> matches = _users
                .Where(account => account.AccountType == "Borrower" &&
                    account.Id.Equals(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (matches.Count == 0)
            {
                matches = _users.Where(account => account.AccountType == "Borrower" &&
                    (account.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                     account.Email.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
            }
            if (matches.Count == 0)
            {
                MessageBox.Show(this, $"No borrower matched \"{query}\".", "Not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (matches.Count > 1)
            {
                MessageBox.Show(this, $"{matches.Count} borrowers matched. Search by the borrower's ID for a precise result.",
                    "Multiple matches", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SelectUser(matches[0]);
        }

        private void SelectUser(ManageUserAccount user)
        {
            _selectedUser = user;
            txtSearchUser.Text = user.Id;
            lblUserFullName.Text = user.FullName;
            lblUserSubInfo.Text = $"{user.Id} · {user.Email}";
            lblRoleBadge.Text = $"{user.AccountType} · {user.Role}";

            bool pendingApproval = user.AccountType == "Borrower" && user.IsActive && !user.IsVerified;
            lblRegisteredLabel.Text = pendingApproval ? "For approval" : user.IsActive ? "Active" : "Inactive";
            lblRegisteredLabel.ForeColor = pendingApproval
                ? Color.FromArgb(180, 110, 0)
                : user.IsActive
                    ? Color.FromArgb(24, 128, 68)
                    : Color.FromArgb(182, 54, 42);

            lblCreditCaption.Text = user.AccountType == "Borrower" ? "CREDIT SCORE" : "ACCOUNT GROUP";
            lblCreditScore.Text = user.AccountType == "Borrower"
                ? $"{user.CreditScore} · {(user.CreditScore >= 80 ? "Good standing" : user.CreditScore >= 60 ? "Warning" : "Suspended") }"
                : "Library staff";
            lblEmailStatusCaption.Text = user.AccountType == "Borrower" ? "VERIFICATION" : "ACCOUNT TYPE";
            lblEmailVerified.Text = user.AccountType == "Borrower"
                ? !user.IsActive ? "Inactive" : user.IsVerified ? "Verified" : "Needs verification"
                : "Admin";
            lblEmailVerified.ForeColor = user.AccountType == "Borrower" && user.IsActive && !user.IsVerified
                ? Color.FromArgb(180, 110, 0)
                : user.AccountType == "Borrower" && !user.IsActive
                    ? Color.FromArgb(182, 54, 42)
                    : Color.FromArgb(24, 128, 68);

            txtEditName.Text = user.FullName;
            txtEditEmail.Text = user.Email;
            RefreshCurrentBorrowingRows(user);
            dgvBorrowing.Rows.Clear();
            lblBorrowingSub.Text = user.AccountType == "Admin"
                ? "Staff accounts do not have borrower loan history."
                : user.BorrowingRows.Count == 0
                    ? "No borrowing history has been recorded for this borrower."
                    : "Loan history and return status for the selected borrower.";
            foreach (ManageUserLoan loan in user.BorrowingRows)
            {
                string penalty = loan.PendingPenalty > 0m ? $"₱{loan.PendingPenalty:0.00}" : "₱0.00";
                int rowIndex = dgvBorrowing.Rows.Add(
                    loan.Title,
                    loan.BorrowedAt.ToString("MMM d, yyyy"),
                    loan.DueDate.ToString("MMM d, yyyy"),
                    loan.Status,
                    penalty);
                if (string.Equals(loan.Status, "Overdue", StringComparison.OrdinalIgnoreCase))
                {
                    dgvBorrowing.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                    dgvBorrowing.Rows[rowIndex].Cells["Status"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (string.Equals(loan.Status, "Returned", StringComparison.OrdinalIgnoreCase))
                {
                    dgvBorrowing.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(24, 128, 68);
                }
            }

            string bookWord = user.UnreturnedBooks == 1 ? "book" : "books";
            lblDeactivateTargetInfo.Text = user.AccountType == "Borrower"
                ? $"{user.FullName} ({user.Id}) · {(user.IsActive ? "Active" : "Inactive")}"
                : "Select a borrower account to deactivate.";
            lblDeactivateBody.Text = user.AccountType == "Borrower"
                ? $"• {user.UnreturnedBooks} unreturned {bookWord}\r\n\r\n• ₱{user.PendingPenalty:0.00} unpaid fines"
                : "Admin accounts are managed by the library administrator and cannot be deactivated here.";
            txtDeactivateSearch.Text = user.AccountType == "Borrower" ? user.Id : string.Empty;
            btnConfirmDeletion.Enabled = user.AccountType == "Borrower" && user.IsActive && user.CanDeactivate;
            btnConfirmDeletion.BackColor = btnConfirmDeletion.Enabled
                ? Color.FromArgb(182, 54, 42)
                : Color.FromArgb(228, 148, 140);
        }

        private void RefreshCurrentBorrowingRows(ManageUserAccount user)
        {
            _currentBorrowingGrid.Rows.Clear();
            ManageUserLoan[] currentLoans = user.BorrowingRows
                .Where(loan => string.Equals(loan.Status, BorrowTransactionStatuses.Active, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(loan.Status, BorrowTransactionStatuses.Overdue, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(loan.Status, BorrowTransactionStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase))
                .OrderBy(loan => loan.DueDate)
                .ToArray();

            _currentBorrowingSub.Text = user.AccountType == "Admin"
                ? "Staff accounts do not have borrower loans."
                : currentLoans.Length == 0
                    ? "No books are currently borrowed by this user."
                    : $"{currentLoans.Length} book{(currentLoans.Length == 1 ? string.Empty : "s")} currently out · due dates shown below.";

            foreach (ManageUserLoan loan in currentLoans)
            {
                string status = loan.Status;
                if (string.Equals(status, BorrowTransactionStatuses.Active, StringComparison.OrdinalIgnoreCase) &&
                    loan.DueDate.Date < DateTime.Today)
                    status = BorrowTransactionStatuses.Overdue;

                int rowIndex = _currentBorrowingGrid.Rows.Add(
                    loan.Title,
                    loan.BorrowedAt.ToString("MMM d, yyyy"),
                    loan.DueDate.ToString("MMM d, yyyy"),
                    status == BorrowTransactionStatuses.ReturnPending ? "Return pending" : status);
                if (status == BorrowTransactionStatuses.Overdue)
                {
                    _currentBorrowingGrid.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(182, 54, 42);
                    _currentBorrowingGrid.Rows[rowIndex].Cells["Status"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (status == BorrowTransactionStatuses.ReturnPending)
                {
                    _currentBorrowingGrid.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(180, 110, 0);
                }
            }
        }

        private void ClearSelectedUser()
        {
            _selectedUser = null;
            lblUserFullName.Text = "Search for an account";
            lblUserSubInfo.Text = "Search by ID, name, or email to see account details.";
            lblRoleBadge.Text = "No account selected";
            lblRegisteredLabel.Text = "—";
            lblCreditScore.Text = "—";
            lblEmailVerified.Text = "—";
            txtEditName.Clear();
            txtEditEmail.Clear();
            _currentBorrowingGrid.Rows.Clear();
            _currentBorrowingSub.Text = "Select a borrower to view current books and due dates.";
            dgvBorrowing.Rows.Clear();
            lblDeactivateTargetInfo.Text = "Search for a borrower to view deactivation eligibility.";
            lblDeactivateBody.Text = "Unreturned loans and pending penalties must be resolved first.";
            btnConfirmDeletion.Enabled = false;
        }

        private async Task UpdateSelectedUserAsync()
        {
            if (_selectedUser == null)
            {
                MessageBox.Show(this, "Search for and select an account first.", "Update user",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string updatedName = txtEditName.Text.Trim();
            int lastSpace = updatedName.LastIndexOf(' ');
            if (lastSpace <= 0 || lastSpace == updatedName.Length - 1)
            {
                MessageBox.Show(this, "Enter both a first and last name.", "Update user",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = updatedName[..lastSpace].Trim();
            string lastName = updatedName[(lastSpace + 1)..].Trim();
            try
            {
                if (_selectedUser.AccountType == "Borrower")
                    await _service.UpdateBorrowerAsync(_selectedUser.Id, firstName, lastName, txtEditEmail.Text);
                else if (int.TryParse(_selectedUser.Id, out int staffId))
                    await _service.UpdateStaffAsync(staffId, firstName, lastName, txtEditEmail.Text);
                else
                    throw new InvalidOperationException("The selected admin account has an invalid ID.");

                string updatedId = _selectedUser.Id;
                string accountType = _selectedUser.AccountType;
                if (!await LoadUsersAsync())
                {
                    MessageBox.Show(this, "The profile was saved, but the account list could not be refreshed.",
                        "Profile saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ManageUserAccount? updated = _users.FirstOrDefault(account =>
                    account.AccountType == accountType && account.Id == updatedId);
                if (updated != null) SelectUser(updated);
                ActivityRecorded?.Invoke(this, $"Updated {accountType.ToLowerInvariant()} profile: {updatedName} ({updatedId})");
                MessageBox.Show(this, "Account profile updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to update account.\r\n{ex.Message}",
                    "Update failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DeactivateSelectedBorrowerAsync()
        {
            if (_selectedUser == null || _selectedUser.AccountType != "Borrower")
            {
                MessageBox.Show(this, "Search for a borrower account first.", "Deactivate borrower",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!_selectedUser.CanDeactivate)
            {
                MessageBox.Show(this,
                    $"Cannot deactivate {_selectedUser.FullName} while unreturned books ({_selectedUser.UnreturnedBooks}) or unpaid fines (₱{_selectedUser.PendingPenalty:0.00}) remain.",
                    "Deactivation blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ManageUserAccount borrower = _selectedUser;
            DialogResult confirm = MessageBox.Show(this,
                $"Deactivate borrower \"{borrower.FullName}\" ({borrower.Id})? Their account will be retained for history.",
                "Confirm deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await _service.DeactivateBorrowerAsync(borrower.Id);
                await LoadUsersAsync();
                ActivityRecorded?.Invoke(this, $"Deactivated borrower: {borrower.FullName} ({borrower.Id})");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to deactivate borrower.\r\n{ex.Message}",
                    "Deactivation failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}