#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Scan
{
    partial class ucScan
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
            tlpRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblScanTitle = new Label();
            lblSectionKicker = new Label();
            pnlScannerBanner = new Panel();
            tlpBanner = new TableLayoutPanel();
            pbScannerViewport = new PictureBox();
            tlpBannerText = new TableLayoutPanel();
            lblScannerStatus = new Label();
            lblBannerHeadline = new Label();
            lblBannerSub = new Label();
            flpBannerButtons = new FlowLayoutPanel();
            btnToggleCamera = new Button();
            btnTypeIsbn = new Button();
            btnClearScan = new Button();
            pnlManualIsbnBox = new Panel();
            txtManualIsbn = new TextBox();
            tlpBody = new TableLayoutPanel();
            tlpCover = new TableLayoutPanel();
            pbBookCover = new PictureBox();
            lblAvailabilityBanner = new Label();
            lblCopiesHint = new Label();
            btnViewFullDetails = new Button();
            btnLocateFloorMap = new Button();
            tlpDetails = new TableLayoutPanel();
            lblLccTag = new Label();
            lblBookTitle = new Label();
            lblBookAuthor = new Label();
            pnlSynopsisCard = new Panel();
            tlpSynopsis = new TableLayoutPanel();
            lblSynopsisHeading = new Label();
            lblSynopsisBody = new Label();
            pnlBorrowRequestCard = new Panel();
            tlpBorrow = new TableLayoutPanel();
            tlpBorrowHeader = new TableLayoutPanel();
            lblBorrowCardHeading = new Label();
            lblBorrowBadge = new Label();
            lblStudentNoCaption = new Label();
            txtStudentNo = new TextBox();
            lblLastNameCaption = new Label();
            txtLastName = new TextBox();
            lblFirstNameCaption = new Label();
            txtFirstName = new TextBox();
            btnSubmitBorrowRequest = new Button();
            lblBorrowRulesSummary = new Label();
            flpSteps = new FlowLayoutPanel();
            lblStepSubmitted = new Label();
            lblStepPendingAdmin = new Label();
            lblStepApproved = new Label();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlScannerBanner.SuspendLayout();
            tlpBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbScannerViewport).BeginInit();
            tlpBannerText.SuspendLayout();
            flpBannerButtons.SuspendLayout();
            pnlManualIsbnBox.SuspendLayout();
            tlpBody.SuspendLayout();
            tlpCover.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbBookCover).BeginInit();
            tlpDetails.SuspendLayout();
            pnlSynopsisCard.SuspendLayout();
            tlpSynopsis.SuspendLayout();
            pnlBorrowRequestCard.SuspendLayout();
            tlpBorrow.SuspendLayout();
            tlpBorrowHeader.SuspendLayout();
            flpSteps.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlHeader, 0, 0);
            tlpRoot.Controls.Add(pnlScannerBanner, 0, 1);
            tlpRoot.Controls.Add(tlpBody, 0, 2);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(28, 14, 28, 16);
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1476, 900);
            tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblScanTitle);
            pnlHeader.Controls.Add(lblSectionKicker);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(31, 17);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1414, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblScanTitle
            // 
            lblScanTitle.AutoSize = true;
            lblScanTitle.Location = new Point(0, 20);
            lblScanTitle.Name = "lblScanTitle";
            lblScanTitle.Size = new Size(60, 15);
            lblScanTitle.TabIndex = 0;
            lblScanTitle.Text = "Scan ISBN";
            // 
            // lblSectionKicker
            // 
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Location = new Point(2, 0);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.Size = new Size(74, 15);
            lblSectionKicker.TabIndex = 1;
            lblSectionKicker.Text = "Book lookup";
            // 
            // pnlScannerBanner
            // 
            pnlScannerBanner.BackColor = Color.FromArgb(15, 33, 71);
            pnlScannerBanner.Controls.Add(tlpBanner);
            pnlScannerBanner.Dock = DockStyle.Fill;
            pnlScannerBanner.Location = new Point(31, 93);
            pnlScannerBanner.Name = "pnlScannerBanner";
            pnlScannerBanner.Padding = new Padding(16, 14, 16, 14);
            pnlScannerBanner.Size = new Size(1414, 158);
            pnlScannerBanner.TabIndex = 1;
            // 
            // tlpBanner
            // 
            tlpBanner.ColumnCount = 2;
            tlpBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBanner.Controls.Add(pbScannerViewport, 0, 0);
            tlpBanner.Controls.Add(tlpBannerText, 1, 0);
            tlpBanner.Dock = DockStyle.Fill;
            tlpBanner.Location = new Point(16, 14);
            tlpBanner.Name = "tlpBanner";
            tlpBanner.RowCount = 1;
            tlpBanner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBanner.Size = new Size(1382, 130);
            tlpBanner.TabIndex = 0;
            // 
            // pbScannerViewport
            // 
            pbScannerViewport.BackColor = Color.FromArgb(10, 18, 40);
            pbScannerViewport.Dock = DockStyle.Fill;
            pbScannerViewport.Location = new Point(0, 0);
            pbScannerViewport.Margin = new Padding(0, 0, 18, 0);
            pbScannerViewport.Name = "pbScannerViewport";
            pbScannerViewport.Size = new Size(202, 130);
            pbScannerViewport.SizeMode = PictureBoxSizeMode.Zoom;
            pbScannerViewport.TabIndex = 0;
            pbScannerViewport.TabStop = false;
            // 
            // tlpBannerText
            // 
            tlpBannerText.ColumnCount = 1;
            tlpBannerText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBannerText.Controls.Add(lblScannerStatus, 0, 0);
            tlpBannerText.Controls.Add(lblBannerHeadline, 0, 1);
            tlpBannerText.Controls.Add(lblBannerSub, 0, 2);
            tlpBannerText.Controls.Add(flpBannerButtons, 0, 3);
            tlpBannerText.Dock = DockStyle.Fill;
            tlpBannerText.Location = new Point(223, 3);
            tlpBannerText.Name = "tlpBannerText";
            tlpBannerText.RowCount = 4;
            tlpBannerText.RowStyles.Add(new RowStyle());
            tlpBannerText.RowStyles.Add(new RowStyle());
            tlpBannerText.RowStyles.Add(new RowStyle());
            tlpBannerText.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBannerText.Size = new Size(1156, 124);
            tlpBannerText.TabIndex = 1;
            // 
            // lblScannerStatus
            // 
            lblScannerStatus.AutoSize = true;
            lblScannerStatus.Location = new Point(0, 0);
            lblScannerStatus.Margin = new Padding(0);
            lblScannerStatus.Name = "lblScannerStatus";
            lblScannerStatus.Size = new Size(112, 15);
            lblScannerStatus.TabIndex = 0;
            lblScannerStatus.Text = "●  SCANNER READY";
            // 
            // lblBannerHeadline
            // 
            lblBannerHeadline.AutoSize = true;
            lblBannerHeadline.ForeColor = Color.White;
            lblBannerHeadline.Location = new Point(0, 17);
            lblBannerHeadline.Margin = new Padding(0, 2, 0, 0);
            lblBannerHeadline.Name = "lblBannerHeadline";
            lblBannerHeadline.Size = new Size(209, 15);
            lblBannerHeadline.TabIndex = 1;
            lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";
            // 
            // lblBannerSub
            // 
            lblBannerSub.AutoSize = true;
            lblBannerSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblBannerSub.Location = new Point(0, 34);
            lblBannerSub.Margin = new Padding(0, 2, 0, 0);
            lblBannerSub.Name = "lblBannerSub";
            lblBannerSub.Size = new Size(188, 15);
            lblBannerSub.TabIndex = 2;
            lblBannerSub.Text = "The book's details show up below.";
            // 
            // flpBannerButtons
            // 
            flpBannerButtons.Controls.Add(btnToggleCamera);
            flpBannerButtons.Controls.Add(btnTypeIsbn);
            flpBannerButtons.Controls.Add(btnClearScan);
            flpBannerButtons.Controls.Add(pnlManualIsbnBox);
            flpBannerButtons.Dock = DockStyle.Fill;
            flpBannerButtons.Location = new Point(0, 57);
            flpBannerButtons.Margin = new Padding(0, 8, 0, 0);
            flpBannerButtons.Name = "flpBannerButtons";
            flpBannerButtons.Size = new Size(1156, 67);
            flpBannerButtons.TabIndex = 3;
            flpBannerButtons.WrapContents = false;
            // 
            // btnToggleCamera
            // 
            btnToggleCamera.BackColor = Color.FromArgb(15, 33, 71);
            btnToggleCamera.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnToggleCamera.FlatStyle = FlatStyle.Flat;
            btnToggleCamera.ForeColor = Color.White;
            btnToggleCamera.Location = new Point(0, 0);
            btnToggleCamera.Margin = new Padding(0, 0, 10, 0);
            btnToggleCamera.Name = "btnToggleCamera";
            btnToggleCamera.Size = new Size(120, 38);
            btnToggleCamera.TabIndex = 0;
            btnToggleCamera.Text = "Turn off";
            btnToggleCamera.UseVisualStyleBackColor = false;
            btnToggleCamera.Click += btnToggleCamera_Click;
            // 
            // btnTypeIsbn
            // 
            btnTypeIsbn.BackColor = Color.FromArgb(15, 33, 71);
            btnTypeIsbn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnTypeIsbn.FlatStyle = FlatStyle.Flat;
            btnTypeIsbn.ForeColor = Color.White;
            btnTypeIsbn.Location = new Point(130, 0);
            btnTypeIsbn.Margin = new Padding(0, 0, 10, 0);
            btnTypeIsbn.Name = "btnTypeIsbn";
            btnTypeIsbn.Size = new Size(170, 38);
            btnTypeIsbn.TabIndex = 1;
            btnTypeIsbn.Text = "Type ISBN instead";
            btnTypeIsbn.UseVisualStyleBackColor = false;
            btnTypeIsbn.Click += btnTypeIsbn_Click;
            // 
            // btnClearScan
            // 
            btnClearScan.BackColor = Color.FromArgb(15, 33, 71);
            btnClearScan.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnClearScan.FlatStyle = FlatStyle.Flat;
            btnClearScan.ForeColor = Color.White;
            btnClearScan.Location = new Point(310, 0);
            btnClearScan.Margin = new Padding(0, 0, 10, 0);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(90, 38);
            btnClearScan.TabIndex = 2;
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = false;
            btnClearScan.Click += btnClearScan_Click;
            // 
            // pnlManualIsbnBox
            // 
            pnlManualIsbnBox.BackColor = Color.White;
            pnlManualIsbnBox.Controls.Add(txtManualIsbn);
            pnlManualIsbnBox.Location = new Point(410, 0);
            pnlManualIsbnBox.Margin = new Padding(0);
            pnlManualIsbnBox.Name = "pnlManualIsbnBox";
            pnlManualIsbnBox.Padding = new Padding(10, 9, 10, 4);
            pnlManualIsbnBox.Size = new Size(300, 38);
            pnlManualIsbnBox.TabIndex = 3;
            pnlManualIsbnBox.Visible = false;
            // 
            // txtManualIsbn
            // 
            txtManualIsbn.BackColor = Color.White;
            txtManualIsbn.BorderStyle = BorderStyle.None;
            txtManualIsbn.Dock = DockStyle.Fill;
            txtManualIsbn.Location = new Point(10, 9);
            txtManualIsbn.Name = "txtManualIsbn";
            txtManualIsbn.PlaceholderText = "Enter 10 or 13-digit ISBN";
            txtManualIsbn.Size = new Size(280, 16);
            txtManualIsbn.TabIndex = 0;
            txtManualIsbn.KeyDown += txtManualIsbn_KeyDown;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 3;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            tlpBody.Controls.Add(tlpCover, 0, 0);
            tlpBody.Controls.Add(tlpDetails, 1, 0);
            tlpBody.Controls.Add(pnlBorrowRequestCard, 2, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(31, 257);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(0, 14, 0, 0);
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Size = new Size(1414, 624);
            tlpBody.TabIndex = 2;
            // 
            // tlpCover
            // 
            tlpCover.ColumnCount = 1;
            tlpCover.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCover.Controls.Add(pbBookCover, 0, 0);
            tlpCover.Controls.Add(lblAvailabilityBanner, 0, 1);
            tlpCover.Controls.Add(lblCopiesHint, 0, 2);
            tlpCover.Controls.Add(btnViewFullDetails, 0, 3);
            tlpCover.Controls.Add(btnLocateFloorMap, 0, 4);
            tlpCover.Dock = DockStyle.Fill;
            tlpCover.Location = new Point(0, 14);
            tlpCover.Margin = new Padding(0, 0, 18, 0);
            tlpCover.Name = "tlpCover";
            tlpCover.RowCount = 6;
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCover.Size = new Size(202, 610);
            tlpCover.TabIndex = 0;
            // 
            // pbBookCover
            // 
            pbBookCover.BackColor = Color.FromArgb(36, 72, 152);
            pbBookCover.Dock = DockStyle.Fill;
            pbBookCover.Location = new Point(0, 0);
            pbBookCover.Margin = new Padding(0);
            pbBookCover.Name = "pbBookCover";
            pbBookCover.Size = new Size(202, 300);
            pbBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            pbBookCover.TabIndex = 0;
            pbBookCover.TabStop = false;
            pbBookCover.Paint += PbBookCover_Paint;
            // 
            // lblAvailabilityBanner
            // 
            lblAvailabilityBanner.BackColor = Color.FromArgb(238, 242, 248);
            lblAvailabilityBanner.Dock = DockStyle.Fill;
            lblAvailabilityBanner.Location = new Point(0, 308);
            lblAvailabilityBanner.Margin = new Padding(0, 8, 0, 0);
            lblAvailabilityBanner.Name = "lblAvailabilityBanner";
            lblAvailabilityBanner.Size = new Size(202, 32);
            lblAvailabilityBanner.TabIndex = 1;
            lblAvailabilityBanner.Text = "Idle";
            lblAvailabilityBanner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCopiesHint
            // 
            lblCopiesHint.AutoEllipsis = true;
            lblCopiesHint.Dock = DockStyle.Fill;
            lblCopiesHint.Location = new Point(0, 340);
            lblCopiesHint.Margin = new Padding(0);
            lblCopiesHint.Name = "lblCopiesHint";
            lblCopiesHint.Size = new Size(202, 32);
            lblCopiesHint.TabIndex = 2;
            lblCopiesHint.Text = "No book selected";
            lblCopiesHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnViewFullDetails
            // 
            btnViewFullDetails.BackColor = Color.FromArgb(15, 33, 71);
            btnViewFullDetails.Dock = DockStyle.Fill;
            btnViewFullDetails.FlatStyle = FlatStyle.Flat;
            btnViewFullDetails.ForeColor = Color.White;
            btnViewFullDetails.Location = new Point(0, 376);
            btnViewFullDetails.Margin = new Padding(0, 4, 0, 0);
            btnViewFullDetails.Name = "btnViewFullDetails";
            btnViewFullDetails.Size = new Size(202, 42);
            btnViewFullDetails.TabIndex = 3;
            btnViewFullDetails.Text = "View full details";
            btnViewFullDetails.UseVisualStyleBackColor = false;
            btnViewFullDetails.Click += btnViewFullDetails_Click;
            // 
            // btnLocateFloorMap
            // 
            btnLocateFloorMap.Dock = DockStyle.Fill;
            btnLocateFloorMap.FlatStyle = FlatStyle.Flat;
            btnLocateFloorMap.Location = new Point(0, 422);
            btnLocateFloorMap.Margin = new Padding(0, 4, 0, 0);
            btnLocateFloorMap.Name = "btnLocateFloorMap";
            btnLocateFloorMap.Size = new Size(202, 42);
            btnLocateFloorMap.TabIndex = 4;
            btnLocateFloorMap.Text = "Locate this book";
            btnLocateFloorMap.UseVisualStyleBackColor = false;
            btnLocateFloorMap.Click += OpenFloorMap_Click;
            // 
            // tlpDetails
            // 
            tlpDetails.ColumnCount = 1;
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetails.Controls.Add(lblLccTag, 0, 0);
            tlpDetails.Controls.Add(lblBookTitle, 0, 1);
            tlpDetails.Controls.Add(lblBookAuthor, 0, 2);
            tlpDetails.Controls.Add(pnlSynopsisCard, 0, 3);
            tlpDetails.Dock = DockStyle.Fill;
            tlpDetails.Location = new Point(220, 14);
            tlpDetails.Margin = new Padding(0, 0, 18, 0);
            tlpDetails.Name = "tlpDetails";
            tlpDetails.RowCount = 5;
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDetails.Size = new Size(796, 610);
            tlpDetails.TabIndex = 1;
            // 
            // lblLccTag
            // 
            lblLccTag.AutoEllipsis = true;
            lblLccTag.Dock = DockStyle.Fill;
            lblLccTag.Location = new Point(0, 0);
            lblLccTag.Margin = new Padding(0);
            lblLccTag.Name = "lblLccTag";
            lblLccTag.Size = new Size(796, 26);
            lblLccTag.TabIndex = 0;
            lblLccTag.Text = "SECTION";
            lblLccTag.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoEllipsis = true;
            lblBookTitle.Dock = DockStyle.Fill;
            lblBookTitle.Location = new Point(0, 26);
            lblBookTitle.Margin = new Padding(0);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(796, 50);
            lblBookTitle.TabIndex = 1;
            lblBookTitle.Text = "—";
            lblBookTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBookAuthor
            // 
            lblBookAuthor.AutoEllipsis = true;
            lblBookAuthor.Dock = DockStyle.Fill;
            lblBookAuthor.Location = new Point(0, 76);
            lblBookAuthor.Margin = new Padding(0);
            lblBookAuthor.Name = "lblBookAuthor";
            lblBookAuthor.Size = new Size(796, 36);
            lblBookAuthor.TabIndex = 2;
            lblBookAuthor.Text = "—";
            lblBookAuthor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSynopsisCard
            // 
            pnlSynopsisCard.BackColor = Color.White;
            pnlSynopsisCard.Controls.Add(tlpSynopsis);
            pnlSynopsisCard.Dock = DockStyle.Fill;
            pnlSynopsisCard.Location = new Point(0, 122);
            pnlSynopsisCard.Margin = new Padding(0, 10, 0, 0);
            pnlSynopsisCard.Name = "pnlSynopsisCard";
            pnlSynopsisCard.Size = new Size(796, 160);
            pnlSynopsisCard.TabIndex = 3;
            // 
            // tlpSynopsis
            // 
            tlpSynopsis.ColumnCount = 1;
            tlpSynopsis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSynopsis.Controls.Add(lblSynopsisHeading, 0, 0);
            tlpSynopsis.Controls.Add(lblSynopsisBody, 0, 1);
            tlpSynopsis.Dock = DockStyle.Fill;
            tlpSynopsis.Location = new Point(0, 0);
            tlpSynopsis.Name = "tlpSynopsis";
            tlpSynopsis.Padding = new Padding(16, 10, 16, 10);
            tlpSynopsis.RowCount = 2;
            tlpSynopsis.RowStyles.Add(new RowStyle());
            tlpSynopsis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSynopsis.Size = new Size(796, 160);
            tlpSynopsis.TabIndex = 0;
            // 
            // lblSynopsisHeading
            // 
            lblSynopsisHeading.AutoSize = true;
            lblSynopsisHeading.Location = new Point(16, 10);
            lblSynopsisHeading.Margin = new Padding(0, 0, 0, 4);
            lblSynopsisHeading.Name = "lblSynopsisHeading";
            lblSynopsisHeading.Size = new Size(53, 15);
            lblSynopsisHeading.TabIndex = 0;
            lblSynopsisHeading.Text = "Synopsis";
            // 
            // lblSynopsisBody
            // 
            lblSynopsisBody.Dock = DockStyle.Fill;
            lblSynopsisBody.Location = new Point(16, 29);
            lblSynopsisBody.Margin = new Padding(0);
            lblSynopsisBody.Name = "lblSynopsisBody";
            lblSynopsisBody.Size = new Size(764, 121);
            lblSynopsisBody.TabIndex = 1;
            lblSynopsisBody.Text = "Scan an ISBN barcode or type an ISBN to see the book's details.";
            // 
            // pnlBorrowRequestCard
            // 
            pnlBorrowRequestCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBorrowRequestCard.AutoSize = true;
            pnlBorrowRequestCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBorrowRequestCard.BackColor = Color.White;
            pnlBorrowRequestCard.Controls.Add(tlpBorrow);
            pnlBorrowRequestCard.Location = new Point(1034, 14);
            pnlBorrowRequestCard.Margin = new Padding(0);
            pnlBorrowRequestCard.Name = "pnlBorrowRequestCard";
            pnlBorrowRequestCard.Padding = new Padding(16);
            pnlBorrowRequestCard.Size = new Size(380, 387);
            pnlBorrowRequestCard.TabIndex = 2;
            // 
            // tlpBorrow
            // 
            tlpBorrow.AutoSize = true;
            tlpBorrow.ColumnCount = 1;
            tlpBorrow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBorrow.Controls.Add(tlpBorrowHeader, 0, 0);
            tlpBorrow.Controls.Add(lblStudentNoCaption, 0, 1);
            tlpBorrow.Controls.Add(txtStudentNo, 0, 2);
            tlpBorrow.Controls.Add(lblLastNameCaption, 0, 3);
            tlpBorrow.Controls.Add(txtLastName, 0, 4);
            tlpBorrow.Controls.Add(lblFirstNameCaption, 0, 5);
            tlpBorrow.Controls.Add(txtFirstName, 0, 6);
            tlpBorrow.Controls.Add(btnSubmitBorrowRequest, 0, 7);
            tlpBorrow.Controls.Add(lblBorrowRulesSummary, 0, 8);
            tlpBorrow.Controls.Add(flpSteps, 0, 9);
            tlpBorrow.Dock = DockStyle.Top;
            tlpBorrow.Location = new Point(16, 16);
            tlpBorrow.Name = "tlpBorrow";
            tlpBorrow.RowCount = 10;
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.RowStyles.Add(new RowStyle());
            tlpBorrow.Size = new Size(348, 355);
            tlpBorrow.TabIndex = 0;
            // 
            // tlpBorrowHeader
            // 
            tlpBorrowHeader.AutoSize = true;
            tlpBorrowHeader.ColumnCount = 1;
            tlpBorrowHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBorrowHeader.Controls.Add(lblBorrowCardHeading, 0, 0);
            tlpBorrowHeader.Controls.Add(lblBorrowBadge, 0, 1);
            tlpBorrowHeader.Dock = DockStyle.Fill;
            tlpBorrowHeader.Location = new Point(0, 0);
            tlpBorrowHeader.Margin = new Padding(0, 0, 0, 10);
            tlpBorrowHeader.Name = "tlpBorrowHeader";
            tlpBorrowHeader.RowCount = 2;
            tlpBorrowHeader.RowStyles.Add(new RowStyle());
            tlpBorrowHeader.RowStyles.Add(new RowStyle());
            tlpBorrowHeader.Size = new Size(348, 42);
            tlpBorrowHeader.TabIndex = 0;
            // 
            // lblBorrowCardHeading
            // 
            lblBorrowCardHeading.Anchor = AnchorStyles.Left;
            lblBorrowCardHeading.AutoSize = true;
            lblBorrowCardHeading.Location = new Point(0, 0);
            lblBorrowCardHeading.Margin = new Padding(0);
            lblBorrowCardHeading.Name = "lblBorrowCardHeading";
            lblBorrowCardHeading.Size = new Size(97, 15);
            lblBorrowCardHeading.TabIndex = 0;
            lblBorrowCardHeading.Text = "Borrow this book";
            // 
            // lblBorrowBadge
            // 
            lblBorrowBadge.Anchor = AnchorStyles.Left;
            lblBorrowBadge.AutoSize = true;
            lblBorrowBadge.BackColor = Color.FromArgb(242, 183, 5);
            lblBorrowBadge.Location = new Point(0, 21);
            lblBorrowBadge.Margin = new Padding(0, 6, 0, 0);
            lblBorrowBadge.Name = "lblBorrowBadge";
            lblBorrowBadge.Padding = new Padding(8, 3, 8, 3);
            lblBorrowBadge.Size = new Size(105, 21);
            lblBorrowBadge.TabIndex = 1;
            lblBorrowBadge.Text = "Needs approval";
            // 
            // lblStudentNoCaption
            // 
            lblStudentNoCaption.AutoSize = true;
            lblStudentNoCaption.Location = new Point(0, 64);
            lblStudentNoCaption.Margin = new Padding(0, 12, 0, 2);
            lblStudentNoCaption.Name = "lblStudentNoCaption";
            lblStudentNoCaption.Size = new Size(82, 15);
            lblStudentNoCaption.TabIndex = 1;
            lblStudentNoCaption.Text = "STUDENT NO.";
            // 
            // txtStudentNo
            // 
            txtStudentNo.BorderStyle = BorderStyle.FixedSingle;
            txtStudentNo.Dock = DockStyle.Fill;
            txtStudentNo.Location = new Point(0, 81);
            txtStudentNo.Margin = new Padding(0);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.PlaceholderText = "e.g., 02000123456";
            txtStudentNo.Size = new Size(348, 23);
            txtStudentNo.TabIndex = 2;
            // 
            // lblLastNameCaption
            // 
            lblLastNameCaption.AutoSize = true;
            lblLastNameCaption.Location = new Point(0, 116);
            lblLastNameCaption.Margin = new Padding(0, 12, 0, 2);
            lblLastNameCaption.Name = "lblLastNameCaption";
            lblLastNameCaption.Size = new Size(71, 15);
            lblLastNameCaption.TabIndex = 3;
            lblLastNameCaption.Text = "LAST NAME";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Dock = DockStyle.Fill;
            txtLastName.Location = new Point(0, 133);
            txtLastName.Margin = new Padding(0);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Enter last name";
            txtLastName.Size = new Size(348, 23);
            txtLastName.TabIndex = 4;
            // 
            // lblFirstNameCaption
            // 
            lblFirstNameCaption.AutoSize = true;
            lblFirstNameCaption.Location = new Point(0, 168);
            lblFirstNameCaption.Margin = new Padding(0, 12, 0, 2);
            lblFirstNameCaption.Name = "lblFirstNameCaption";
            lblFirstNameCaption.Size = new Size(73, 15);
            lblFirstNameCaption.TabIndex = 5;
            lblFirstNameCaption.Text = "FIRST NAME";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Dock = DockStyle.Fill;
            txtFirstName.Location = new Point(0, 185);
            txtFirstName.Margin = new Padding(0);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "Enter first name";
            txtFirstName.Size = new Size(348, 23);
            txtFirstName.TabIndex = 6;
            // 
            // btnSubmitBorrowRequest
            // 
            btnSubmitBorrowRequest.BackColor = Color.FromArgb(242, 183, 5);
            btnSubmitBorrowRequest.Dock = DockStyle.Fill;
            btnSubmitBorrowRequest.FlatStyle = FlatStyle.Flat;
            btnSubmitBorrowRequest.Location = new Point(0, 224);
            btnSubmitBorrowRequest.Margin = new Padding(0, 16, 0, 0);
            btnSubmitBorrowRequest.MinimumSize = new Size(0, 46);
            btnSubmitBorrowRequest.Name = "btnSubmitBorrowRequest";
            btnSubmitBorrowRequest.Size = new Size(348, 46);
            btnSubmitBorrowRequest.TabIndex = 7;
            btnSubmitBorrowRequest.Text = "Borrow this book";
            btnSubmitBorrowRequest.UseVisualStyleBackColor = false;
            btnSubmitBorrowRequest.Click += btnSubmitBorrowRequest_Click;
            // 
            // lblBorrowRulesSummary
            // 
            lblBorrowRulesSummary.AutoSize = true;
            lblBorrowRulesSummary.Location = new Point(0, 282);
            lblBorrowRulesSummary.Margin = new Padding(0, 12, 0, 0);
            lblBorrowRulesSummary.MaximumSize = new Size(330, 0);
            lblBorrowRulesSummary.Name = "lblBorrowRulesSummary";
            lblBorrowRulesSummary.Size = new Size(325, 30);
            lblBorrowRulesSummary.TabIndex = 8;
            lblBorrowRulesSummary.Text = "Circulation books are lent for 5 days. Teacher accounts have no time limit.";
            // 
            // flpSteps
            // 
            flpSteps.AutoSize = true;
            flpSteps.Controls.Add(lblStepSubmitted);
            flpSteps.Controls.Add(lblStepPendingAdmin);
            flpSteps.Controls.Add(lblStepApproved);
            flpSteps.Dock = DockStyle.Fill;
            flpSteps.Location = new Point(0, 324);
            flpSteps.Margin = new Padding(0, 12, 0, 0);
            flpSteps.Name = "flpSteps";
            flpSteps.Size = new Size(348, 31);
            flpSteps.TabIndex = 9;
            // 
            // lblStepSubmitted
            // 
            lblStepSubmitted.AutoSize = true;
            lblStepSubmitted.BackColor = Color.FromArgb(238, 242, 248);
            lblStepSubmitted.Location = new Point(0, 0);
            lblStepSubmitted.Margin = new Padding(0, 0, 6, 6);
            lblStepSubmitted.Name = "lblStepSubmitted";
            lblStepSubmitted.Padding = new Padding(8, 5, 8, 5);
            lblStepSubmitted.Size = new Size(109, 25);
            lblStepSubmitted.TabIndex = 0;
            lblStepSubmitted.Text = "1 · Queue joined";
            lblStepSubmitted.UseMnemonic = false;
            // 
            // lblStepPendingAdmin
            // 
            lblStepPendingAdmin.AutoSize = true;
            lblStepPendingAdmin.BackColor = Color.FromArgb(238, 242, 248);
            lblStepPendingAdmin.Location = new Point(115, 0);
            lblStepPendingAdmin.Margin = new Padding(0, 0, 6, 6);
            lblStepPendingAdmin.Name = "lblStepPendingAdmin";
            lblStepPendingAdmin.Padding = new Padding(8, 5, 8, 5);
            lblStepPendingAdmin.Size = new Size(127, 25);
            lblStepPendingAdmin.TabIndex = 1;
            lblStepPendingAdmin.Text = "2 · Ready for pickup";
            lblStepPendingAdmin.UseMnemonic = false;
            // 
            // lblStepApproved
            // 
            lblStepApproved.AutoSize = true;
            lblStepApproved.BackColor = Color.FromArgb(238, 242, 248);
            lblStepApproved.Location = new Point(248, 0);
            lblStepApproved.Margin = new Padding(0, 0, 6, 6);
            lblStepApproved.Name = "lblStepApproved";
            lblStepApproved.Padding = new Padding(8, 5, 8, 5);
            lblStepApproved.Size = new Size(88, 25);
            lblStepApproved.TabIndex = 2;
            lblStepApproved.Text = "3 · Collected";
            lblStepApproved.UseMnemonic = false;
            // 
            // ucScan
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(248, 246, 241);
            Controls.Add(tlpRoot);
            ForeColor = Color.FromArgb(15, 33, 71);
            Name = "ucScan";
            Size = new Size(1476, 900);
            Load += ucScan_Load;
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlScannerBanner.ResumeLayout(false);
            tlpBanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbScannerViewport).EndInit();
            tlpBannerText.ResumeLayout(false);
            tlpBannerText.PerformLayout();
            flpBannerButtons.ResumeLayout(false);
            pnlManualIsbnBox.ResumeLayout(false);
            pnlManualIsbnBox.PerformLayout();
            tlpBody.ResumeLayout(false);
            tlpBody.PerformLayout();
            tlpCover.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbBookCover).EndInit();
            tlpDetails.ResumeLayout(false);
            pnlSynopsisCard.ResumeLayout(false);
            tlpSynopsis.ResumeLayout(false);
            tlpSynopsis.PerformLayout();
            pnlBorrowRequestCard.ResumeLayout(false);
            pnlBorrowRequestCard.PerformLayout();
            tlpBorrow.ResumeLayout(false);
            tlpBorrow.PerformLayout();
            tlpBorrowHeader.ResumeLayout(false);
            tlpBorrowHeader.PerformLayout();
            flpSteps.ResumeLayout(false);
            flpSteps.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private Label lblSectionKicker;
        private Label lblScanTitle;
        private Panel pnlScannerBanner;
        private TableLayoutPanel tlpBanner;
        private PictureBox pbScannerViewport;
        private TableLayoutPanel tlpBannerText;
        private Label lblScannerStatus;
        private Label lblBannerHeadline;
        private Label lblBannerSub;
        private FlowLayoutPanel flpBannerButtons;
        private Button btnToggleCamera;
        private Button btnTypeIsbn;
        private Button btnClearScan;
        private Panel pnlManualIsbnBox;
        private TextBox txtManualIsbn;
        private TableLayoutPanel tlpBody;
        private TableLayoutPanel tlpCover;
        private PictureBox pbBookCover;
        private Label lblAvailabilityBanner;
        private Label lblCopiesHint;
        private Button btnViewFullDetails;
        private Button btnLocateFloorMap;
        private TableLayoutPanel tlpDetails;
        private Label lblLccTag;
        private Label lblBookTitle;
        private Label lblBookAuthor;
        private Panel pnlSynopsisCard;
        private TableLayoutPanel tlpSynopsis;
        private Label lblSynopsisHeading;
        private Label lblSynopsisBody;
        private Panel pnlBorrowRequestCard;
        private TableLayoutPanel tlpBorrow;
        private TableLayoutPanel tlpBorrowHeader;
        private Label lblBorrowCardHeading;
        private Label lblBorrowBadge;
        private Label lblStudentNoCaption;
        private TextBox txtStudentNo;
        private Label lblLastNameCaption;
        private TextBox txtLastName;
        private Label lblFirstNameCaption;
        private TextBox txtFirstName;
        private Button btnSubmitBorrowRequest;
        private Label lblBorrowRulesSummary;
        private FlowLayoutPanel flpSteps;
        private Label lblStepSubmitted;
        private Label lblStepPendingAdmin;
        private Label lblStepApproved;
    }
}