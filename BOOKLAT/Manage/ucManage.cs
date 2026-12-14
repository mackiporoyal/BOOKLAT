#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;

namespace BOOKLAT.UI.Manage
{
    public sealed partial class ucManage : UserControl
    {
        private sealed record SeededStaffUser(
            int StaffId,
            string Username,
            string Password,
            string DisplayName,
            string Role);

        private static readonly IReadOnlyList<SeededStaffUser> SeededStaff =
        [
            new(1, "1", "1", "bSales", "Librarian"),
            new(2, "librarian", "Booklat@123", "Maria Santos", "Librarian"),
            new(3, "admin", "Admin@123", "Juan Dela Cruz", "Admin")
        ];

        private readonly Color _navy = Color.FromArgb(16, 35, 72);
        private readonly Color _cream = Color.FromArgb(250, 246, 238);
        private readonly Color _muted = Color.FromArgb(95, 108, 128);
        private readonly Color _borderTan = Color.FromArgb(224, 218, 206);

        private readonly Panel _pnlManageLogin = new();
        private readonly Panel _pnlManageWorkspace = new();
        private readonly Panel _pnlSubTabs = new();
        private readonly Panel _pnlTabHost = new();
        private readonly ucManageBooksThesis _manageBooksThesis = new();
        private readonly ucManageUsers _manageUsers = new();
        private readonly ManageUsersService _staffAuthentication = new();
        private readonly ucManageRequests _manageRequests = new();
        private readonly ucManageReports _manageReports = new();
        private readonly ucManageActivitylog _manageActivityLog = new();
        private readonly Label _lblPlaceholder = new();

        private Button? _btnRequestsTab;
        private string _activeSubTab = "Books & Thesis";

        private TextBox _txtUsername = null!;
        private TextBox _txtPassword = null!;
        private Button _btnShowPass = null!;
        private Label _lblError = null!;
        private Label _lblSessionPill = null!;
        private Panel _pnlSignInCard = null!;

        private bool _isSignedIn;
        private int _currentStaffId;
        private string _currentUser = "bSales";
        private string _currentRole = "Librarian";

        public bool IsSignedIn => _isSignedIn;
        public string CurrentUser => _currentUser;
        public string CurrentRole => _currentRole;

        public ucManage()
        {
            Dock = DockStyle.Fill;
            BackColor = _cream;

            BuildLoginPanel();
            BuildWorkspacePanel();
            WireChildViews();

            Controls.AddRange(new Control[] { _pnlManageWorkspace, _pnlManageLogin });
            VisibleChanged += (_, _) =>
            {
                if (Visible && _isSignedIn && string.Equals(_activeSubTab, "Books & Thesis", StringComparison.Ordinal))
                    _ = _manageBooksThesis.LoadCatalogAsync(_currentStaffId);
            };
            ApplyState();
        }

        public void FocusLoginIfSignedOut()
        {
            if (!_isSignedIn)
            {
                _txtUsername.Focus();
            }
        }

        private string ActorLabel => $"{_currentUser} · {_currentRole}";

        private void WireChildViews()
        {
            _manageBooksThesis.ActivityRecorded += (_, entry) =>
                _manageActivityLog.RecordActivity(entry, category: "Book", actor: ActorLabel);

            _manageUsers.ActivityRecorded += (_, entry) =>
                _manageActivityLog.RecordActivity(entry, category: "User", actor: ActorLabel);

            _manageRequests.ActivityRecorded += (_, entry) =>
                _manageActivityLog.RecordActivity(entry, category: "System", actor: ActorLabel);

            _manageReports.ActivityRecorded += (_, entry) =>
                _manageActivityLog.RecordActivity(entry, category: "Report", actor: ActorLabel);

            _manageRequests.PendingCountChanged += (_, pendingCount) =>
            {
                if (_btnRequestsTab != null)
                {
                    _btnRequestsTab.Text = $"Requests  {pendingCount}";
                }
            };
        }

