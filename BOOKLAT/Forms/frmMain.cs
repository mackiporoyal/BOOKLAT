#nullable enable
using BOOKLAT.UI.Browse;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Manage;
using BOOKLAT.UI.Return;
using BOOKLAT.UI.Scan;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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
        private ucBookDetails? _bookDetailsView;
        private ucThesisDetails? _thesisDetailsView;
        private ucScan? _scanView;
        private ucReturn? _returnView;
        private ucManage? _manageView;

        public frmMain()
        {
            InitializeComponent();

            _navRegularFont = new Font(btnDashboard.Font, FontStyle.Regular);
            _navBoldFont = new Font(btnDashboard.Font, FontStyle.Bold);

            lblBrandSub.UseMnemonic = false;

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

            Load += (_, _) =>
            {
                try
                {
                    ThesisPdfHosting.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this,
                        $"Thesis PDF downloads are unavailable: {ex.Message}\r\nThe rest of the library app will continue to work.",
                        "Thesis PDF hosting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                openDashboard();
            };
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
            foreach (Button btn in new[] { btnDashboard, btnBrowse, btnScan, btnReturn, btnManage })
            {
                bool isActive = ReferenceEquals(btn, activeButton);
                btn.BackColor = isActive ? NavActiveBack : NavIdleBack;
                btn.ForeColor = isActive ? NavActiveFore : NavIdleFore;
                btn.Font = isActive ? _navBoldFont : _navRegularFont;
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
            if (_browseView == null)
            {
                _browseView = new ucBrowse { Dock = DockStyle.Fill };
                _browseView.BookSelected += (_, book) => ShowBookDetails(book);
            }

            ShowView(ref _browseView);
        }

        private void ShowBookDetails(BookDisplayItem book)
        {
            bool isThesis = (book.SectionName ?? string.Empty).Contains("Thesis", StringComparison.OrdinalIgnoreCase) ||
                            (book.Isbn ?? string.Empty).StartsWith("THESIS-", StringComparison.OrdinalIgnoreCase) ||
                            (book.Isbn ?? string.Empty).StartsWith("BOOKLAT-THESIS-", StringComparison.OrdinalIgnoreCase);

            if (isThesis)
            {
                if (_thesisDetailsView == null)
                {
                    _thesisDetailsView = new ucThesisDetails { Dock = DockStyle.Fill };
                    _thesisDetailsView.BackToBrowseRequested += (_, _) => openBrowse();
                }

                _thesisDetailsView.LoadThesis(book);
                ShowView(ref _thesisDetailsView);
                return;
            }

            if (_bookDetailsView == null)
            {
                _bookDetailsView = new ucBookDetails { Dock = DockStyle.Fill };
                _bookDetailsView.BackToBrowseRequested += (_, _) => openBrowse();
            }

            _bookDetailsView.LoadBook(book);
            ShowView(ref _bookDetailsView);
        }

        public void openScan()
        {
            SetActiveNavButton(btnScan);
            ShowView(ref _scanView);
        }

        public void openReturn()
        {
            SetActiveNavButton(btnReturn);
            _returnView ??= new ucReturn(new BOOKLAT.Core.Return.ReturnService()) { Dock = DockStyle.Fill };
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
            _bookDetailsView?.Dispose();
            _thesisDetailsView?.Dispose();
            _scanView?.Dispose();
            _returnView?.Dispose();
            _manageView?.Dispose();
            ThesisPdfHosting.Stop();
            _navRegularFont.Dispose();
            _navBoldFont.Dispose();
            base.OnFormClosed(e);
        }
    }
}