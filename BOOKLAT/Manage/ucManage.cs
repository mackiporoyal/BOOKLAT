#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManage : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color Cream = Color.FromArgb(168, 178, 198);

        private ucManageBooksThesis? _booksThesisView;
        private ucManageUsers? _usersView;
        private ucManageRequests? _requestsView;
        private ucManageReports? _reportsView;

        public ucManage()
        {
            InitializeComponent();

            btnTabBooksThesis.Click += (_, _) => ShowSubView(ManageTab.BooksAndThesis);
            btnTabUsers.Click += (_, _) => ShowSubView(ManageTab.Users);
            btnTabRequests.Click += (_, _) => ShowSubView(ManageTab.Requests);
            btnTabReports.Click += (_, _) => ShowSubView(ManageTab.ReportsAndActivity);

            ShowSubView(ManageTab.BooksAndThesis);
        }

        private enum ManageTab
        {
            BooksAndThesis,
            Users,
            Requests,
            ReportsAndActivity
        }

        private void SetActiveTab(Button activeTab)
        {
            foreach (Button tab in new[] { btnTabBooksThesis, btnTabUsers, btnTabRequests, btnTabReports })
            {
                bool selected = ReferenceEquals(tab, activeTab);
                tab.BackColor = selected ? Navy : Cream;
                tab.ForeColor = selected ? Color.White : Navy;
            }
        }

        private void ShowSubView(ManageTab tab)
        {
            UserControl target = tab switch
            {
                ManageTab.BooksAndThesis => _booksThesisView ??= new ucManageBooksThesis(),
                ManageTab.Users => _usersView ??= new ucManageUsers(),
                ManageTab.Requests => _requestsView ??= new ucManageRequests(),
                _ => _reportsView ??= new ucManageReports()
            };

            SetActiveTab(tab switch
            {
                ManageTab.BooksAndThesis => btnTabBooksThesis,
                ManageTab.Users => btnTabUsers,
                ManageTab.Requests => btnTabRequests,
                _ => btnTabReports
            });

            if (!pnlSubViewHost.Controls.Contains(target))
            {
                target.Dock = DockStyle.Top;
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