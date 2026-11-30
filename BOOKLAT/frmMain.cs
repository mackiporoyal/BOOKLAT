#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    public partial class frmMain : Form
    {
        private static readonly Color ActiveNavBack = Color.FromArgb(37, 99, 235);
        private static readonly Color ActiveNavHover = Color.FromArgb(59, 130, 246);
        private static readonly Color IdleNavBack = Color.FromArgb(15, 23, 42);
        private static readonly Color IdleNavHover = Color.FromArgb(30, 41, 59);
        private static readonly Color IdleNavFore = Color.FromArgb(203, 213, 225);

        private ucDashboard? _dashboardView;
        private ucBrowse? _browseView;
        private ucScan? _scanView;
        private ucReturn? _returnView;
        private ucManage? _manageView;

        public frmMain()
        {
            InitializeComponent();
            openDashboard();
        }

        public void loadView(UserControl view)
        {
            if (view == null) return;

            pnlContent.Controls.Clear();
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
            view.BringToFront();
        }

        private void SetActiveNav(Button activeButton, string title)
        {
            lblActiveView.Text = title;

            Button[] navButtons = { btnDashboard, btnBrowse, btnScan, btnReturn, btnManage };
            foreach (Button btn in navButtons)
            {
                bool isActive = ReferenceEquals(btn, activeButton);
                btn.BackColor = isActive ? ActiveNavBack : IdleNavBack;
                btn.FlatAppearance.MouseOverBackColor = isActive ? ActiveNavHover : IdleNavHover;
                btn.ForeColor = isActive ? Color.White : IdleNavFore;
                btn.Font = new Font(btn.Font, isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        public void openDashboard()
        {
            _dashboardView ??= new ucDashboard();
            SetActiveNav(btnDashboard, "Dashboard");
            loadView(_dashboardView);
        }

        public void openBrowse()
        {
            _browseView ??= new ucBrowse();
            SetActiveNav(btnBrowse, "Browse Catalog & Archive");
            loadView(_browseView);
        }

        public void openScan()
        {
            _scanView ??= new ucScan();
            SetActiveNav(btnScan, "Scan — Borrow & Return");
            loadView(_scanView);
        }

        public void openReturn()
        {
            _returnView ??= new ucReturn();
            SetActiveNav(btnReturn, "Return, Fines & Credit Score");
            loadView(_returnView);
        }

        public void openManage()
        {
            _manageView ??= new ucManage();
            SetActiveNav(btnManage, "Manage, Reports & Users");
            loadView(_manageView);
        }

        private void btnDashboard_Click(object? sender, EventArgs e) => openDashboard();
        private void btnBrowse_Click(object? sender, EventArgs e) => openBrowse();
        private void btnScan_Click(object? sender, EventArgs e) => openScan();
        private void btnReturn_Click(object? sender, EventArgs e) => openReturn();
        private void btnManage_Click(object? sender, EventArgs e) => openManage();
    }
}