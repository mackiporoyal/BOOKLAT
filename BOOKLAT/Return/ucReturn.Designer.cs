#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Return
{
    partial class ucReturn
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
            tlpRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblEyebrow = new Label();
            lblPageTitle = new Label();
            tlpBody = new TableLayoutPanel();
            tlpLeft = new TableLayoutPanel();
            pnlFindCard = new Panel();
            tlpFind = new TableLayoutPanel();
            lblFindHeading = new Label();
            lblStudentNoCaption = new Label();
            lblFilterCaption = new Label();
            txtStudentNo = new TextBox();
            txtFilterQuery = new TextBox();
            btnLookup = new Button();
            lblStudentSummary = new Label();
            pnlChooseCard = new Panel();
            tlpChoose = new TableLayoutPanel();
            lblChooseHeading = new Label();
            pnlLoanStatusFilter = new Panel();
            lblLoanStatusFilter = new Label();
            dgvLoans = new DataGridView();
            colSelect = new DataGridViewCheckBoxColumn();
            colBook = new DataGridViewTextBoxColumn();
            colDue = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            lblNoteCaption = new Label();
            txtLibrarianNote = new TextBox();
            lblReturnInstruction = new Label();
            btnSubmitReturn = new Button();
            pnlHistoryCard = new Panel();
            tlpHistory = new TableLayoutPanel();
            lblHistoryHeading = new Label();
            dgvHistory = new DataGridView();
            hColBook = new DataGridViewTextBoxColumn();
            hColStatus = new DataGridViewTextBoxColumn();
            hColDate = new DataGridViewTextBoxColumn();

            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpBody.SuspendLayout();
            tlpLeft.SuspendLayout();
            pnlFindCard.SuspendLayout();
            tlpFind.SuspendLayout();
            pnlChooseCard.SuspendLayout();
            tlpChoose.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
            pnlHistoryCard.SuspendLayout();
            tlpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            //
            // tlpRoot : header | body
            //
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlHeader, 0, 0);
            tlpRoot.Controls.Add(tlpBody, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(28, 14, 28, 16);
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(lblEyebrow);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Name = "pnlHeader";
            //
            lblEyebrow.AutoSize = true;
            lblEyebrow.Location = new Point(2, 0);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.Text = "Circulation desk";
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.Location = new Point(0, 22);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Return book";
            //
            // tlpBody : loans column (left) | history column (right)
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(tlpLeft, 0, 0);
            tlpBody.Controls.Add(pnlHistoryCard, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            //
            // tlpLeft : find card | choose card
            //
            tlpLeft.AutoScroll = true;
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.RowCount = 2;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.Controls.Add(pnlFindCard, 0, 0);
            tlpLeft.Controls.Add(pnlChooseCard, 0, 1);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Margin = new Padding(0, 0, 18, 0);
            tlpLeft.Name = "tlpLeft";
            //
            // pnlFindCard
            //
            pnlFindCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFindCard.AutoSize = true;
            pnlFindCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFindCard.Controls.Add(tlpFind);
            pnlFindCard.Margin = new Padding(0, 0, 0, 14);
            pnlFindCard.Name = "pnlFindCard";
            pnlFindCard.Padding = new Padding(16);
            //
            // tlpFind : heading / captions / inputs / summary
            //
            tlpFind.AutoSize = true;
            tlpFind.ColumnCount = 3;
            tlpFind.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpFind.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpFind.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tlpFind.RowCount = 4;
            tlpFind.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFind.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFind.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFind.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFind.Controls.Add(lblFindHeading, 0, 0);
            tlpFind.Controls.Add(lblStudentNoCaption, 0, 1);
            tlpFind.Controls.Add(lblFilterCaption, 1, 1);
            tlpFind.Controls.Add(txtStudentNo, 0, 2);
            tlpFind.Controls.Add(txtFilterQuery, 1, 2);
            tlpFind.Controls.Add(btnLookup, 2, 2);
            tlpFind.Controls.Add(lblStudentSummary, 0, 3);
            tlpFind.SetColumnSpan(lblFindHeading, 3);
            tlpFind.SetColumnSpan(lblStudentSummary, 3);
            tlpFind.Dock = DockStyle.Top;
            tlpFind.Name = "tlpFind";
            //
            lblFindHeading.AutoSize = true;
            lblFindHeading.Margin = new Padding(0, 0, 0, 8);
            lblFindHeading.Name = "lblFindHeading";
            lblFindHeading.Text = "Find your loans";
            //
            lblStudentNoCaption.AutoSize = true;
            lblStudentNoCaption.Margin = new Padding(0, 0, 0, 2);
            lblStudentNoCaption.Name = "lblStudentNoCaption";
            lblStudentNoCaption.Text = "STUDENT NO.";
            //
            lblFilterCaption.AutoSize = true;
            lblFilterCaption.Margin = new Padding(0, 0, 0, 2);
            lblFilterCaption.Name = "lblFilterCaption";
            lblFilterCaption.Text = "FILTER (OPTIONAL)";
            //
            txtStudentNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtStudentNo.BorderStyle = BorderStyle.FixedSingle;
            txtStudentNo.Margin = new Padding(0, 0, 12, 0);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.MaxLength = 11;
            txtStudentNo.PlaceholderText = "e.g., 02000123456";
            txtStudentNo.KeyDown += txtStudentNo_KeyDown;
            //
            txtFilterQuery.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFilterQuery.BorderStyle = BorderStyle.FixedSingle;
            txtFilterQuery.Margin = new Padding(0, 0, 12, 0);
            txtFilterQuery.Name = "txtFilterQuery";
            txtFilterQuery.PlaceholderText = "Title, ISBN or accession no.";
            txtFilterQuery.TextChanged += txtFilterQuery_TextChanged;
            //
            btnLookup.Dock = DockStyle.Fill;
            btnLookup.FlatStyle = FlatStyle.Flat;
            btnLookup.Margin = new Padding(0);
            btnLookup.MinimumSize = new Size(0, 38);
            btnLookup.Name = "btnLookup";
            btnLookup.Text = "Look up";
            btnLookup.UseVisualStyleBackColor = false;
            btnLookup.Click += btnLookup_Click;
            //
            lblStudentSummary.AutoSize = true;
            lblStudentSummary.Margin = new Padding(0, 10, 0, 0);
            lblStudentSummary.Name = "lblStudentSummary";
            lblStudentSummary.Text = "—";
            //
            // pnlChooseCard
            //
            pnlChooseCard.AutoScroll = true;
            pnlChooseCard.Controls.Add(tlpChoose);
            pnlChooseCard.Dock = DockStyle.Fill;
            pnlChooseCard.Margin = new Padding(0);
            pnlChooseCard.Name = "pnlChooseCard";
            //
            // tlpChoose : heading / loans grid / note caption / note / instruction / submit
            //
            tlpChoose.AutoScroll = true;
            tlpChoose.ColumnCount = 1;
            tlpChoose.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpChoose.RowCount = 7;
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpChoose.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpChoose.Controls.Add(lblChooseHeading, 0, 0);
            tlpChoose.Controls.Add(pnlLoanStatusFilter, 0, 1);
            tlpChoose.Controls.Add(dgvLoans, 0, 2);
            tlpChoose.Controls.Add(lblNoteCaption, 0, 3);
            tlpChoose.Controls.Add(txtLibrarianNote, 0, 4);
            tlpChoose.Controls.Add(lblReturnInstruction, 0, 5);
            tlpChoose.Controls.Add(btnSubmitReturn, 0, 6);
            tlpChoose.Dock = DockStyle.Fill;
            tlpChoose.Name = "tlpChoose";
            tlpChoose.Padding = new Padding(16);
            //
            lblChooseHeading.AutoSize = true;
            lblChooseHeading.Margin = new Padding(0, 0, 0, 8);
            lblChooseHeading.Name = "lblChooseHeading";
            lblChooseHeading.Text = "Choose the books you are returning";
            //
            // pnlLoanStatusFilter
            //
            pnlLoanStatusFilter.Controls.Add(lblLoanStatusFilter);
            pnlLoanStatusFilter.Dock = DockStyle.Fill;
            pnlLoanStatusFilter.Margin = new Padding(0, 0, 0, 8);
            pnlLoanStatusFilter.Name = "pnlLoanStatusFilter";
            pnlLoanStatusFilter.Size = new Size(0, 34);
            //
            lblLoanStatusFilter.AutoSize = true;
            lblLoanStatusFilter.Dock = DockStyle.Left;
            lblLoanStatusFilter.Name = "lblLoanStatusFilter";
            lblLoanStatusFilter.Text = "SHOW:";
            lblLoanStatusFilter.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dgvLoans
            //
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.AllowUserToDeleteRows = false;
            dgvLoans.AllowUserToResizeRows = false;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLoans.Columns.AddRange(new DataGridViewColumn[] { colSelect, colBook, colDue, colState });
            dgvLoans.Dock = DockStyle.Fill;
            dgvLoans.Margin = new Padding(0, 0, 0, 10);
            dgvLoans.MinimumSize = new Size(0, 110);
            dgvLoans.MultiSelect = false;
            dgvLoans.Name = "dgvLoans";
            dgvLoans.RowHeadersVisible = false;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.TabIndex = 2;
            dgvLoans.CellClick += dgvLoans_CellClick;
            dgvLoans.CellValueChanged += dgvLoans_CellValueChanged;
            dgvLoans.CurrentCellDirtyStateChanged += dgvLoans_CurrentCellDirtyStateChanged;
            //
            colSelect.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colSelect.HeaderText = "";
            colSelect.MinimumWidth = 36;
            colSelect.Name = "colSelect";
            colSelect.Resizable = DataGridViewTriState.False;
            colSelect.SortMode = DataGridViewColumnSortMode.NotSortable;
            colSelect.Width = 52;
            //
            colBook.FillWeight = 48F;
            colBook.HeaderText = "Book";
            colBook.MinimumWidth = 140;
            colBook.Name = "colBook";
            colBook.ReadOnly = true;
            colBook.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            colDue.FillWeight = 20F;
            colDue.HeaderText = "Due";
            colDue.MinimumWidth = 85;
            colDue.Name = "colDue";
            colDue.ReadOnly = true;
            colDue.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            colState.FillWeight = 32F;
            colState.HeaderText = "Status";
            colState.MinimumWidth = 105;
            colState.Name = "colState";
            colState.ReadOnly = true;
            colState.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            lblNoteCaption.AutoSize = true;
            lblNoteCaption.Margin = new Padding(0, 0, 0, 2);
            lblNoteCaption.Name = "lblNoteCaption";
            lblNoteCaption.Text = "NOTE FOR THE LIBRARIAN";
            //
            txtLibrarianNote.BorderStyle = BorderStyle.FixedSingle;
            txtLibrarianNote.Dock = DockStyle.Top;
            txtLibrarianNote.Margin = new Padding(0);
            txtLibrarianNote.Name = "txtLibrarianNote";
            txtLibrarianNote.PlaceholderText = "Optional";
            //
            lblReturnInstruction.AutoSize = true;
            lblReturnInstruction.Dock = DockStyle.Top;
            lblReturnInstruction.Margin = new Padding(0, 8, 0, 6);
            lblReturnInstruction.Name = "lblReturnInstruction";
            lblReturnInstruction.Text = "Bring the books to the circulation desk. A librarian checks each book's condition and applies any fine before it counts as returned.";
            //
            btnSubmitReturn.Anchor = AnchorStyles.Left;
            btnSubmitReturn.FlatStyle = FlatStyle.Flat;
            btnSubmitReturn.Margin = new Padding(0, 4, 0, 0);
            btnSubmitReturn.MinimumSize = new Size(300, 44);
            btnSubmitReturn.Name = "btnSubmitReturn";
            btnSubmitReturn.Text = "Submit return request";
            btnSubmitReturn.UseVisualStyleBackColor = false;
            btnSubmitReturn.Click += btnSubmitReturn_Click;
            //
            // pnlHistoryCard (right column)
            //
            pnlHistoryCard.AutoScroll = true;
            pnlHistoryCard.Controls.Add(tlpHistory);
            pnlHistoryCard.Dock = DockStyle.Fill;
            pnlHistoryCard.Margin = new Padding(0);
            pnlHistoryCard.Name = "pnlHistoryCard";
            //
            tlpHistory.ColumnCount = 1;
            tlpHistory.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHistory.RowCount = 2;
            tlpHistory.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHistory.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHistory.Controls.Add(lblHistoryHeading, 0, 0);
            tlpHistory.Controls.Add(dgvHistory, 0, 1);
            tlpHistory.Dock = DockStyle.Fill;
            tlpHistory.Name = "tlpHistory";
            tlpHistory.Padding = new Padding(16);
            //
            lblHistoryHeading.AutoSize = true;
            lblHistoryHeading.Margin = new Padding(0, 0, 0, 8);
            lblHistoryHeading.Name = "lblHistoryHeading";
            lblHistoryHeading.Text = "My return requests";
            //
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AllowUserToResizeRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { hColBook, hColStatus, hColDate });
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Margin = new Padding(0);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.TabIndex = 1;
            //
            hColBook.FillWeight = 40F;
            hColBook.HeaderText = "Book";
            hColBook.MinimumWidth = 110;
            hColBook.Name = "hColBook";
            hColBook.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            hColStatus.FillWeight = 36F;
            hColStatus.HeaderText = "Status";
            hColStatus.MinimumWidth = 85;
            hColStatus.Name = "hColStatus";
            hColStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            hColDate.FillWeight = 24F;
            hColDate.HeaderText = "Date";
            hColDate.MinimumWidth = 65;
            hColDate.Name = "hColDate";
            hColDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // ucReturn
            //
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            Controls.Add(tlpRoot);
            MinimumSize = new Size(860, 480);
            Name = "ucReturn";
            Size = new Size(1200, 760);

            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpBody.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            tlpLeft.PerformLayout();
            pnlFindCard.ResumeLayout(false);
            pnlFindCard.PerformLayout();
            tlpFind.ResumeLayout(false);
            tlpFind.PerformLayout();
            pnlChooseCard.ResumeLayout(false);
            tlpChoose.ResumeLayout(false);
            tlpChoose.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
            pnlHistoryCard.ResumeLayout(false);
            tlpHistory.ResumeLayout(false);
            tlpHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private Label lblEyebrow;
        private Label lblPageTitle;
        private TableLayoutPanel tlpBody;
        private TableLayoutPanel tlpLeft;
        private Panel pnlFindCard;
        private TableLayoutPanel tlpFind;
        private Label lblFindHeading;
        private Label lblStudentNoCaption;
        private Label lblFilterCaption;
        private TextBox txtStudentNo;
        private TextBox txtFilterQuery;
        private Button btnLookup;
        private Label lblStudentSummary;
        private Panel pnlChooseCard;
        private TableLayoutPanel tlpChoose;
        private Label lblChooseHeading;
        private Panel pnlLoanStatusFilter;
        private Label lblLoanStatusFilter;
        private DataGridView dgvLoans;
        private DataGridViewCheckBoxColumn colSelect;
        private DataGridViewTextBoxColumn colBook;
        private DataGridViewTextBoxColumn colDue;
        private DataGridViewTextBoxColumn colState;
        private Label lblNoteCaption;
        private TextBox txtLibrarianNote;
        private Label lblReturnInstruction;
        private Button btnSubmitReturn;
        private Panel pnlHistoryCard;
        private TableLayoutPanel tlpHistory;
        private Label lblHistoryHeading;
        private DataGridView dgvHistory;
        private DataGridViewTextBoxColumn hColBook;
        private DataGridViewTextBoxColumn hColStatus;
        private DataGridViewTextBoxColumn hColDate;
    }
}