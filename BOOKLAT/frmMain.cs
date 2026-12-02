#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
{
    public partial class frmMain : Form
    {
        private static readonly Color ActiveNavFill = Color.FromArgb(241, 245, 249);
        private static readonly Color InactiveNavFill = Color.FromArgb(255, 255, 255);
        private static readonly Color ActiveBorder = Color.FromArgb(30, 41, 59);
        private static readonly Color InactiveBorder = Color.FromArgb(203, 213, 225);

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
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM d, yyyy • hh:mm:ss tt");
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
                btn.BackColor = isActive ? ActiveNavFill : InactiveNavFill;
                btn.Font = new Font(btn.Font.FontFamily, 9F, isActive ? FontStyle.Bold : FontStyle.Regular);
                btn.FlatAppearance.BorderSize = isActive ? 2 : 1;
                btn.FlatAppearance.BorderColor = isActive ? ActiveBorder : InactiveBorder;
            }

            pnlTopNav.Focus();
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