        private void BuildLoginPanel()
        {
            _pnlManageLogin.Dock = DockStyle.Fill;
            _pnlManageLogin.BackColor = _cream;

            var lblEyebrow = new Label
            {
                Text = "Library administration",
                Font = new Font("Segoe UI", 8.75F),
                ForeColor = _muted,
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = "Manage",
                Font = new Font("Georgia", 22F, FontStyle.Bold),
                ForeColor = _navy,
                AutoSize = true
            };

            _pnlSignInCard = new Panel
            {
                Size = new Size(440, 368),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var topNavyBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 3,
                BackColor = _navy
            };

            var lblCardTitle = new Label
            {
                Text = "Staff sign in",
                Font = new Font("Georgia", 15F, FontStyle.Bold),
                ForeColor = _navy,
                Location = new Point(26, 24),
                AutoSize = true
            };

            var lblCardSub = new Label
            {
                Text = "Librarians, staff and student assistants only.",
                Font = new Font("Segoe UI", 8.75F),
                ForeColor = _muted,
                Location = new Point(26, 56),
                AutoSize = true
            };

            var lblUser = new Label
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = _navy,
                Location = new Point(26, 94),
                AutoSize = true
            };

            _txtUsername = new TextBox
            {
                Location = new Point(26, 114),
                Size = new Size(386, 34),
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = _navy,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPass = new Label
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = _navy,
                Location = new Point(26, 160),
                AutoSize = true
            };

            _txtPassword = new TextBox
            {
                Location = new Point(26, 180),
                Size = new Size(312, 34),
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = _navy,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            _txtPassword.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SignIn();
                }
            };

