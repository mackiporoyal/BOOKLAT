#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManage : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldAccent = Color.FromArgb(245, 184, 0);
        private static readonly Color TabIdleFill = Color.FromArgb(244, 240, 232);
        private static readonly Color TabIdleBorder = Color.FromArgb(215, 210, 198);

        private ucManageBooksThesis? _booksThesisView;
        private ucManageUsers? _usersView;
        private ucManageRequests? _requestsView;
        private ucManageReports? _reportsView;
        private ucManageActivityLog? _activityLogView;

        public ucManage()
        {
            InitializeComponent();
            BooklatTheme.ApplyViewCanvas(this);
            BooklatTheme.ApplyCanvas(pnlSubViewHost);

            ConfigureTabs();

            btnTabBooksThesis.Click += (_, _) => ShowSubView(ManageTab.BooksAndThesis);
            btnTabUsers.Click += (_, _) => ShowSubView(ManageTab.Users);
            btnTabRequests.Click += (_, _) => ShowSubView(ManageTab.Requests);
            btnTabReports.Click += (_, _) => ShowSubView(ManageTab.Reports);
            btnTabActivityLog.Click += (_, _) => ShowSubView(ManageTab.ActivityLog);

            ShowSubView(ManageTab.BooksAndThesis);
        }

        private enum ManageTab
        {
            BooksAndThesis,
            Users,
            Requests,
            Reports,
            ActivityLog
        }

        private void ConfigureTabs()
        {
            foreach (Button tab in GetAllTabs())
            {
                tab.FlatStyle = FlatStyle.Flat;
                tab.FlatAppearance.BorderSize = 1;
                tab.UseMnemonic = false;
                tab.UseVisualStyleBackColor = false;
                tab.Cursor = Cursors.Hand;
                tab.Paint += Tab_Paint;
            }
        }

        private Button[] GetAllTabs() => new[]
        {
            btnTabBooksThesis,
            btnTabUsers,
            btnTabRequests,
            btnTabReports,
            btnTabActivityLog
        };

        private void Tab_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button tab) return;

            bool isSelected = tab.BackColor == Navy;
            if (isSelected)
            {
                using var goldBrush = new SolidBrush(GoldAccent);
                e.Graphics.FillRectangle(goldBrush, 0, tab.Height - 3, tab.Width, 3);
            }
        }

        private void SetActiveTab(Button activeTab)
        {
            foreach (Button tab in GetAllTabs())
            {
                bool selected = ReferenceEquals(tab, activeTab);
                tab.BackColor = selected ? Navy : TabIdleFill;
                tab.ForeColor = selected ? Color.White : Navy;
                tab.FlatAppearance.BorderColor = selected ? Navy : TabIdleBorder;
                tab.FlatAppearance.MouseOverBackColor = selected ? Navy : Color.FromArgb(236, 231, 220);
                tab.FlatAppearance.MouseDownBackColor = selected ? Navy : Color.FromArgb(226, 220, 208);
                tab.Invalidate();
            }
        }

        public void SetRequestsBadge(int pendingCount)
        {
            btnTabRequests.Text = pendingCount > 0 ? $"Requests  {pendingCount}" : "Requests";
        }

        private void ShowSubView(ManageTab tab)
        {
            UserControl target = tab switch
            {
                ManageTab.BooksAndThesis => _booksThesisView ??= new ucManageBooksThesis(),
                ManageTab.Users => _usersView ??= new ucManageUsers(),
                ManageTab.Requests => _requestsView ??= new ucManageRequests(),
                ManageTab.Reports => _reportsView ??= new ucManageReports(),
                ManageTab.ActivityLog => _activityLogView ??= new ucManageActivityLog(),
                _ => _booksThesisView ??= new ucManageBooksThesis()
            };

            SetActiveTab(tab switch
            {
                ManageTab.BooksAndThesis => btnTabBooksThesis,
                ManageTab.Users => btnTabUsers,
                ManageTab.Requests => btnTabRequests,
                ManageTab.Reports => btnTabReports,
                ManageTab.ActivityLog => btnTabActivityLog,
                _ => btnTabBooksThesis
            });

            if (tab == ManageTab.ActivityLog && target is ucManageActivityLog activityLog)
            {
                activityLog.RefreshLog();
            }

            if (!pnlSubViewHost.Controls.Contains(target))
            {
                target.Dock = DockStyle.Fill;
                pnlSubViewHost.Controls.Add(target);
            }

            foreach (Control child in pnlSubViewHost.Controls)
            {
                child.Visible = ReferenceEquals(child, target);
            }

            target.BringToFront();
            pnlSubViewHost.PerformLayout();
        }
    }
}