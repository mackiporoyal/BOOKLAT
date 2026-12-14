#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageBooksThesis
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpRoot = new TableLayoutPanel();
            pnlActions = new TableLayoutPanel();
            btnAddBook = new Button();
            btnDeleteBook = new Button();
            btnAddThesis = new Button();
            btnDeleteThesis = new Button();
            pnlFilterRow = new TableLayoutPanel();
            pnlLeftControls = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClearSearch = new Button();
            btnEditBook = new Button();
            btnCopyIsbn = new Button();
            btnEditThesis = new Button();
            pnlFilterHost = new Panel();
            pnlTableCard = new Panel();
            gridCatalog = new DataGridView();
            colSelect = new DataGridViewCheckBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colAccession = new DataGridViewTextBoxColumn();
            colSection = new DataGridViewTextBoxColumn();
            colCopies = new DataGridViewTextBoxColumn();
            colYear = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblSummary = new Label();
            tlpRoot.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlFilterRow.SuspendLayout();
            pnlLeftControls.SuspendLayout();
            pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCatalog).BeginInit();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlActions, 0, 0);
            tlpRoot.Controls.Add(pnlFilterRow, 0, 1);
            tlpRoot.Controls.Add(pnlTableCard, 0, 2);
            tlpRoot.Controls.Add(lblSummary, 0, 3);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(32, 16);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.Size = new Size(984, 680);
            tlpRoot.TabIndex = 0;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.BorderStyle = BorderStyle.FixedSingle;
            pnlActions.ColumnCount = 4;
            pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlActions.Controls.Add(btnAddBook, 0, 0);
            pnlActions.Controls.Add(btnDeleteBook, 1, 0);
            pnlActions.Controls.Add(btnAddThesis, 2, 0);
            pnlActions.Controls.Add(btnDeleteThesis, 3, 0);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 0);
            pnlActions.Margin = new Padding(0, 0, 0, 12);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(12);
            pnlActions.RowCount = 1;
            pnlActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlActions.Size = new Size(984, 84);
            pnlActions.TabIndex = 0;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.FromArgb(16, 35, 72);
            btnAddBook.Cursor = Cursors.Hand;
            btnAddBook.Dock = DockStyle.Fill;
            btnAddBook.FlatAppearance.BorderSize = 0;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddBook.ForeColor = Color.White;
            btnAddBook.Location = new Point(12, 12);
            btnAddBook.Margin = new Padding(0, 0, 6, 0);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(233, 58);
            btnAddBook.TabIndex = 0;
            btnAddBook.Text = "+ Add book";
            btnAddBook.UseVisualStyleBackColor = false;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.White;
            btnDeleteBook.Cursor = Cursors.Hand;
            btnDeleteBook.Dock = DockStyle.Fill;
            btnDeleteBook.FlatAppearance.BorderColor = Color.FromArgb(182, 54, 42);
            btnDeleteBook.FlatStyle = FlatStyle.Flat;
            btnDeleteBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteBook.ForeColor = Color.FromArgb(182, 54, 42);
            btnDeleteBook.Location = new Point(251, 12);
            btnDeleteBook.Margin = new Padding(0, 0, 6, 0);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(233, 58);
            btnDeleteBook.TabIndex = 1;
            btnDeleteBook.Text = "Delete book";
            btnDeleteBook.UseVisualStyleBackColor = false;
            // 
            // btnAddThesis
            // 
            btnAddThesis.BackColor = Color.FromArgb(245, 180, 0);
            btnAddThesis.Cursor = Cursors.Hand;
            btnAddThesis.Dock = DockStyle.Fill;
            btnAddThesis.FlatAppearance.BorderSize = 0;
            btnAddThesis.FlatStyle = FlatStyle.Flat;
            btnAddThesis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddThesis.ForeColor = Color.FromArgb(16, 35, 72);
            btnAddThesis.Location = new Point(490, 12);
            btnAddThesis.Margin = new Padding(0, 0, 6, 0);
            btnAddThesis.Name = "btnAddThesis";
            btnAddThesis.Size = new Size(233, 58);
            btnAddThesis.TabIndex = 2;
            btnAddThesis.Text = "+ Add thesis";
            btnAddThesis.UseVisualStyleBackColor = false;
            // 
            // btnDeleteThesis
            // 
            btnDeleteThesis.BackColor = Color.White;
            btnDeleteThesis.Cursor = Cursors.Hand;
            btnDeleteThesis.Dock = DockStyle.Fill;
            btnDeleteThesis.FlatAppearance.BorderColor = Color.FromArgb(182, 54, 42);
            btnDeleteThesis.FlatStyle = FlatStyle.Flat;
            btnDeleteThesis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteThesis.ForeColor = Color.FromArgb(182, 54, 42);
            btnDeleteThesis.Location = new Point(729, 12);
            btnDeleteThesis.Margin = new Padding(0);
            btnDeleteThesis.Name = "btnDeleteThesis";
            btnDeleteThesis.Size = new Size(241, 58);
            btnDeleteThesis.TabIndex = 3;
            btnDeleteThesis.Text = "Delete thesis";
            btnDeleteThesis.UseVisualStyleBackColor = false;
            // 
            // pnlFilterRow
            // 
            pnlFilterRow.AutoSize = true;
            pnlFilterRow.BackColor = Color.Transparent;
            pnlFilterRow.ColumnCount = 2;
            pnlFilterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFilterRow.ColumnStyles.Add(new ColumnStyle());
            pnlFilterRow.Controls.Add(pnlLeftControls, 0, 0);
            pnlFilterRow.Controls.Add(pnlFilterHost, 1, 0);
            pnlFilterRow.Dock = DockStyle.Top;
            pnlFilterRow.Location = new Point(0, 96);
            pnlFilterRow.Margin = new Padding(0, 0, 0, 12);
            pnlFilterRow.Name = "pnlFilterRow";
            pnlFilterRow.RowCount = 1;
            pnlFilterRow.RowStyles.Add(new RowStyle());
            pnlFilterRow.Size = new Size(984, 46);
            pnlFilterRow.TabIndex = 1;
            // 
            // pnlLeftControls
            // 
            pnlLeftControls.AutoSize = true;
            pnlLeftControls.BackColor = Color.Transparent;
            pnlLeftControls.Controls.Add(txtSearch);
            pnlLeftControls.Controls.Add(btnSearch);
            pnlLeftControls.Controls.Add(btnEditBook);
            pnlLeftControls.Controls.Add(btnCopyIsbn);
            pnlLeftControls.Controls.Add(btnEditThesis);
            pnlLeftControls.Dock = DockStyle.Fill;
            pnlLeftControls.Location = new Point(0, 0);
            pnlLeftControls.Margin = new Padding(0);
            pnlLeftControls.Name = "pnlLeftControls";
            pnlLeftControls.Size = new Size(634, 46);
            pnlLeftControls.TabIndex = 0;
            pnlLeftControls.WrapContents = false;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.ForeColor = Color.FromArgb(16, 35, 72);
            txtSearch.Location = new Point(0, 7);
            txtSearch.Margin = new Padding(0, 7, 8, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search title, author, ISBN, section...";
            txtSearch.Size = new Size(185, 24);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(16, 35, 72);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(193, 2);
            btnSearch.Margin = new Padding(0, 2, 8, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(92, 42);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnClearSearch
            // 
            btnClearSearch.BackColor = Color.White;
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.FlatAppearance.BorderColor = Color.FromArgb(190, 184, 174);
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnClearSearch.ForeColor = Color.FromArgb(95, 108, 128);
            btnClearSearch.Location = new Point(293, 2);
            btnClearSearch.Margin = new Padding(0, 2, 8, 2);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(70, 42);
            btnClearSearch.TabIndex = 2;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;
            // 
            // btnEditBook
            // 
            btnEditBook.BackColor = Color.White;
            btnEditBook.Cursor = Cursors.Hand;
            btnEditBook.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnEditBook.FlatStyle = FlatStyle.Flat;
            btnEditBook.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnEditBook.ForeColor = Color.FromArgb(16, 35, 72);
            btnEditBook.Location = new Point(371, 2);
            btnEditBook.Margin = new Padding(0, 2, 8, 2);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(106, 42);
            btnEditBook.TabIndex = 3;
            btnEditBook.Text = "Edit book";
            btnEditBook.UseVisualStyleBackColor = false;
            btnEditBook.Visible = false;
            // 
            // btnCopyIsbn
            // 
            btnCopyIsbn.BackColor = Color.White;
            btnCopyIsbn.Cursor = Cursors.Hand;
            btnCopyIsbn.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnCopyIsbn.FlatStyle = FlatStyle.Flat;
            btnCopyIsbn.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnCopyIsbn.ForeColor = Color.FromArgb(16, 35, 72);
            btnCopyIsbn.Location = new Point(485, 2);
            btnCopyIsbn.Margin = new Padding(0, 2, 8, 2);
            btnCopyIsbn.Name = "btnCopyIsbn";
            btnCopyIsbn.Size = new Size(106, 42);
            btnCopyIsbn.TabIndex = 4;
            btnCopyIsbn.Text = "Copy ISBN";
            btnCopyIsbn.UseVisualStyleBackColor = false;
            btnCopyIsbn.Visible = false;
            // 
            // btnEditThesis
            // 
            btnEditThesis.BackColor = Color.White;
            btnEditThesis.Cursor = Cursors.Hand;
            btnEditThesis.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnEditThesis.FlatStyle = FlatStyle.Flat;
            btnEditThesis.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnEditThesis.ForeColor = Color.FromArgb(16, 35, 72);
            btnEditThesis.Location = new Point(599, 2);
            btnEditThesis.Margin = new Padding(0, 2, 8, 2);
            btnEditThesis.Name = "btnEditThesis";
            btnEditThesis.Size = new Size(106, 42);
            btnEditThesis.TabIndex = 5;
            btnEditThesis.Text = "Edit thesis";
            btnEditThesis.UseVisualStyleBackColor = false;
            btnEditThesis.Visible = false;
            // 
            // pnlFilterHost
            // 
            pnlFilterHost.Anchor = AnchorStyles.Right;
            pnlFilterHost.BackColor = Color.Transparent;
            pnlFilterHost.Location = new Point(646, 2);
            pnlFilterHost.Margin = new Padding(12, 2, 0, 2);
            pnlFilterHost.Name = "pnlFilterHost";
            pnlFilterHost.Size = new Size(338, 42);
            pnlFilterHost.TabIndex = 1;
            // 
            // pnlTableCard
            // 
            pnlTableCard.BackColor = Color.White;
            pnlTableCard.BorderStyle = BorderStyle.FixedSingle;
            pnlTableCard.Controls.Add(gridCatalog);
            pnlTableCard.Dock = DockStyle.Fill;
            pnlTableCard.Location = new Point(0, 154);
            pnlTableCard.Margin = new Padding(0);
            pnlTableCard.Name = "pnlTableCard";
            pnlTableCard.Padding = new Padding(12);
            pnlTableCard.Size = new Size(984, 503);
            pnlTableCard.TabIndex = 2;
            // 
            // gridCatalog
            // 
            gridCatalog.AllowUserToAddRows = false;
            gridCatalog.AllowUserToDeleteRows = false;
            gridCatalog.AllowUserToResizeRows = false;
            gridCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCatalog.BackgroundColor = Color.White;
            gridCatalog.BorderStyle = BorderStyle.None;
            gridCatalog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 241, 232);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(95, 108, 128);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            gridCatalog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridCatalog.ColumnHeadersHeight = 36;
            gridCatalog.Columns.AddRange(new DataGridViewColumn[] { colSelect, colType, colTitle, colAuthor, colId, colAccession, colSection, colCopies, colYear, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.25F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(16, 35, 72);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(224, 234, 248);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(16, 35, 72);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridCatalog.DefaultCellStyle = dataGridViewCellStyle2;
            gridCatalog.Dock = DockStyle.Fill;
            gridCatalog.EnableHeadersVisualStyles = false;
            gridCatalog.GridColor = Color.FromArgb(232, 226, 214);
            gridCatalog.Location = new Point(12, 12);
            gridCatalog.MultiSelect = false;
            gridCatalog.Name = "gridCatalog";
            gridCatalog.RowHeadersVisible = false;
            gridCatalog.RowTemplate.Height = 44;
            gridCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCatalog.Size = new Size(958, 477);
            gridCatalog.TabIndex = 0;
            // 
            // colSelect
            // 
            colSelect.FillWeight = 7F;
            colSelect.HeaderText = "Select";
            colSelect.Name = "colSelect";
            // 
            // colType
            // 
            colType.FillWeight = 9F;
            colType.HeaderText = "Type";
            colType.Name = "colType";
            colType.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.FillWeight = 25F;
            colTitle.HeaderText = "Title";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.FillWeight = 16F;
            colAuthor.HeaderText = "Author";
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colId
            // 
            colId.FillWeight = 14F;
            colId.HeaderText = "ISBN / Code";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colAccession
            // 
            colAccession.FillWeight = 16F;
            colAccession.HeaderText = "Accession No.";
            colAccession.Name = "colAccession";
            colAccession.ReadOnly = true;
            // 
            // colSection
            // 
            colSection.FillWeight = 10F;
            colSection.HeaderText = "Section";
            colSection.Name = "colSection";
            colSection.ReadOnly = true;
            // 
            // colCopies
            // 
            colCopies.FillWeight = 8F;
            colCopies.HeaderText = "Copies";
            colCopies.Name = "colCopies";
            colCopies.ReadOnly = true;
            // 
            // colYear
            // 
            colYear.FillWeight = 8F;
            colYear.HeaderText = "Year";
            colYear.Name = "colYear";
            colYear.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colStatus.FillWeight = 20F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 8.75F);
            lblSummary.ForeColor = Color.FromArgb(95, 108, 128);
            lblSummary.Location = new Point(2, 665);
            lblSummary.Margin = new Padding(2, 8, 0, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(127, 15);
            lblSummary.TabIndex = 3;
            lblSummary.Text = "Showing 0 of 0 records";
            // 
            // ucManageBooksThesis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(tlpRoot);
            Name = "ucManageBooksThesis";
            Padding = new Padding(32, 16, 32, 24);
            Size = new Size(1048, 720);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            pnlActions.ResumeLayout(false);
            pnlFilterRow.ResumeLayout(false);
            pnlFilterRow.PerformLayout();
            pnlLeftControls.ResumeLayout(false);
            pnlLeftControls.PerformLayout();
            pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridCatalog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private TableLayoutPanel pnlActions;
        private Button btnAddBook;
        private Button btnDeleteBook;
        private Button btnAddThesis;
        private Button btnDeleteThesis;
        private TableLayoutPanel pnlFilterRow;
        private FlowLayoutPanel pnlLeftControls;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClearSearch;
        private Button btnEditBook;
        private Button btnCopyIsbn;
        private Button btnEditThesis;
        private Panel pnlFilterHost;
        private Panel pnlTableCard;
        private DataGridView gridCatalog;
        private DataGridViewCheckBoxColumn colSelect;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colAccession;
        private DataGridViewTextBoxColumn colSection;
        private DataGridViewTextBoxColumn colCopies;
        private DataGridViewTextBoxColumn colYear;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblSummary;
    }
}