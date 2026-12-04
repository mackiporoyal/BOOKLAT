#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    public partial class frmMain : Form
    {
        private static readonly Color NavySidebar = Color.FromArgb(16, 35, 72);
        private static readonly Color NavyHover = Color.FromArgb(42, 65, 112);
        private static readonly Color CreamActive = Color.FromArgb(250, 246, 238);

        private ucDashboard? _dashboardView;
        private ucBrowse? _browseView;
        private ucScan? _scanView;
        private ucReturn? _returnView;
        private ucManage? _manageView;

        public frmMain()
        {
            InitializeComponent();
            UpdateDateTimeLabel();
            openDashboard();
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            UpdateDateTimeLabel();
            tmrClock.Start();
        }

        private void frmMain_FormClosed(object? sender, FormClosedEventArgs e)
        {
            tmrClock.Stop();
        }

        private void tmrClock_Tick(object? sender, EventArgs e)
        {
            UpdateDateTimeLabel();
        }

        private void UpdateDateTimeLabel()
        {
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM d, yyyy • hh:mm tt");
        }

        public void loadView(UserControl view)
        {
            if (view == null) return;

            pnlContent.Controls.Clear();
            view.Dock = DockStyle.Top;
            view.Width = pnlContent.ClientSize.Width;
            pnlContent.Controls.Add(view);
            view.BringToFront();
        }

        private void SetActiveNav(Button activeButton)
        {
            Button[] navButtons = { btnDashboard, btnBrowse, btnScan, btnReturn, btnManage };
            foreach (Button btn in navButtons)
            {
                bool isActive = ReferenceEquals(btn, activeButton);
                btn.BackColor = isActive ? CreamActive : NavySidebar;
                btn.ForeColor = isActive ? NavySidebar : Color.White;
                btn.Font = new Font(btn.Font.FontFamily, 9.5F, isActive ? FontStyle.Bold : FontStyle.Regular);
                btn.FlatAppearance.MouseOverBackColor = isActive ? CreamActive : NavyHover;
                btn.FlatAppearance.MouseDownBackColor = isActive ? CreamActive : NavyHover;
            }

            pnlSidebar.Focus();
        }

        public void openDashboard()
        {
            _dashboardView ??= new ucDashboard();
            SetActiveNav(btnDashboard);
            loadView(_dashboardView);
        }

        public void openBrowse()
        {
            _browseView ??= new ucBrowse();
            SetActiveNav(btnBrowse);
            loadView(_browseView);
        }

        public void openScan()
        {
            _scanView ??= new ucScan();
            SetActiveNav(btnScan);
            loadView(_scanView);
        }

        public void openReturn()
        {
            _returnView ??= new ucReturn();
            SetActiveNav(btnReturn);
            loadView(_returnView);
        }

        public void openManage()
        {
            _manageView ??= new ucManage();
            SetActiveNav(btnManage);
            loadView(_manageView);
        }

        private void btnDashboard_Click(object? sender, EventArgs e) => openDashboard();
        private void btnBrowse_Click(object? sender, EventArgs e) => openBrowse();
        private void btnScan_Click(object? sender, EventArgs e) => openScan();
        private void btnReturn_Click(object? sender, EventArgs e) => openReturn();
        private void btnManage_Click(object? sender, EventArgs e) => openManage();
    }
}