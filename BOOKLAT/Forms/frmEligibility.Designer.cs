#nullable enable

namespace BOOKLAT.UI.Forms
{
    partial class frmEligibility
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblNotFound = new Label();
            pnlDetailsCard = new Panel();
            lblBorrowerName = new Label();
            lblBorrowerMeta = new Label();
            lblStandingBadge = new Label();
            lblCreditScoreValue = new Label();
            lblBorrowEligibilityNote = new Label();
            pnlBorrowedCard = new Panel();
            lblBorrowedHeader = new Label();
            dgvBorrowedBooks = new DataGridView();
            colAccession = new DataGridViewTextBoxColumn();
            colBookTitle = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            lblNoBorrowedBooks = new Label();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlDetailsCard.SuspendLayout();
            pnlBorrowedCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowedBooks).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(24, 16, 24, 12);
            pnlHeader.Size = new Size(720, 88);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Borrower Eligibility Check";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(26, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Database status, credit standing, and active loans";
            // 
            // lblNotFound
            // 
            lblNotFound.Location = new Point(24, 112);
            lblNotFound.Name = "lblNotFound";
            lblNotFound.Size = new Size(672, 60);
            lblNotFound.TabIndex = 1;
            lblNotFound.Text = "user not found";
            lblNotFound.TextAlign = ContentAlignment.MiddleCenter;
            lblNotFound.Visible = false;
            // 
            // pnlDetailsCard
            // 
            pnlDetailsCard.Controls.Add(lblBorrowEligibilityNote);
            pnlDetailsCard.Controls.Add(lblCreditScoreValue);
            pnlDetailsCard.Controls.Add(lblStandingBadge);
            pnlDetailsCard.Controls.Add(lblBorrowerMeta);
            pnlDetailsCard.Controls.Add(lblBorrowerName);
            pnlDetailsCard.Location = new Point(24, 104);
            pnlDetailsCard.Name = "pnlDetailsCard";
            pnlDetailsCard.Size = new Size(672, 146);
            pnlDetailsCard.TabIndex = 2;
            pnlDetailsCard.Visible = false;
            // 
            // lblBorrowerName
            // 
            lblBorrowerName.AutoSize = true;
            lblBorrowerName.Location = new Point(20, 16);
            lblBorrowerName.Name = "lblBorrowerName";
            lblBorrowerName.Size = new Size(160, 24);
            lblBorrowerName.TabIndex = 0;
            lblBorrowerName.Text = "Borrower Name";
            // 
            // lblBorrowerMeta
            // 
            lblBorrowerMeta.AutoSize = true;
            lblBorrowerMeta.Location = new Point(20, 48);
            lblBorrowerMeta.Name = "lblBorrowerMeta";
            lblBorrowerMeta.Size = new Size(180, 20);
            lblBorrowerMeta.TabIndex = 1;
            lblBorrowerMeta.Text = "ID • Role • Email";
            // 
            // lblStandingBadge
            // 
            lblStandingBadge.AutoSize = true;
            lblStandingBadge.Location = new Point(500, 18);
            lblStandingBadge.Name = "lblStandingBadge";
            lblStandingBadge.Padding = new Padding(12, 6, 12, 6);
            lblStandingBadge.Size = new Size(136, 30);
            lblStandingBadge.TabIndex = 2;
            lblStandingBadge.Text = "Good Standing";
            // 
            // lblCreditScoreValue
            // 
            lblCreditScoreValue.AutoSize = true;
            lblCreditScoreValue.Location = new Point(20, 80);
            lblCreditScoreValue.Name = "lblCreditScoreValue";
            lblCreditScoreValue.Size = new Size(220, 22);
            lblCreditScoreValue.TabIndex = 3;
            lblCreditScoreValue.Text = "Credit Score: 100 pts — Good Standing";
            // 
            // lblBorrowEligibilityNote
            // 
            lblBorrowEligibilityNote.AutoSize = true;
            lblBorrowEligibilityNote.Location = new Point(20, 110);
            lblBorrowEligibilityNote.Name = "lblBorrowEligibilityNote";
            lblBorrowEligibilityNote.Size = new Size(220, 20);
            lblBorrowEligibilityNote.TabIndex = 4;
            lblBorrowEligibilityNote.Text = "Status: Eligible to borrow.";
            // 
            // pnlBorrowedCard
            // 
            pnlBorrowedCard.Controls.Add(lblNoBorrowedBooks);
            pnlBorrowedCard.Controls.Add(dgvBorrowedBooks);
            pnlBorrowedCard.Controls.Add(lblBorrowedHeader);
            pnlBorrowedCard.Location = new Point(24, 266);
            pnlBorrowedCard.Name = "pnlBorrowedCard";
            pnlBorrowedCard.Size = new Size(672, 236);
            pnlBorrowedCard.TabIndex = 3;
            pnlBorrowedCard.Visible = false;
            // 
            // lblBorrowedHeader
            // 
            lblBorrowedHeader.AutoSize = true;
            lblBorrowedHeader.Location = new Point(20, 16);
            lblBorrowedHeader.Name = "lblBorrowedHeader";
            lblBorrowedHeader.Size = new Size(196, 22);
            lblBorrowedHeader.TabIndex = 0;
            lblBorrowedHeader.Text = "Currently Borrowed Books";
            // 
            // dgvBorrowedBooks
            // 
            dgvBorrowedBooks.AllowUserToAddRows = false;
            dgvBorrowedBooks.AllowUserToDeleteRows = false;
            dgvBorrowedBooks.AllowUserToResizeRows = false;
            dgvBorrowedBooks.ColumnHeadersHeight = 36;
            dgvBorrowedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBorrowedBooks.Columns.AddRange(new DataGridViewColumn[] { colAccession, colBookTitle, colStatus, colDueDate });
            dgvBorrowedBooks.Location = new Point(20, 48);
            dgvBorrowedBooks.MultiSelect = false;
            dgvBorrowedBooks.Name = "dgvBorrowedBooks";
            dgvBorrowedBooks.ReadOnly = true;
            dgvBorrowedBooks.RowHeadersVisible = false;
            dgvBorrowedBooks.RowTemplate.Height = 32;
            dgvBorrowedBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowedBooks.Size = new Size(632, 168);
            dgvBorrowedBooks.TabIndex = 1;
            // 
            // colAccession
            // 
            colAccession.FillWeight = 22F;
            colAccession.HeaderText = "Accession No.";
            colAccession.Name = "colAccession";
            colAccession.ReadOnly = true;
            // 
            // colBookTitle
            // 
            colBookTitle.FillWeight = 41F;
            colBookTitle.HeaderText = "Book Title";
            colBookTitle.Name = "colBookTitle";
            colBookTitle.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 17F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colDueDate
            // 
            colDueDate.FillWeight = 20F;
            colDueDate.HeaderText = "Due Date";
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            // 
            // lblNoBorrowedBooks
            // 
            lblNoBorrowedBooks.AutoSize = true;
            lblNoBorrowedBooks.Location = new Point(20, 56);
            lblNoBorrowedBooks.Name = "lblNoBorrowedBooks";
            lblNoBorrowedBooks.Size = new Size(218, 20);
            lblNoBorrowedBooks.TabIndex = 2;
            lblNoBorrowedBooks.Text = "No currently borrowed books.";
            lblNoBorrowedBooks.Visible = false;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(576, 518);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 36);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmEligibility
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(720, 570);
            Controls.Add(btnClose);
            Controls.Add(pnlBorrowedCard);
            Controls.Add(pnlDetailsCard);
            Controls.Add(lblNotFound);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmEligibility";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Check Borrower Eligibility";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDetailsCard.ResumeLayout(false);
            pnlDetailsCard.PerformLayout();
            pnlBorrowedCard.ResumeLayout(false);
            pnlBorrowedCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowedBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblNotFound = null!;
        private Panel pnlDetailsCard = null!;
        private Label lblBorrowerName = null!;
        private Label lblBorrowerMeta = null!;
        private Label lblStandingBadge = null!;
        private Label lblCreditScoreValue = null!;
        private Label lblBorrowEligibilityNote = null!;
        private Panel pnlBorrowedCard = null!;
        private Label lblBorrowedHeader = null!;
        private DataGridView dgvBorrowedBooks = null!;
        private DataGridViewTextBoxColumn colAccession = null!;
        private DataGridViewTextBoxColumn colBookTitle = null!;
        private DataGridViewTextBoxColumn colStatus = null!;
        private DataGridViewTextBoxColumn colDueDate = null!;
        private Label lblNoBorrowedBooks = null!;
        private Button btnClose = null!;
    }
}