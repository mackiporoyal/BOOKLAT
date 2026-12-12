#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Manage;
using BOOKLAT.UI.Return;
using BOOKLAT.UI.Scan;
using BOOKLAT.UI.Dashboard;

namespace BOOKLAT.UI
{
    public partial class frmMain : Form
    {
        private static readonly Color NavActiveBack = Color.FromArgb(250, 246, 238);
        private static readonly Color NavActiveFore = Color.FromArgb(16, 35, 72);
        private static readonly Color NavIdleBack = Color.FromArgb(16, 35, 72);
        private static readonly Color NavIdleFore = Color.White;

        private readonly Font _navRegularFont;
        private readonly Font _navBoldFont;

        private ucDashboard? _dashboardView;
        private ucBrowse? _browseView;
        private ucScan? _scanView;
        private ucReturn? _returnView;
        private ucManage? _manageView;

        public frmMain()
        {
            InitializeComponent();

            _navRegularFont = new Font(btnDashboard.Font, FontStyle.Regular);
            _navBoldFont = new Font(btnDashboard.Font, FontStyle.Bold);

            lblBrandSub.UseMnemonic = false;

            // Use only for presentation purposes
            // FormBorderStyle = FormBorderStyle.None;
            // WindowState = FormWindowState.Maximized;

            pnlSidebar.Dock = DockStyle.Left;
            pnlContent.Dock = DockStyle.Fill;

            btnDashboard.Click += (_, _) => openDashboard();
            btnBrowse.Click += (_, _) => openBrowse();
            btnScan.Click += (_, _) => openScan();
            btnReturn.Click += (_, _) => openReturn();
            btnManage.Click += (_, _) => openManage();

            tmrClock.Tick += (_, _) => UpdateClockLabel();
            UpdateClockLabel();
            tmrClock.Enabled = true;

            Load += (_, _) => openDashboard();
        }

        private void UpdateClockLabel()
        {
            if (lblDateTime != null && !lblDateTime.IsDisposed)
            {
                DateTime now = DateTime.Now;
                lblDateTime.Text = $"{now:ddd, MMM d, yyyy} • {now:hh:mm tt}";
            }
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons = { btnDashboard, btnBrowse, btnScan, btnReturn, btnManage };

            foreach (Button btn in navButtons)
            {
                bool isActive = ReferenceEquals(btn, activeButton);
                btn.BackColor = isActive ? NavActiveBack : NavIdleBack;
                btn.ForeColor = isActive ? NavActiveFore : NavIdleFore;
                btn.Font = isActive ? _navBoldFont : _navRegularFont;
                btn.Refresh();
            }
        }

        public void openDashboard()
        {
            SetActiveNavButton(btnDashboard);
            ShowView(ref _dashboardView, view => view.displayLibraryStats());
        }

        public void openBrowse()
        {
            SetActiveNavButton(btnBrowse);
            ShowView(ref _browseView);
        }

        public void openScan()
        {
            SetActiveNavButton(btnScan);
            ShowView(ref _scanView);
        }

        public void openReturn()
        {
            SetActiveNavButton(btnReturn);
            ShowView(ref _returnView);
        }

        public void openManage()
        {
            SetActiveNavButton(btnManage);
            ShowView(ref _manageView);
        }

        private void ShowView<T>(ref T? view, Action<T>? onShown = null) where T : UserControl, new()
        {
            Control host = GetContentHost();
            view ??= new T { Dock = DockStyle.Fill };

            if (!host.Controls.Contains(view))
            {
                host.Controls.Add(view);
            }

            foreach (Control child in host.Controls)
            {
                child.Visible = ReferenceEquals(child, view);
            }

            view.BringToFront();
            PerformLayout();
            onShown?.Invoke(view);
        }

        private Control GetContentHost() =>
            pnlContent
            ?? (Controls.Find("pnlContent", true).FirstOrDefault() as Control)
            ?? this;

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrClock?.Stop();
            _dashboardView?.Dispose();
            _browseView?.Dispose();
            _scanView?.Dispose();
            _returnView?.Dispose();
            _manageView?.Dispose();
            _navRegularFont.Dispose();
            _navBoldFont.Dispose();
            base.OnFormClosed(e);
        }
    }
}