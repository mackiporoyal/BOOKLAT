#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageUsers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            pnlTopBar = new TableLayoutPanel();
            btnTabSearchEdit = new Button();
            btnTabAddAdmin = new Button();
            btnTabAddBorrower = new Button();
            btnTabBorrowDeactivate = new Button();
            pnlBottomHost = new Panel();
            pnlSearchEditView = new Panel();
            pnlSearchAccent = new Panel();
            lblSearchHeader = new Label();
            lblSearchSub = new Label();
            lblSearchQueryCaption = new Label();
            txtSearchUser = new TextBox();
            btnSearchUser = new Button();
            pnlProfileStrip = new Panel();
            lblProfileCaption = new Label();
            lblUserFullName = new Label();
            lblUserSubInfo = new Label();
            lblRoleStatusCaption = new Label();
            lblRoleBadge = new Label();
            lblRegisteredLabel = new Label();
            lblCreditCaption = new Label();
            lblCreditScore = new Label();
            lblEmailStatusCaption = new Label();
            lblEmailVerified = new Label();
            pnlEditDivider = new Panel();
            lblEditSectionTitle = new Label();
            lblEditNameCaption = new Label();
            txtEditName = new TextBox();
            lblEditEmailCaption = new Label();
            txtEditEmail = new TextBox();
            btnConfirmUpdate = new Button();
            btnVerifyBorrower = new Button();
            pnlAddAdminHost = new Panel();
            pnlAddBorrowerHost = new Panel();
            pnlBorrowDeactivateView = new TableLayoutPanel();
            pnlBorrowCard = new Panel();
            pnlBorrowAccent = new Panel();
            lblBorrowingHeader = new Label();
            lblBorrowingSub = new Label();
            dgvBorrowing = new DataGridView();
            pnlDeactivateCard = new Panel();
            pnlDeactivateAccent = new Panel();
            lblDeactivateHeader = new Label();
            lblDeactivateSub = new Label();
            lblDeactivateSearchCaption = new Label();
            txtDeactivateSearch = new TextBox();
            btnDeactivateSearch = new Button();
            lblDeactivateTargetInfo = new Label();
            pnlDeactivateMetrics = new Panel();
            lblDeactivateBody = new Label();
            btnConfirmDeletion = new Button();

            tlpMain.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlBottomHost.SuspendLayout();
            pnlSearchEditView.SuspendLayout();
            pnlProfileStrip.SuspendLayout();
            pnlBorrowDeactivateView.SuspendLayout();
            pnlBorrowCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowing).BeginInit();
            pnlDeactivateCard.SuspendLayout();
            pnlDeactivateMetrics.SuspendLayout();
            SuspendLayout();

            Font capFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Color capColor = Color.FromArgb(95, 108, 128);
            Color navy = Color.FromArgb(16, 35, 72);
            Color gold = Color.FromArgb(245, 180, 0);
            Color cream = Color.FromArgb(250, 246, 238);
            Color softTint = Color.FromArgb(248, 245, 238);
            Color lineColor = Color.FromArgb(224, 218, 206);

            //
            // tlpMain
            //
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlTopBar, 0, 0);
            tlpMain.Controls.Add(pnlBottomHost, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlTopBar
            //
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.BorderStyle = BorderStyle.FixedSingle;
            pnlTopBar.ColumnCount = 4;
            pnlTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTopBar.Controls.Add(btnTabSearchEdit, 0, 0);
            pnlTopBar.Controls.Add(btnTabAddAdmin, 1, 0);
            pnlTopBar.Controls.Add(btnTabAddBorrower, 2, 0);
            pnlTopBar.Controls.Add(btnTabBorrowDeactivate, 3, 0);
            pnlTopBar.Dock = DockStyle.Fill;
            pnlTopBar.Margin = new Padding(0, 0, 0, 14);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(12);
            pnlTopBar.RowCount = 1;
            pnlTopBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnTabSearchEdit.BackColor = navy;
            btnTabSearchEdit.Cursor = Cursors.Hand;
            btnTabSearchEdit.Dock = DockStyle.Fill;
            btnTabSearchEdit.FlatAppearance.BorderSize = 0;
            btnTabSearchEdit.FlatStyle = FlatStyle.Flat;
            btnTabSearchEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTabSearchEdit.ForeColor = Color.White;
            btnTabSearchEdit.Margin = new Padding(0, 0, 10, 0);
            btnTabSearchEdit.Name = "btnTabSearchEdit";
            btnTabSearchEdit.Text = "Directory";
            btnTabSearchEdit.UseVisualStyleBackColor = false;

            btnTabAddAdmin.BackColor = Color.White;
            btnTabAddAdmin.Cursor = Cursors.Hand;
            btnTabAddAdmin.Dock = DockStyle.Fill;
            btnTabAddAdmin.FlatAppearance.BorderColor = navy;
            btnTabAddAdmin.FlatAppearance.BorderSize = 1;
            btnTabAddAdmin.FlatStyle = FlatStyle.Flat;
            btnTabAddAdmin.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnTabAddAdmin.ForeColor = navy;
            btnTabAddAdmin.Margin = new Padding(0, 0, 8, 0);
            btnTabAddAdmin.Name = "btnTabAddAdmin";
            btnTabAddAdmin.Text = "+ Add admin";
            btnTabAddAdmin.UseVisualStyleBackColor = false;

            btnTabAddBorrower.BackColor = gold;
            btnTabAddBorrower.Cursor = Cursors.Hand;
            btnTabAddBorrower.Dock = DockStyle.Fill;
            btnTabAddBorrower.FlatAppearance.BorderSize = 0;
            btnTabAddBorrower.FlatStyle = FlatStyle.Flat;
            btnTabAddBorrower.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTabAddBorrower.ForeColor = navy;
            btnTabAddBorrower.Margin = new Padding(0, 0, 8, 0);
            btnTabAddBorrower.Name = "btnTabAddBorrower";
            btnTabAddBorrower.Text = "+ Add borrower";
            btnTabAddBorrower.UseVisualStyleBackColor = false;

            btnTabBorrowDeactivate.BackColor = Color.White;
            btnTabBorrowDeactivate.Cursor = Cursors.Hand;
            btnTabBorrowDeactivate.Dock = DockStyle.Fill;
            btnTabBorrowDeactivate.FlatAppearance.BorderColor = navy;
            btnTabBorrowDeactivate.FlatAppearance.BorderSize = 1;
            btnTabBorrowDeactivate.FlatStyle = FlatStyle.Flat;
            btnTabBorrowDeactivate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTabBorrowDeactivate.ForeColor = navy;
            btnTabBorrowDeactivate.Margin = new Padding(0);
            btnTabBorrowDeactivate.Name = "btnTabBorrowDeactivate";
            btnTabBorrowDeactivate.Text = "Deactivate borrower";
            btnTabBorrowDeactivate.UseVisualStyleBackColor = false;

            //
            // pnlBottomHost
            //
            pnlBottomHost.BackColor = cream;
            pnlBottomHost.Controls.Add(pnlSearchEditView);
            pnlBottomHost.Controls.Add(pnlAddAdminHost);
            pnlBottomHost.Controls.Add(pnlAddBorrowerHost);
            pnlBottomHost.Controls.Add(pnlBorrowDeactivateView);
            pnlBottomHost.Dock = DockStyle.Fill;
            pnlBottomHost.Margin = new Padding(0);
            pnlBottomHost.Name = "pnlBottomHost";

            //
            // pnlSearchEditView
            //
            pnlSearchEditView.BackColor = Color.White;
            pnlSearchEditView.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchEditView.Controls.Add(pnlSearchAccent);
            pnlSearchEditView.Controls.Add(lblSearchHeader);
            pnlSearchEditView.Controls.Add(lblSearchSub);
            pnlSearchEditView.Controls.Add(lblSearchQueryCaption);
            pnlSearchEditView.Controls.Add(txtSearchUser);
            pnlSearchEditView.Controls.Add(btnSearchUser);
            pnlSearchEditView.Controls.Add(pnlProfileStrip);
            pnlSearchEditView.Controls.Add(pnlEditDivider);
            pnlSearchEditView.Controls.Add(lblEditSectionTitle);
            pnlSearchEditView.Controls.Add(lblEditNameCaption);
            pnlSearchEditView.Controls.Add(txtEditName);
            pnlSearchEditView.Controls.Add(lblEditEmailCaption);
            pnlSearchEditView.Controls.Add(txtEditEmail);
            pnlSearchEditView.Controls.Add(btnConfirmUpdate);
            pnlSearchEditView.Controls.Add(btnVerifyBorrower);
            pnlSearchEditView.Dock = DockStyle.Fill;
            pnlSearchEditView.Name = "pnlSearchEditView";

            pnlSearchAccent.BackColor = navy;
            pnlSearchAccent.Dock = DockStyle.Top;
            pnlSearchAccent.Height = 4;
            pnlSearchAccent.Name = "pnlSearchAccent";

            lblSearchHeader.AutoSize = true;
            lblSearchHeader.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblSearchHeader.ForeColor = navy;
            lblSearchHeader.Location = new Point(28, 22);
            lblSearchHeader.Name = "lblSearchHeader";
            lblSearchHeader.Text = "Search & edit user";

            lblSearchSub.AutoSize = true;
            lblSearchSub.Font = new Font("Segoe UI", 9F);
            lblSearchSub.ForeColor = capColor;
            lblSearchSub.Location = new Point(28, 52);
            lblSearchSub.Name = "lblSearchSub";
            lblSearchSub.Text = "Search admin (librarian/student assistant) and borrower (student/teacher) accounts by ID, name, or email.";

            lblSearchQueryCaption.AutoSize = true;
            lblSearchQueryCaption.Font = capFont;
            lblSearchQueryCaption.ForeColor = capColor;
            lblSearchQueryCaption.Location = new Point(28, 88);
            lblSearchQueryCaption.Name = "lblSearchQueryCaption";
            lblSearchQueryCaption.Text = "ID, NAME, OR EMAIL";

            txtSearchUser.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchUser.BorderStyle = BorderStyle.FixedSingle;
            txtSearchUser.Font = new Font("Segoe UI", 9.75F);
            txtSearchUser.Location = new Point(28, 108);
            txtSearchUser.Name = "txtSearchUser";
            txtSearchUser.PlaceholderText = "Search by ID, name, or email · type to filter the directory";
            txtSearchUser.Size = new Size(790, 38);

            btnSearchUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearchUser.BackColor = navy;
            btnSearchUser.Cursor = Cursors.Hand;
            btnSearchUser.FlatAppearance.BorderSize = 0;
            btnSearchUser.FlatStyle = FlatStyle.Flat;
            btnSearchUser.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnSearchUser.ForeColor = Color.White;
            btnSearchUser.Location = new Point(830, 108);
            btnSearchUser.Name = "btnSearchUser";
            btnSearchUser.Size = new Size(122, 38);
            btnSearchUser.Text = "Search";
            btnSearchUser.UseVisualStyleBackColor = false;

            //
            // pnlProfileStrip
            //
            pnlProfileStrip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlProfileStrip.BackColor = softTint;
            pnlProfileStrip.BorderStyle = BorderStyle.FixedSingle;
            pnlProfileStrip.Controls.Add(lblProfileCaption);
            pnlProfileStrip.Controls.Add(lblUserFullName);
            pnlProfileStrip.Controls.Add(lblUserSubInfo);
            pnlProfileStrip.Controls.Add(lblRoleStatusCaption);
            pnlProfileStrip.Controls.Add(lblRoleBadge);
            pnlProfileStrip.Controls.Add(lblRegisteredLabel);
            pnlProfileStrip.Controls.Add(lblCreditCaption);
            pnlProfileStrip.Controls.Add(lblCreditScore);
            pnlProfileStrip.Controls.Add(lblEmailStatusCaption);
            pnlProfileStrip.Controls.Add(lblEmailVerified);
            pnlProfileStrip.Location = new Point(28, 156);
            pnlProfileStrip.Name = "pnlProfileStrip";
            pnlProfileStrip.Size = new Size(924, 96);

            lblProfileCaption.AutoSize = true;
            lblProfileCaption.Font = capFont;
            lblProfileCaption.ForeColor = capColor;
            lblProfileCaption.Location = new Point(18, 14);
            lblProfileCaption.Name = "lblProfileCaption";
            lblProfileCaption.Text = "SELECTED PROFILE";

            lblUserFullName.AutoSize = true;
            lblUserFullName.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblUserFullName.ForeColor = navy;
            lblUserFullName.Location = new Point(18, 34);
            lblUserFullName.Name = "lblUserFullName";
            lblUserFullName.Text = "Juan Dela Cruz";

            lblUserSubInfo.AutoSize = true;
            lblUserSubInfo.Font = new Font("Segoe UI", 8.75F);
            lblUserSubInfo.ForeColor = capColor;
            lblUserSubInfo.Location = new Point(18, 60);
            lblUserSubInfo.Name = "lblUserSubInfo";
            lblUserSubInfo.Text = "02000123456 · juan@email.com";

            lblRoleStatusCaption.AutoSize = true;
            lblRoleStatusCaption.Font = capFont;
            lblRoleStatusCaption.ForeColor = capColor;
            lblRoleStatusCaption.Location = new Point(310, 14);
            lblRoleStatusCaption.Name = "lblRoleStatusCaption";
            lblRoleStatusCaption.Text = "ACCOUNT TYPE · ROLE";

            lblRoleBadge.AutoSize = true;
            lblRoleBadge.BackColor = Color.FromArgb(228, 236, 248);
            lblRoleBadge.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblRoleBadge.ForeColor = navy;
            lblRoleBadge.Location = new Point(310, 38);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Padding = new Padding(8, 3, 8, 3);
            lblRoleBadge.Text = "Student";

            lblRegisteredLabel.AutoSize = true;
            lblRegisteredLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegisteredLabel.ForeColor = Color.FromArgb(24, 128, 68);
            lblRegisteredLabel.Location = new Point(310, 67);
            lblRegisteredLabel.Name = "lblRegisteredLabel";
            lblRegisteredLabel.Text = "Registered";

            lblCreditCaption.AutoSize = true;
            lblCreditCaption.Font = capFont;
            lblCreditCaption.ForeColor = capColor;
            lblCreditCaption.Location = new Point(530, 14);
            lblCreditCaption.Name = "lblCreditCaption";
            lblCreditCaption.Text = "CREDIT SCORE";

            lblCreditScore.AutoSize = true;
            lblCreditScore.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblCreditScore.ForeColor = navy;
            lblCreditScore.Location = new Point(530, 40);
            lblCreditScore.Name = "lblCreditScore";
            lblCreditScore.Text = "92 · Good standing";

            lblEmailStatusCaption.AutoSize = true;
            lblEmailStatusCaption.Font = capFont;
            lblEmailStatusCaption.ForeColor = capColor;
            lblEmailStatusCaption.Location = new Point(740, 14);
            lblEmailStatusCaption.Name = "lblEmailStatusCaption";
            lblEmailStatusCaption.Text = "VERIFICATION";

            lblEmailVerified.AutoSize = true;
            lblEmailVerified.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblEmailVerified.ForeColor = Color.FromArgb(24, 128, 68);
            lblEmailVerified.Location = new Point(740, 40);
            lblEmailVerified.Name = "lblEmailVerified";
            lblEmailVerified.Text = "Verified";

            pnlEditDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEditDivider.BackColor = lineColor;
            pnlEditDivider.Location = new Point(28, 260);
            pnlEditDivider.Name = "pnlEditDivider";
            pnlEditDivider.Size = new Size(924, 1);

            lblEditSectionTitle.AutoSize = true;
            lblEditSectionTitle.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblEditSectionTitle.ForeColor = navy;
            lblEditSectionTitle.Location = new Point(28, 276);
            lblEditSectionTitle.Name = "lblEditSectionTitle";
            lblEditSectionTitle.Text = "Edit user details";

            lblEditNameCaption.AutoSize = true;
            lblEditNameCaption.Font = capFont;
            lblEditNameCaption.ForeColor = capColor;
            lblEditNameCaption.Location = new Point(28, 310);
            lblEditNameCaption.Name = "lblEditNameCaption";
            lblEditNameCaption.Text = "FULL NAME";

            txtEditName.BorderStyle = BorderStyle.FixedSingle;
            txtEditName.Font = new Font("Segoe UI", 9.5F);
            txtEditName.Location = new Point(28, 330);
            txtEditName.Name = "txtEditName";
            txtEditName.Size = new Size(310, 30);

            lblEditEmailCaption.AutoSize = true;
            lblEditEmailCaption.Font = capFont;
            lblEditEmailCaption.ForeColor = capColor;
            lblEditEmailCaption.Location = new Point(358, 310);
            lblEditEmailCaption.Name = "lblEditEmailCaption";
            lblEditEmailCaption.Text = "EMAIL ADDRESS";

            txtEditEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEditEmail.Font = new Font("Segoe UI", 9.5F);
            txtEditEmail.Location = new Point(358, 330);
            txtEditEmail.Name = "txtEditEmail";
            txtEditEmail.Size = new Size(330, 30);

            btnConfirmUpdate.BackColor = navy;
            btnConfirmUpdate.Cursor = Cursors.Hand;
            btnConfirmUpdate.FlatAppearance.BorderSize = 0;
            btnConfirmUpdate.FlatStyle = FlatStyle.Flat;
            btnConfirmUpdate.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnConfirmUpdate.ForeColor = Color.White;
            btnConfirmUpdate.Location = new Point(708, 328);
            btnConfirmUpdate.Name = "btnConfirmUpdate";
            btnConfirmUpdate.Size = new Size(244, 34);
            btnConfirmUpdate.Text = "Confirm update";
            btnConfirmUpdate.UseVisualStyleBackColor = false;

            btnVerifyBorrower.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnVerifyBorrower.BackColor = Color.FromArgb(24, 128, 68);
            btnVerifyBorrower.Cursor = Cursors.Hand;
            btnVerifyBorrower.FlatAppearance.BorderSize = 0;
            btnVerifyBorrower.FlatStyle = FlatStyle.Flat;
            btnVerifyBorrower.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnVerifyBorrower.ForeColor = Color.White;
            btnVerifyBorrower.Location = new Point(708, 374);
            btnVerifyBorrower.Name = "btnVerifyBorrower";
            btnVerifyBorrower.Size = new Size(244, 34);
            btnVerifyBorrower.Text = "Verify borrower ID";
            btnVerifyBorrower.UseVisualStyleBackColor = false;
            btnVerifyBorrower.Visible = false;

            //
            // pnlAddAdminHost
            //
            pnlAddAdminHost.BackColor = cream;
            pnlAddAdminHost.Dock = DockStyle.Fill;
            pnlAddAdminHost.Name = "pnlAddAdminHost";
            pnlAddAdminHost.Visible = false;

            //
            // pnlAddBorrowerHost
            //
            pnlAddBorrowerHost.BackColor = cream;
            pnlAddBorrowerHost.Dock = DockStyle.Fill;
            pnlAddBorrowerHost.Name = "pnlAddBorrowerHost";
            pnlAddBorrowerHost.Visible = false;

            //
            // pnlBorrowDeactivateView
            //
            pnlBorrowDeactivateView.BackColor = cream;
            pnlBorrowDeactivateView.ColumnCount = 2;
            pnlBorrowDeactivateView.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            pnlBorrowDeactivateView.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            pnlBorrowDeactivateView.Controls.Add(pnlBorrowCard, 0, 0);
            pnlBorrowDeactivateView.Controls.Add(pnlDeactivateCard, 1, 0);
            pnlBorrowDeactivateView.Dock = DockStyle.Fill;
            pnlBorrowDeactivateView.Name = "pnlBorrowDeactivateView";
            pnlBorrowDeactivateView.RowCount = 1;
            pnlBorrowDeactivateView.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlBorrowDeactivateView.Visible = false;

            //
            // pnlBorrowCard
            //
            pnlBorrowCard.BackColor = Color.White;
            pnlBorrowCard.BorderStyle = BorderStyle.FixedSingle;
            pnlBorrowCard.Controls.Add(dgvBorrowing);
            pnlBorrowCard.Controls.Add(lblBorrowingSub);
            pnlBorrowCard.Controls.Add(lblBorrowingHeader);
            pnlBorrowCard.Controls.Add(pnlBorrowAccent);
            pnlBorrowCard.Dock = DockStyle.Fill;
            pnlBorrowCard.Margin = new Padding(0, 0, 12, 0);
            pnlBorrowCard.Name = "pnlBorrowCard";

            pnlBorrowAccent.BackColor = navy;
            pnlBorrowAccent.Dock = DockStyle.Top;
            pnlBorrowAccent.Height = 4;
            pnlBorrowAccent.Name = "pnlBorrowAccent";

            lblBorrowingHeader.AutoSize = true;
            lblBorrowingHeader.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblBorrowingHeader.ForeColor = navy;
            lblBorrowingHeader.Location = new Point(24, 20);
            lblBorrowingHeader.Name = "lblBorrowingHeader";
            lblBorrowingHeader.Text = "Borrowing records";

            lblBorrowingSub.AutoSize = true;
            lblBorrowingSub.Font = new Font("Segoe UI", 8.75F);
            lblBorrowingSub.ForeColor = capColor;
            lblBorrowingSub.Location = new Point(24, 48);
            lblBorrowingSub.Name = "lblBorrowingSub";
            lblBorrowingSub.Text = "Loan history and return status for the selected borrower.";

            dgvBorrowing.AllowUserToAddRows = false;
            dgvBorrowing.AllowUserToDeleteRows = false;
            dgvBorrowing.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBorrowing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowing.BackgroundColor = Color.White;
            dgvBorrowing.BorderStyle = BorderStyle.FixedSingle;
            dgvBorrowing.ColumnHeadersHeight = 34;
            dgvBorrowing.EnableHeadersVisualStyles = false;
            dgvBorrowing.Location = new Point(24, 80);
            dgvBorrowing.Name = "dgvBorrowing";
            dgvBorrowing.ReadOnly = true;
            dgvBorrowing.RowHeadersVisible = false;
            dgvBorrowing.RowTemplate.Height = 32;
            dgvBorrowing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowing.Size = new Size(580, 360);

            dgvBorrowing.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvBorrowing.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBorrowing.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvBorrowing.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvBorrowing.DefaultCellStyle.ForeColor = navy;
            dgvBorrowing.DefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 240, 250);
            dgvBorrowing.DefaultCellStyle.SelectionForeColor = navy;

            //
            // pnlDeactivateCard
            //
            pnlDeactivateCard.BackColor = Color.White;
            pnlDeactivateCard.BorderStyle = BorderStyle.FixedSingle;
            pnlDeactivateCard.Controls.Add(btnConfirmDeletion);
            pnlDeactivateCard.Controls.Add(pnlDeactivateMetrics);
            pnlDeactivateCard.Controls.Add(lblDeactivateTargetInfo);
            pnlDeactivateCard.Controls.Add(btnDeactivateSearch);
            pnlDeactivateCard.Controls.Add(txtDeactivateSearch);
            pnlDeactivateCard.Controls.Add(lblDeactivateSearchCaption);
            pnlDeactivateCard.Controls.Add(lblDeactivateSub);
            pnlDeactivateCard.Controls.Add(lblDeactivateHeader);
            pnlDeactivateCard.Controls.Add(pnlDeactivateAccent);
            pnlDeactivateCard.Dock = DockStyle.Fill;
            pnlDeactivateCard.Margin = new Padding(0);
            pnlDeactivateCard.Name = "pnlDeactivateCard";

            pnlDeactivateAccent.BackColor = Color.FromArgb(182, 54, 42);
            pnlDeactivateAccent.Dock = DockStyle.Top;
            pnlDeactivateAccent.Height = 4;
            pnlDeactivateAccent.Name = "pnlDeactivateAccent";

            lblDeactivateHeader.AutoSize = true;
            lblDeactivateHeader.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblDeactivateHeader.ForeColor = navy;
            lblDeactivateHeader.Location = new Point(18, 16);
            lblDeactivateHeader.Name = "lblDeactivateHeader";
            lblDeactivateHeader.Text = "Deactivate borrower";

            lblDeactivateSub.AutoSize = true;
            lblDeactivateSub.Font = new Font("Segoe UI", 8.5F);
            lblDeactivateSub.ForeColor = capColor;
            lblDeactivateSub.Location = new Point(18, 42);
            lblDeactivateSub.MaximumSize = new Size(276, 0);
            lblDeactivateSub.Name = "lblDeactivateSub";
            lblDeactivateSub.Text = "Accounts with open loans or unpaid fines are protected.";

            lblDeactivateSearchCaption.AutoSize = true;
            lblDeactivateSearchCaption.Font = capFont;
            lblDeactivateSearchCaption.ForeColor = capColor;
            lblDeactivateSearchCaption.Location = new Point(18, 76);
            lblDeactivateSearchCaption.Name = "lblDeactivateSearchCaption";
            lblDeactivateSearchCaption.Text = "SEARCH BY ID, NAME, OR EMAIL";

            txtDeactivateSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtDeactivateSearch.BorderStyle = BorderStyle.FixedSingle;
            txtDeactivateSearch.Font = new Font("Segoe UI", 9F);
            txtDeactivateSearch.Location = new Point(18, 94);
            txtDeactivateSearch.Name = "txtDeactivateSearch";
            txtDeactivateSearch.PlaceholderText = "ID, name, or email";
            txtDeactivateSearch.Size = new Size(182, 38);

            btnDeactivateSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDeactivateSearch.BackColor = navy;
            btnDeactivateSearch.Cursor = Cursors.Hand;
            btnDeactivateSearch.FlatAppearance.BorderSize = 0;
            btnDeactivateSearch.FlatStyle = FlatStyle.Flat;
            btnDeactivateSearch.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnDeactivateSearch.ForeColor = Color.White;
            btnDeactivateSearch.Location = new Point(206, 94);
            btnDeactivateSearch.Name = "btnDeactivateSearch";
            btnDeactivateSearch.Size = new Size(78, 38);
            btnDeactivateSearch.Text = "Find";
            btnDeactivateSearch.UseVisualStyleBackColor = false;

            lblDeactivateTargetInfo.AutoSize = true;
            lblDeactivateTargetInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDeactivateTargetInfo.ForeColor = navy;
            lblDeactivateTargetInfo.Location = new Point(18, 136);
            lblDeactivateTargetInfo.MaximumSize = new Size(266, 0);
            lblDeactivateTargetInfo.Name = "lblDeactivateTargetInfo";
            lblDeactivateTargetInfo.Text = "Search for a borrower to see current account status.";

            pnlDeactivateMetrics.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlDeactivateMetrics.BackColor = softTint;
            pnlDeactivateMetrics.BorderStyle = BorderStyle.FixedSingle;
            pnlDeactivateMetrics.Controls.Add(lblDeactivateBody);
            pnlDeactivateMetrics.Location = new Point(18, 164);
            pnlDeactivateMetrics.Name = "pnlDeactivateMetrics";
            pnlDeactivateMetrics.Size = new Size(266, 112);

            lblDeactivateBody.Font = new Font("Segoe UI", 9F);
            lblDeactivateBody.ForeColor = navy;
            lblDeactivateBody.Location = new Point(12, 12);
            lblDeactivateBody.Name = "lblDeactivateBody";
            lblDeactivateBody.Size = new Size(242, 88);

            btnConfirmDeletion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnConfirmDeletion.Cursor = Cursors.Hand;
            btnConfirmDeletion.FlatAppearance.BorderSize = 0;
            btnConfirmDeletion.FlatStyle = FlatStyle.Flat;
            btnConfirmDeletion.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnConfirmDeletion.ForeColor = Color.White;
            btnConfirmDeletion.Location = new Point(18, 292);
            btnConfirmDeletion.Name = "btnConfirmDeletion";
            btnConfirmDeletion.Size = new Size(266, 38);
            btnConfirmDeletion.Text = "Deactivate borrower";
            btnConfirmDeletion.UseVisualStyleBackColor = false;

            //
            // ucManageUsers
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = cream;
            Controls.Add(tlpMain);
            Name = "ucManageUsers";
            Padding = new Padding(32, 14, 32, 24);
            Size = new Size(1048, 700);

            tlpMain.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlBottomHost.ResumeLayout(false);
            pnlSearchEditView.ResumeLayout(false);
            pnlSearchEditView.PerformLayout();
            pnlProfileStrip.ResumeLayout(false);
            pnlProfileStrip.PerformLayout();
            pnlBorrowDeactivateView.ResumeLayout(false);
            pnlBorrowCard.ResumeLayout(false);
            pnlBorrowCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowing).EndInit();
            pnlDeactivateCard.ResumeLayout(false);
            pnlDeactivateCard.PerformLayout();
            pnlDeactivateMetrics.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private TableLayoutPanel pnlTopBar;
        private Button btnTabSearchEdit;
        private Button btnTabAddAdmin;
        private Button btnTabAddBorrower;
        private Button btnTabBorrowDeactivate;
        private Panel pnlBottomHost;
        private Panel pnlSearchEditView;
        private Panel pnlSearchAccent;
        private Label lblSearchHeader;
        private Label lblSearchSub;
        private Label lblSearchQueryCaption;
        private TextBox txtSearchUser;
        private Button btnSearchUser;
        private Panel pnlProfileStrip;
        private Label lblProfileCaption;
        private Label lblUserFullName;
        private Label lblUserSubInfo;
        private Label lblRoleStatusCaption;
        private Label lblRoleBadge;
        private Label lblRegisteredLabel;
        private Label lblCreditCaption;
        private Label lblCreditScore;
        private Label lblEmailStatusCaption;
        private Label lblEmailVerified;
        private Panel pnlEditDivider;
        private Label lblEditSectionTitle;
        private Label lblEditNameCaption;
        private TextBox txtEditName;
        private Label lblEditEmailCaption;
        private TextBox txtEditEmail;
        private Button btnConfirmUpdate;
        private Button btnVerifyBorrower;
        private Panel pnlAddAdminHost;
        private Panel pnlAddBorrowerHost;
        private TableLayoutPanel pnlBorrowDeactivateView;
        private Panel pnlBorrowCard;
        private Panel pnlBorrowAccent;
        private Label lblBorrowingHeader;
        private Label lblBorrowingSub;
        private DataGridView dgvBorrowing;
        private Panel pnlDeactivateCard;
        private Panel pnlDeactivateAccent;
        private Label lblDeactivateHeader;
        private Label lblDeactivateSub;
        private Label lblDeactivateSearchCaption;
        private TextBox txtDeactivateSearch;
        private Button btnDeactivateSearch;
        private Label lblDeactivateTargetInfo;
        private Panel pnlDeactivateMetrics;
        private Label lblDeactivateBody;
        private Button btnConfirmDeletion;
    }
}