            _btnShowPass = new Button
            {
                Text = "Show",
                Location = new Point(346, 180),
                Size = new Size(66, 34),
                BackColor = Color.White,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            _btnShowPass.FlatAppearance.BorderColor = _navy;
            _btnShowPass.FlatAppearance.BorderSize = 1;
            _btnShowPass.Click += (_, _) =>
            {
                bool reveal = _txtPassword.UseSystemPasswordChar;
                _txtPassword.UseSystemPasswordChar = !reveal;
                _btnShowPass.Text = reveal ? "Hide" : "Show";
            };

            var btnSignIn = new Button
            {
                Text = "Sign in",
                Location = new Point(26, 228),
                Size = new Size(386, 40),
                BackColor = _navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.Click += (_, _) => SignIn();

            _lblError = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = Color.FromArgb(182, 54, 42),
                Location = new Point(26, 274),
                Size = new Size(386, 18)
            };

            var lblHelp = new Label
            {
                Text = "You stay signed in while you use other menus. Coming back to\nManage asks for your own PIN, which you set after your first\nsign-in. No account yet? An admin adds staff accounts.",
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = _muted,
                Location = new Point(26, 294),
                Size = new Size(386, 56)
            };

            _pnlSignInCard.Controls.AddRange(new Control[]
            {
                topNavyBar,
                lblCardTitle,
                lblCardSub,
                lblUser,
                _txtUsername,
                lblPass,
                _txtPassword,
                _btnShowPass,
                btnSignIn,
                _lblError,
                lblHelp
            });

            _pnlManageLogin.Resize += (_, _) =>
            {
                int centerX = Math.Max(32, (_pnlManageLogin.Width - _pnlSignInCard.Width) / 2);
                int topY = Math.Max(28, (_pnlManageLogin.Height - (_pnlSignInCard.Height + 68)) / 2);
                lblEyebrow.Location = new Point(centerX, topY);
                lblTitle.Location = new Point(centerX - 1, topY + 18);
                _pnlSignInCard.Location = new Point(centerX, topY + 66);
            };

            _pnlManageLogin.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, _pnlSignInCard });
        }

        private void BuildWorkspacePanel()
        {
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = _cream
            };

            var lblEyebrow = new Label
            {
                Text = "Library administration",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = _muted,
                Location = new Point(32, 12),
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = "Manage",
                Font = new Font("Georgia", 21F, FontStyle.Bold),
                ForeColor = _navy,
                Location = new Point(30, 30),
                AutoSize = true
            };

            _lblSessionPill = new Label
            {
                Size = new Size(165, 34),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _lblSessionPill.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new RectangleF(0.5F, 0.5F, _lblSessionPill.Width - 1F, _lblSessionPill.Height - 1F);
                using GraphicsPath path = RoundedRect(rect, 6F);
                using var brush = new SolidBrush(_navy);
                e.Graphics.Clear(_cream);
                e.Graphics.FillPath(brush, path);
                using var font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString($"•  {_currentUser} · {_currentRole}", font, Brushes.White, rect, sf);
            };

            var btnSignOut = new Button
            {
                Text = "Sign out",
                Size = new Size(88, 34),
                BackColor = Color.White,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnSignOut.FlatAppearance.BorderColor = _navy;
            btnSignOut.FlatAppearance.BorderSize = 1;
            btnSignOut.Click += (_, _) => SignOut();

            pnlHeader.Resize += (_, _) =>
            {
                btnSignOut.Location = new Point(pnlHeader.Width - 32 - btnSignOut.Width, 24);
                _lblSessionPill.Location = new Point(btnSignOut.Left - 10 - _lblSessionPill.Width, 24);
            };

            pnlHeader.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, _lblSessionPill, btnSignOut });

            _pnlSubTabs.Dock = DockStyle.Top;
            _pnlSubTabs.Height = 40;
            _pnlSubTabs.BackColor = _cream;

            string[] tabs = { "Books & Thesis", "Users", "Requests  4", "Reports", "Activity Log" };
            int left = 32;
            foreach (string tab in tabs)
            {
                bool isBooksThesis = tab == "Books & Thesis";
                var btnTab = new Button
                {
                    Text = tab,
                    Tag = tab.StartsWith("Requests", StringComparison.Ordinal) ? "Requests" : tab,
                    Location = new Point(left, 2),
                    Size = new Size(124, 38),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                    BackColor = isBooksThesis ? _navy : Color.FromArgb(245, 240, 230),
                    ForeColor = isBooksThesis ? Color.White : _navy,
                    UseMnemonic = false,
                    UseVisualStyleBackColor = false
                };
                btnTab.FlatAppearance.BorderColor = _borderTan;
                btnTab.FlatAppearance.BorderSize = isBooksThesis ? 0 : 1;

                if (tab.StartsWith("Requests", StringComparison.Ordinal))
                {
                    _btnRequestsTab = btnTab;
                }

                string tabKey = (string)btnTab.Tag;
                btnTab.Click += (_, _) => SelectSubTab(tabKey);

                _pnlSubTabs.Controls.Add(btnTab);
                left += 128;
            }

            var pnlRule = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = _borderTan
            };

            _pnlTabHost.Dock = DockStyle.Fill;
            _pnlTabHost.BackColor = _cream;

            _manageBooksThesis.Dock = DockStyle.Fill;
            _manageUsers.Dock = DockStyle.Fill;
            _manageRequests.Dock = DockStyle.Fill;
            _manageReports.Dock = DockStyle.Fill;
            _manageActivityLog.Dock = DockStyle.Fill;

            _lblPlaceholder.Dock = DockStyle.Fill;
            _lblPlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            _lblPlaceholder.Font = new Font("Segoe UI", 10F);
            _lblPlaceholder.ForeColor = _muted;
            _lblPlaceholder.Visible = false;

            _pnlTabHost.Controls.AddRange(new Control[]
            {
                _lblPlaceholder,
                _manageActivityLog,
                _manageReports,
                _manageRequests,
                _manageUsers,
                _manageBooksThesis
            });

            _pnlManageWorkspace.Dock = DockStyle.Fill;
            _pnlManageWorkspace.BackColor = _cream;
            _pnlManageWorkspace.Controls.AddRange(new Control[]
            {
                _pnlTabHost,
                pnlRule,
                _pnlSubTabs,
                pnlHeader
            });

            SelectSubTab("Books & Thesis");
        }

        private void SelectSubTab(string tabKey)
        {
            _activeSubTab = tabKey;

            foreach (Control ctrl in _pnlSubTabs.Controls)
            {
                if (ctrl is not Button btn) continue;
                string btnKey = btn.Tag as string ?? btn.Text;
                bool active = string.Equals(btnKey, tabKey, StringComparison.Ordinal);
                btn.BackColor = active ? _navy : Color.FromArgb(245, 240, 230);
                btn.ForeColor = active ? Color.White : _navy;
                btn.FlatAppearance.BorderSize = active ? 0 : 1;
            }

            bool isBooksThesis = string.Equals(tabKey, "Books & Thesis", StringComparison.Ordinal)
                              || string.Equals(tabKey, "Books_Thesis", StringComparison.Ordinal);
            bool isUsers = string.Equals(tabKey, "Users", StringComparison.Ordinal);
            bool isRequests = string.Equals(tabKey, "Requests", StringComparison.Ordinal);
            bool isReports = string.Equals(tabKey, "Reports", StringComparison.Ordinal);
            bool isActivityLog = string.Equals(tabKey, "Activity Log", StringComparison.Ordinal);

            _manageBooksThesis.Visible = isBooksThesis;
            _manageUsers.Visible = isUsers;
            _manageRequests.Visible = isRequests;
            _manageReports.Visible = isReports;
            _manageActivityLog.Visible = isActivityLog;
            _lblPlaceholder.Visible = !isBooksThesis && !isUsers && !isRequests && !isReports && !isActivityLog;

            if (isBooksThesis && _isSignedIn && _currentStaffId > 0)
            {
                _ = _manageBooksThesis.LoadCatalogAsync(_currentStaffId);
            }

            if (!isBooksThesis && !isUsers && !isRequests && !isReports && !isActivityLog)
            {
                _lblPlaceholder.Text = $"{tabKey} content placeholder";
            }

            if (isUsers && _isSignedIn)
            {
                _ = _manageUsers.LoadUsersAsync();
            }
            if (isActivityLog && _isSignedIn)
            {
                _ = _manageActivityLog.LoadEntriesAsync();
            }
            if (isRequests && _isSignedIn)
            {
                _ = _manageRequests.LoadRequestsAsync();
            }
        }

        private async void SignIn()
        {
            _lblError.Text = string.Empty;
            string userInput = _txtUsername.Text.Trim();
            string passInput = _txtPassword.Text;

            if (string.IsNullOrWhiteSpace(userInput) || string.IsNullOrWhiteSpace(passInput))
            {
                _lblError.Text = "Please enter both username and password.";
                return;
            }

            AuthenticatedStaff? databaseStaff;
            try
            {
                databaseStaff = await _staffAuthentication.AuthenticateStaffAsync(userInput, passInput);
            }
            catch (Exception ex)
            {
                _lblError.Text = $"Unable to check staff sign-in with the database: {ex.Message}";
                return;
            }

            SeededStaffUser? matched = null;
            int staffId;
            if (databaseStaff != null)
            {
                _currentUser = $"{databaseStaff.FirstName} {databaseStaff.LastName}".Trim();
                _currentRole = databaseStaff.Role;
                staffId = databaseStaff.Id;
            }
            else
            {
                matched = SeededStaff.FirstOrDefault(u =>
                    string.Equals(u.Username, userInput, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(u.Password, passInput, StringComparison.Ordinal));
                if (matched == null)
                {
                    _lblError.Text = "Invalid username or password.";
                    return;
                }

                _currentUser = matched.DisplayName;
                _currentRole = matched.Role;
                staffId = matched.StaffId;
            }

            _isSignedIn = true;
            _currentStaffId = staffId;
            _manageActivityLog.SetCurrentStaffId(staffId);

            _txtPassword.Clear();
            _txtPassword.UseSystemPasswordChar = true;
            _btnShowPass.Text = "Show";
            _lblSessionPill.Invalidate();

            _manageActivityLog.RecordActivity(
                $"Signed in to Manage workspace as {ActorLabel}.",
                category: "System",
                action: "Staff Sign In",
                actor: ActorLabel);

            _manageUsers.SetCurrentStaffRole(_currentRole);
            _manageRequests.SetCurrentStaffId(staffId);
            SelectSubTab("Books & Thesis");
            ApplyState();
            await _manageUsers.LoadUsersAsync();
        }

        private void SignOut()
        {
            _manageActivityLog.RecordActivity(
                $"Signed out from Manage workspace ({ActorLabel}).",
                category: "System",
                action: "Staff Sign Out",
                actor: ActorLabel);

            _isSignedIn = false;
            _manageActivityLog.SetCurrentStaffId(0);
            _manageUsers.SetCurrentStaffRole(string.Empty);
            _manageRequests.SetCurrentStaffId(0);
            _txtUsername.Clear();
            _txtPassword.Clear();
            _txtPassword.UseSystemPasswordChar = true;
            _btnShowPass.Text = "Show";
            _lblError.Text = string.Empty;

            ApplyState();
            _txtUsername.Focus();
        }

        private void ApplyState()
        {
            _pnlManageLogin.Visible = !_isSignedIn;
            _pnlManageWorkspace.Visible = _isSignedIn;
        }

        private static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            float d = Math.Min(radius * 2F, Math.Min(rect.Width, rect.Height));
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}