#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Browse
{
    partial class frmBookDetails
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tlpForm = new TableLayoutPanel();
            tlpBody = new TableLayoutPanel();
            tlpLeft = new TableLayoutPanel();
            pbBookCover = new PictureBox();
            lblAvailabilityBanner = new Label();
            lblCopiesHint = new Label();
            btnLocateBook = new Button();
            tlpRight = new TableLayoutPanel();
            lblSectionTag = new Label();
            lblBookTitle = new Label();
            lblBookAuthor = new Label();
            pnlFactsCard = new Panel();
            tlpFacts = new TableLayoutPanel();
            lblYearCap = new Label();
            lblYear = new Label();
            lblPagesCap = new Label();
            lblPages = new Label();
            lblPublisherCap = new Label();
            lblPublisher = new Label();
            lblIsbnCap = new Label();
            lblIsbn = new Label();
            lblCallNoCap = new Label();
            lblCallNo = new Label();
            lblEditionCap = new Label();
            lblEdition = new Label();
            pnlSynopsisCard = new Panel();
            tlpSynopsis = new TableLayoutPanel();
            lblSynopsisHeading = new Label();
            lblSynopsisBody = new Label();
            pnlRulesCard = new Panel();
            tlpRules = new TableLayoutPanel();
            lblRulesHeading = new Label();
            lblRulesBody = new Label();
            pnlQueueCard = new Panel();
            tlpQueue = new TableLayoutPanel();
            tlpQueueHeader = new TableLayoutPanel();
            lblQueueHeading = new Label();
            lblQueueBadge = new Label();
            lblQueueNote = new Label();
            dgvQueue = new DataGridView();
            colPosition = new DataGridViewTextBoxColumn();
            colBorrower = new DataGridViewTextBoxColumn();
            colJoined = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            flpFooter = new FlowLayoutPanel();
            btnClose = new Button();

            tlpForm.SuspendLayout();
            tlpBody.SuspendLayout();
            tlpLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbBookCover).BeginInit();
            tlpRight.SuspendLayout();
            pnlFactsCard.SuspendLayout();
            tlpFacts.SuspendLayout();
            pnlSynopsisCard.SuspendLayout();
            tlpSynopsis.SuspendLayout();
            pnlRulesCard.SuspendLayout();
            tlpRules.SuspendLayout();
            pnlQueueCard.SuspendLayout();
            tlpQueue.SuspendLayout();
            tlpQueueHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQueue).BeginInit();
            flpFooter.SuspendLayout();
            SuspendLayout();
            //
            // tlpForm : body | footer
            //
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.RowCount = 2;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpForm.Controls.Add(tlpBody, 0, 0);
            tlpForm.Controls.Add(flpFooter, 0, 1);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Name = "tlpForm";
            tlpForm.Padding = new Padding(24, 20, 24, 8);
            //
            // tlpBody : cover column | details column
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(tlpLeft, 0, 0);
            tlpBody.Controls.Add(tlpRight, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            //
            // tlpLeft : cover / availability / copies / locate
            //
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.RowCount = 5;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 310F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.Controls.Add(pbBookCover, 0, 0);
            tlpLeft.Controls.Add(lblAvailabilityBanner, 0, 1);
            tlpLeft.Controls.Add(lblCopiesHint, 0, 2);
            tlpLeft.Controls.Add(btnLocateBook, 0, 3);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Margin = new Padding(0, 0, 20, 0);
            tlpLeft.Name = "tlpLeft";
            //
            // pbBookCover
            //
            pbBookCover.BackColor = Color.FromArgb(36, 72, 152);
            pbBookCover.Dock = DockStyle.Fill;
            pbBookCover.Margin = new Padding(0);
            pbBookCover.Name = "pbBookCover";
            pbBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            pbBookCover.TabStop = false;
            pbBookCover.Paint += PbBookCover_Paint;
            //
            // lblAvailabilityBanner
            //
            lblAvailabilityBanner.Dock = DockStyle.Fill;
            lblAvailabilityBanner.Margin = new Padding(0, 8, 0, 0);
            lblAvailabilityBanner.Name = "lblAvailabilityBanner";
            lblAvailabilityBanner.Text = "Available";
            lblAvailabilityBanner.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblCopiesHint
            //
            lblCopiesHint.Dock = DockStyle.Fill;
            lblCopiesHint.Margin = new Padding(0);
            lblCopiesHint.Name = "lblCopiesHint";
            lblCopiesHint.Text = "2 of 3 copies on the shelf";
            lblCopiesHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnLocateBook
            //
            btnLocateBook.Dock = DockStyle.Fill;
            btnLocateBook.FlatStyle = FlatStyle.Flat;
            btnLocateBook.Margin = new Padding(0, 4, 0, 0);
            btnLocateBook.Name = "btnLocateBook";
            btnLocateBook.Text = "Locate this book";
            btnLocateBook.UseVisualStyleBackColor = false;
            btnLocateBook.Click += btnLocateBook_Click;
            //
            // tlpRight : tag / title / author / facts / synopsis / rules / queue
            //
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.RowCount = 7;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(lblSectionTag, 0, 0);
            tlpRight.Controls.Add(lblBookTitle, 0, 1);
            tlpRight.Controls.Add(lblBookAuthor, 0, 2);
            tlpRight.Controls.Add(pnlFactsCard, 0, 3);
            tlpRight.Controls.Add(pnlSynopsisCard, 0, 4);
            tlpRight.Controls.Add(pnlRulesCard, 0, 5);
            tlpRight.Controls.Add(pnlQueueCard, 0, 6);
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Name = "tlpRight";
            //
            // lblSectionTag
            //
            lblSectionTag.Dock = DockStyle.Fill;
            lblSectionTag.Margin = new Padding(0);
            lblSectionTag.Name = "lblSectionTag";
            lblSectionTag.Text = "SECTION";
            lblSectionTag.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblBookTitle
            //
            lblBookTitle.AutoEllipsis = true;
            lblBookTitle.Dock = DockStyle.Fill;
            lblBookTitle.Margin = new Padding(0);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Text = "—";
            lblBookTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblBookAuthor
            //
            lblBookAuthor.AutoEllipsis = true;
            lblBookAuthor.Dock = DockStyle.Fill;
            lblBookAuthor.Margin = new Padding(0);
            lblBookAuthor.Name = "lblBookAuthor";
            lblBookAuthor.Text = "—";
            lblBookAuthor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlFactsCard : 3 x (caption, value) pairs in 2 columns
            //
            pnlFactsCard.BackColor = Color.White;
            pnlFactsCard.Controls.Add(tlpFacts);
            pnlFactsCard.Dock = DockStyle.Fill;
            pnlFactsCard.Margin = new Padding(0, 4, 0, 0);
            pnlFactsCard.Name = "pnlFactsCard";
            //
            tlpFacts.ColumnCount = 4;
            tlpFacts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            tlpFacts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFacts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            tlpFacts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFacts.RowCount = 3;
            tlpFacts.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpFacts.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpFacts.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpFacts.Controls.Add(lblYearCap, 0, 0);
            tlpFacts.Controls.Add(lblYear, 1, 0);
            tlpFacts.Controls.Add(lblPagesCap, 2, 0);
            tlpFacts.Controls.Add(lblPages, 3, 0);
            tlpFacts.Controls.Add(lblPublisherCap, 0, 1);
            tlpFacts.Controls.Add(lblPublisher, 1, 1);
            tlpFacts.Controls.Add(lblIsbnCap, 2, 1);
            tlpFacts.Controls.Add(lblIsbn, 3, 1);
            tlpFacts.Controls.Add(lblCallNoCap, 0, 2);
            tlpFacts.Controls.Add(lblCallNo, 1, 2);
            tlpFacts.Controls.Add(lblEditionCap, 2, 2);
            tlpFacts.Controls.Add(lblEdition, 3, 2);
            tlpFacts.Dock = DockStyle.Fill;
            tlpFacts.Name = "tlpFacts";
            tlpFacts.Padding = new Padding(14, 6, 14, 6);
            //
            SetupFactCaption(lblYearCap, "lblYearCap", "Year");
            SetupFactValue(lblYear, "lblYear");
            SetupFactCaption(lblPagesCap, "lblPagesCap", "Pages");
            SetupFactValue(lblPages, "lblPages");
            SetupFactCaption(lblPublisherCap, "lblPublisherCap", "Publisher");
            SetupFactValue(lblPublisher, "lblPublisher");
            SetupFactCaption(lblIsbnCap, "lblIsbnCap", "ISBN");
            SetupFactValue(lblIsbn, "lblIsbn");
            SetupFactCaption(lblCallNoCap, "lblCallNoCap", "Call number");
            SetupFactValue(lblCallNo, "lblCallNo");
            SetupFactCaption(lblEditionCap, "lblEditionCap", "Edition");
            SetupFactValue(lblEdition, "lblEdition");
            //
            // pnlSynopsisCard
            //
            pnlSynopsisCard.BackColor = Color.White;
            pnlSynopsisCard.Controls.Add(tlpSynopsis);
            pnlSynopsisCard.Dock = DockStyle.Fill;
            pnlSynopsisCard.Margin = new Padding(0, 10, 0, 0);
            pnlSynopsisCard.Name = "pnlSynopsisCard";
            //
            tlpSynopsis.ColumnCount = 1;
            tlpSynopsis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSynopsis.RowCount = 2;
            tlpSynopsis.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSynopsis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSynopsis.Controls.Add(lblSynopsisHeading, 0, 0);
            tlpSynopsis.Controls.Add(lblSynopsisBody, 0, 1);
            tlpSynopsis.Dock = DockStyle.Fill;
            tlpSynopsis.Name = "tlpSynopsis";
            tlpSynopsis.Padding = new Padding(14, 8, 14, 8);
            //
            lblSynopsisHeading.AutoSize = true;
            lblSynopsisHeading.Margin = new Padding(0, 0, 0, 2);
            lblSynopsisHeading.Name = "lblSynopsisHeading";
            lblSynopsisHeading.Text = "Synopsis";
            //
            lblSynopsisBody.Dock = DockStyle.Fill;
            lblSynopsisBody.Margin = new Padding(0);
            lblSynopsisBody.Name = "lblSynopsisBody";
            lblSynopsisBody.Text = "—";
            //
            // pnlRulesCard
            //
            pnlRulesCard.BackColor = Color.White;
            pnlRulesCard.Controls.Add(tlpRules);
            pnlRulesCard.Dock = DockStyle.Fill;
            pnlRulesCard.Margin = new Padding(0, 10, 0, 0);
            pnlRulesCard.Name = "pnlRulesCard";
            //
            tlpRules.ColumnCount = 1;
            tlpRules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRules.RowCount = 2;
            tlpRules.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRules.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRules.Controls.Add(lblRulesHeading, 0, 0);
            tlpRules.Controls.Add(lblRulesBody, 0, 1);
            tlpRules.Dock = DockStyle.Fill;
            tlpRules.Name = "tlpRules";
            tlpRules.Padding = new Padding(14, 8, 14, 8);
            //
            lblRulesHeading.AutoSize = true;
            lblRulesHeading.Margin = new Padding(0, 0, 0, 2);
            lblRulesHeading.Name = "lblRulesHeading";
            lblRulesHeading.Text = "Borrow rules";
            //
            lblRulesBody.Dock = DockStyle.Fill;
            lblRulesBody.Margin = new Padding(0);
            lblRulesBody.Name = "lblRulesBody";
            lblRulesBody.Text = "—";
            //
            // pnlQueueCard
            //
            pnlQueueCard.BackColor = Color.White;
            pnlQueueCard.Controls.Add(tlpQueue);
            pnlQueueCard.Dock = DockStyle.Fill;
            pnlQueueCard.Margin = new Padding(0, 10, 0, 0);
            pnlQueueCard.Name = "pnlQueueCard";
            //
            tlpQueue.ColumnCount = 1;
            tlpQueue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpQueue.RowCount = 3;
            tlpQueue.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpQueue.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpQueue.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpQueue.Controls.Add(tlpQueueHeader, 0, 0);
            tlpQueue.Controls.Add(lblQueueNote, 0, 1);
            tlpQueue.Controls.Add(dgvQueue, 0, 2);
            tlpQueue.Dock = DockStyle.Fill;
            tlpQueue.Name = "tlpQueue";
            tlpQueue.Padding = new Padding(14, 8, 14, 10);
            //
            tlpQueueHeader.AutoSize = true;
            tlpQueueHeader.ColumnCount = 2;
            tlpQueueHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpQueueHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpQueueHeader.RowCount = 1;
            tlpQueueHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpQueueHeader.Controls.Add(lblQueueHeading, 0, 0);
            tlpQueueHeader.Controls.Add(lblQueueBadge, 1, 0);
            tlpQueueHeader.Dock = DockStyle.Fill;
            tlpQueueHeader.Margin = new Padding(0, 0, 0, 4);
            tlpQueueHeader.Name = "tlpQueueHeader";
            //
            lblQueueHeading.Anchor = AnchorStyles.Left;
            lblQueueHeading.AutoSize = true;
            lblQueueHeading.Margin = new Padding(0);
            lblQueueHeading.Name = "lblQueueHeading";
            lblQueueHeading.Text = "Queue for this book";
            //
            lblQueueBadge.Anchor = AnchorStyles.Right;
            lblQueueBadge.AutoSize = true;
            lblQueueBadge.BackColor = Color.FromArgb(238, 242, 248);
            lblQueueBadge.Margin = new Padding(0);
            lblQueueBadge.Name = "lblQueueBadge";
            lblQueueBadge.Padding = new Padding(8, 3, 8, 3);
            lblQueueBadge.Text = "0 waiting";
            //
            lblQueueNote.AutoSize = true;
            lblQueueNote.Margin = new Padding(0, 0, 0, 6);
            lblQueueNote.MaximumSize = new Size(640, 0);
            lblQueueNote.Name = "lblQueueNote";
            lblQueueNote.Text = "—";
            //
            // dgvQueue
            //
            dgvQueue.AllowUserToAddRows = false;
            dgvQueue.AllowUserToDeleteRows = false;
            dgvQueue.AllowUserToResizeRows = false;
            dgvQueue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQueue.Columns.AddRange(new DataGridViewColumn[] { colPosition, colBorrower, colJoined, colStatus });
            dgvQueue.Dock = DockStyle.Fill;
            dgvQueue.Margin = new Padding(0);
            dgvQueue.MultiSelect = false;
            dgvQueue.Name = "dgvQueue";
            dgvQueue.ReadOnly = true;
            dgvQueue.RowHeadersVisible = false;
            dgvQueue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQueue.TabIndex = 0;
            //
            colPosition.FillWeight = 10F;
            colPosition.HeaderText = "#";
            colPosition.Name = "colPosition";
            colPosition.ReadOnly = true;
            colPosition.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            colBorrower.FillWeight = 34F;
            colBorrower.HeaderText = "Borrower";
            colBorrower.Name = "colBorrower";
            colBorrower.ReadOnly = true;
            colBorrower.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            colJoined.FillWeight = 28F;
            colJoined.HeaderText = "Joined";
            colJoined.Name = "colJoined";
            colJoined.ReadOnly = true;
            colJoined.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            colStatus.FillWeight = 28F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // flpFooter
            //
            flpFooter.Controls.Add(btnClose);
            flpFooter.Dock = DockStyle.Fill;
            flpFooter.FlowDirection = FlowDirection.RightToLeft;
            flpFooter.Name = "flpFooter";
            //
            // btnClose
            //
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Margin = new Padding(0, 8, 0, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 40);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            //
            // frmBookDetails
            //
            AcceptButton = btnClose;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(248, 246, 241);
            CancelButton = btnClose;
            ClientSize = new Size(1040, 780);
            Controls.Add(tlpForm);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmBookDetails";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Book details";

            tlpForm.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbBookCover).EndInit();
            tlpRight.ResumeLayout(false);
            pnlFactsCard.ResumeLayout(false);
            tlpFacts.ResumeLayout(false);
            pnlSynopsisCard.ResumeLayout(false);
            tlpSynopsis.ResumeLayout(false);
            tlpSynopsis.PerformLayout();
            pnlRulesCard.ResumeLayout(false);
            tlpRules.ResumeLayout(false);
            tlpRules.PerformLayout();
            pnlQueueCard.ResumeLayout(false);
            tlpQueue.ResumeLayout(false);
            tlpQueue.PerformLayout();
            tlpQueueHeader.ResumeLayout(false);
            tlpQueueHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQueue).EndInit();
            flpFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void SetupFactCaption(Label label, string name, string text)
        {
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(0);
            label.Name = name;
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.UseMnemonic = false;
        }

        private static void SetupFactValue(Label label, string name)
        {
            label.AutoEllipsis = true;
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(0);
            label.Name = name;
            label.Text = "—";
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.UseMnemonic = false;
        }

        #endregion

        private TableLayoutPanel tlpForm;
        private TableLayoutPanel tlpBody;
        private TableLayoutPanel tlpLeft;
        private PictureBox pbBookCover;
        private Label lblAvailabilityBanner;
        private Label lblCopiesHint;
        private Button btnLocateBook;
        private TableLayoutPanel tlpRight;
        private Label lblSectionTag;
        private Label lblBookTitle;
        private Label lblBookAuthor;
        private Panel pnlFactsCard;
        private TableLayoutPanel tlpFacts;
        private Label lblYearCap;
        private Label lblYear;
        private Label lblPagesCap;
        private Label lblPages;
        private Label lblPublisherCap;
        private Label lblPublisher;
        private Label lblIsbnCap;
        private Label lblIsbn;
        private Label lblCallNoCap;
        private Label lblCallNo;
        private Label lblEditionCap;
        private Label lblEdition;
        private Panel pnlSynopsisCard;
        private TableLayoutPanel tlpSynopsis;
        private Label lblSynopsisHeading;
        private Label lblSynopsisBody;
        private Panel pnlRulesCard;
        private TableLayoutPanel tlpRules;
        private Label lblRulesHeading;
        private Label lblRulesBody;
        private Panel pnlQueueCard;
        private TableLayoutPanel tlpQueue;
        private TableLayoutPanel tlpQueueHeader;
        private Label lblQueueHeading;
        private Label lblQueueBadge;
        private Label lblQueueNote;
        private DataGridView dgvQueue;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colBorrower;
        private DataGridViewTextBoxColumn colJoined;
        private DataGridViewTextBoxColumn colStatus;
        private FlowLayoutPanel flpFooter;
        private Button btnClose;
    }
}