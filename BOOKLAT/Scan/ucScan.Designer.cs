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
            lblSectionKicker = new Label();
            lblScanTitle = new Label();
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
            // tlpRoot : header | scanner banner | body
            //
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlHeader, 0, 0);
            tlpRoot.Controls.Add(pnlScannerBanner, 0, 1);
            tlpRoot.Controls.Add(tlpBody, 0, 2);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(28, 14, 28, 16);
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblScanTitle);
            pnlHeader.Controls.Add(lblSectionKicker);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Name = "pnlHeader";
            //
            // lblSectionKicker
            //
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Location = new Point(2, 0);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.Text = "Book lookup";
            //
            // lblScanTitle
            //
            lblScanTitle.AutoSize = true;
            lblScanTitle.Location = new Point(0, 20);
            lblScanTitle.Name = "lblScanTitle";
            lblScanTitle.Text = "Scan ISBN";
            //
            // pnlScannerBanner
            //
            pnlScannerBanner.BackColor = Color.FromArgb(15, 33, 71);
            pnlScannerBanner.Controls.Add(tlpBanner);
            pnlScannerBanner.Dock = DockStyle.Fill;
            pnlScannerBanner.Name = "pnlScannerBanner";
            pnlScannerBanner.Padding = new Padding(16, 14, 16, 14);
            //
            // tlpBanner : camera | text
            //
            tlpBanner.ColumnCount = 2;
            tlpBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBanner.RowCount = 1;
            tlpBanner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBanner.Controls.Add(pbScannerViewport, 0, 0);
            tlpBanner.Controls.Add(tlpBannerText, 1, 0);
            tlpBanner.Dock = DockStyle.Fill;
            tlpBanner.Name = "tlpBanner";
            //
            // pbScannerViewport
            //
            pbScannerViewport.BackColor = Color.FromArgb(10, 18, 40);
            pbScannerViewport.Dock = DockStyle.Fill;
            pbScannerViewport.Margin = new Padding(0, 0, 18, 0);
            pbScannerViewport.Name = "pbScannerViewport";
            pbScannerViewport.SizeMode = PictureBoxSizeMode.Zoom;
            pbScannerViewport.TabStop = false;
            //
            // tlpBannerText : status / headline / sub / buttons
            //
            tlpBannerText.ColumnCount = 1;
            tlpBannerText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBannerText.RowCount = 4;
            tlpBannerText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBannerText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBannerText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBannerText.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBannerText.Controls.Add(lblScannerStatus, 0, 0);
            tlpBannerText.Controls.Add(lblBannerHeadline, 0, 1);
            tlpBannerText.Controls.Add(lblBannerSub, 0, 2);
            tlpBannerText.Controls.Add(flpBannerButtons, 0, 3);
            tlpBannerText.Dock = DockStyle.Fill;
            tlpBannerText.Name = "tlpBannerText";
            //
            // lblScannerStatus
            //
            lblScannerStatus.AutoSize = true;
            lblScannerStatus.Margin = new Padding(0);
            lblScannerStatus.Name = "lblScannerStatus";
            lblScannerStatus.Text = "●  SCANNER READY";
            //
            // lblBannerHeadline  (also shows the scanned ISBN, the only place it appears)
            //
            lblBannerHeadline.AutoSize = true;
            lblBannerHeadline.ForeColor = Color.White;
            lblBannerHeadline.Margin = new Padding(0, 2, 0, 0);
            lblBannerHeadline.Name = "lblBannerHeadline";
            lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";
            //
            // lblBannerSub
            //
            lblBannerSub.AutoSize = true;
            lblBannerSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblBannerSub.Margin = new Padding(0, 2, 0, 0);
            lblBannerSub.Name = "lblBannerSub";
            lblBannerSub.Text = "The book's details show up below.";
            //
            // flpBannerButtons
            //
            flpBannerButtons.Controls.Add(btnToggleCamera);
            flpBannerButtons.Controls.Add(btnTypeIsbn);
            flpBannerButtons.Controls.Add(btnClearScan);
            flpBannerButtons.Controls.Add(pnlManualIsbnBox);
            flpBannerButtons.Dock = DockStyle.Fill;
            flpBannerButtons.Margin = new Padding(0, 8, 0, 0);
            flpBannerButtons.Name = "flpBannerButtons";
            flpBannerButtons.WrapContents = false;
            //
            // btnToggleCamera
            //
            btnToggleCamera.BackColor = Color.FromArgb(15, 33, 71);
            btnToggleCamera.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnToggleCamera.FlatStyle = FlatStyle.Flat;
            btnToggleCamera.ForeColor = Color.White;
            btnToggleCamera.Margin = new Padding(0, 0, 10, 0);
            btnToggleCamera.Name = "btnToggleCamera";
            btnToggleCamera.Size = new Size(120, 38);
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
            btnTypeIsbn.Margin = new Padding(0, 0, 10, 0);
            btnTypeIsbn.Name = "btnTypeIsbn";
            btnTypeIsbn.Size = new Size(170, 38);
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
            btnClearScan.Margin = new Padding(0, 0, 10, 0);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(90, 38);
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = false;
            btnClearScan.Click += btnClearScan_Click;
            //
            // pnlManualIsbnBox
            //
            pnlManualIsbnBox.BackColor = Color.White;
            pnlManualIsbnBox.Controls.Add(txtManualIsbn);
            pnlManualIsbnBox.Margin = new Padding(0);
            pnlManualIsbnBox.Name = "pnlManualIsbnBox";
            pnlManualIsbnBox.Padding = new Padding(10, 9, 10, 4);
            pnlManualIsbnBox.Size = new Size(300, 38);
            pnlManualIsbnBox.Visible = false;
            //
            // txtManualIsbn
            //
            txtManualIsbn.BackColor = Color.White;
            txtManualIsbn.BorderStyle = BorderStyle.None;
            txtManualIsbn.Dock = DockStyle.Fill;
            txtManualIsbn.Name = "txtManualIsbn";
            txtManualIsbn.PlaceholderText = "Enter 10 or 13-digit ISBN";
            txtManualIsbn.KeyDown += txtManualIsbn_KeyDown;
            //
            // tlpBody : cover | details | borrow card
            //
            tlpBody.ColumnCount = 3;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(tlpCover, 0, 0);
            tlpBody.Controls.Add(tlpDetails, 1, 0);
            tlpBody.Controls.Add(pnlBorrowRequestCard, 2, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(0, 14, 0, 0);
            //
            // tlpCover : cover / status / copies / View full details / Locate this book
            //
            tlpCover.ColumnCount = 1;
            tlpCover.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCover.RowCount = 6;
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpCover.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCover.Controls.Add(pbBookCover, 0, 0);
            tlpCover.Controls.Add(lblAvailabilityBanner, 0, 1);
            tlpCover.Controls.Add(lblCopiesHint, 0, 2);
            tlpCover.Controls.Add(btnViewFullDetails, 0, 3);
            tlpCover.Controls.Add(btnLocateFloorMap, 0, 4);
            tlpCover.Dock = DockStyle.Fill;
            tlpCover.Margin = new Padding(0, 0, 18, 0);
            tlpCover.Name = "tlpCover";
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
            lblAvailabilityBanner.BackColor = Color.FromArgb(238, 242, 248);
            lblAvailabilityBanner.Dock = DockStyle.Fill;
            lblAvailabilityBanner.Margin = new Padding(0, 8, 0, 0);
            lblAvailabilityBanner.Name = "lblAvailabilityBanner";
            lblAvailabilityBanner.Text = "Idle";
            lblAvailabilityBanner.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblCopiesHint
            //
            lblCopiesHint.AutoEllipsis = true;
            lblCopiesHint.Dock = DockStyle.Fill;
            lblCopiesHint.Margin = new Padding(0);
            lblCopiesHint.Name = "lblCopiesHint";
            lblCopiesHint.Text = "No book selected";
            lblCopiesHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnViewFullDetails
            //
            btnViewFullDetails.BackColor = Color.FromArgb(15, 33, 71);
            btnViewFullDetails.Dock = DockStyle.Fill;
            btnViewFullDetails.FlatStyle = FlatStyle.Flat;
            btnViewFullDetails.ForeColor = Color.White;
            btnViewFullDetails.Margin = new Padding(0, 4, 0, 0);
            btnViewFullDetails.Name = "btnViewFullDetails";
            btnViewFullDetails.Text = "View full details";
            btnViewFullDetails.UseVisualStyleBackColor = false;
            btnViewFullDetails.Click += btnViewFullDetails_Click;
            //
            // btnLocateFloorMap  (opens the floor-map pop-up form)
            //
            btnLocateFloorMap.Dock = DockStyle.Fill;
            btnLocateFloorMap.FlatStyle = FlatStyle.Flat;
            btnLocateFloorMap.Margin = new Padding(0, 4, 0, 0);
            btnLocateFloorMap.Name = "btnLocateFloorMap";
            btnLocateFloorMap.Text = "Locate this book";
            btnLocateFloorMap.UseVisualStyleBackColor = false;
            btnLocateFloorMap.Click += OpenFloorMap_Click;
            //
            // tlpDetails : section tag / title / author / synopsis
            //
            tlpDetails.ColumnCount = 1;
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetails.RowCount = 5;
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDetails.Controls.Add(lblLccTag, 0, 0);
            tlpDetails.Controls.Add(lblBookTitle, 0, 1);
            tlpDetails.Controls.Add(lblBookAuthor, 0, 2);
            tlpDetails.Controls.Add(pnlSynopsisCard, 0, 3);
            tlpDetails.Dock = DockStyle.Fill;
            tlpDetails.Margin = new Padding(0, 0, 18, 0);
            tlpDetails.Name = "tlpDetails";
            //
            // lblLccTag
            //
            lblLccTag.AutoEllipsis = true;
            lblLccTag.Dock = DockStyle.Fill;
            lblLccTag.Margin = new Padding(0);
            lblLccTag.Name = "lblLccTag";
            lblLccTag.Text = "SECTION";
            lblLccTag.TextAlign = ContentAlignment.MiddleLeft;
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
            // pnlSynopsisCard
            //
            pnlSynopsisCard.BackColor = Color.White;
            pnlSynopsisCard.Controls.Add(tlpSynopsis);
            pnlSynopsisCard.Dock = DockStyle.Fill;
            pnlSynopsisCard.Margin = new Padding(0, 10, 0, 0);
            pnlSynopsisCard.Name = "pnlSynopsisCard";
            //
            // tlpSynopsis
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
            tlpSynopsis.Padding = new Padding(16, 10, 16, 10);
            //
            // lblSynopsisHeading
            //
            lblSynopsisHeading.AutoSize = true;
            lblSynopsisHeading.Margin = new Padding(0, 0, 0, 4);
            lblSynopsisHeading.Name = "lblSynopsisHeading";
            lblSynopsisHeading.Text = "Synopsis";
            //
            // lblSynopsisBody
            //
            lblSynopsisBody.Dock = DockStyle.Fill;
            lblSynopsisBody.Margin = new Padding(0);
            lblSynopsisBody.Name = "lblSynopsisBody";
            lblSynopsisBody.Text = "Scan an ISBN barcode or type an ISBN to see the book's details.";
            //
            // pnlBorrowRequestCard : sizes itself to its content
            //
            pnlBorrowRequestCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBorrowRequestCard.AutoSize = true;
            pnlBorrowRequestCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBorrowRequestCard.BackColor = Color.White;
            pnlBorrowRequestCard.Controls.Add(tlpBorrow);
            pnlBorrowRequestCard.Margin = new Padding(0);
            pnlBorrowRequestCard.Name = "pnlBorrowRequestCard";
            pnlBorrowRequestCard.Padding = new Padding(16);
            //
            // tlpBorrow
            //
            tlpBorrow.AutoSize = true;
            tlpBorrow.ColumnCount = 1;
            tlpBorrow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBorrow.RowCount = 10;
            for (int i = 0; i < 10; i++) tlpBorrow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
            tlpBorrow.Name = "tlpBorrow";
            //
            // tlpBorrowHeader
            //
            tlpBorrowHeader.AutoSize = true;
            tlpBorrowHeader.ColumnCount = 1;
            tlpBorrowHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBorrowHeader.RowCount = 2;
            tlpBorrowHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBorrowHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBorrowHeader.Controls.Add(lblBorrowCardHeading, 0, 0);
            tlpBorrowHeader.Controls.Add(lblBorrowBadge, 0, 1);
            tlpBorrowHeader.Dock = DockStyle.Fill;
            tlpBorrowHeader.Margin = new Padding(0, 0, 0, 10);
            tlpBorrowHeader.Name = "tlpBorrowHeader";
            //
            // lblBorrowCardHeading
            //
            lblBorrowCardHeading.Anchor = AnchorStyles.Left;
            lblBorrowCardHeading.AutoSize = true;
            lblBorrowCardHeading.Margin = new Padding(0);
            lblBorrowCardHeading.Name = "lblBorrowCardHeading";
            lblBorrowCardHeading.Text = "Borrow this book";
            //
            // lblBorrowBadge
            //
            lblBorrowBadge.Anchor = AnchorStyles.Left;
            lblBorrowBadge.AutoSize = true;
            lblBorrowBadge.BackColor = Color.FromArgb(242, 183, 5);
            lblBorrowBadge.Margin = new Padding(0, 6, 0, 0);
            lblBorrowBadge.Name = "lblBorrowBadge";
            lblBorrowBadge.Padding = new Padding(8, 3, 8, 3);
            lblBorrowBadge.Text = "Needs approval";
            //
            // captions + textboxes
            //
            SetupCaption(lblStudentNoCaption, "lblStudentNoCaption", "STUDENT NO.");
            SetupCaption(lblLastNameCaption, "lblLastNameCaption", "LAST NAME");
            SetupCaption(lblFirstNameCaption, "lblFirstNameCaption", "FIRST NAME");
            SetupInput(txtStudentNo, "txtStudentNo", "e.g., 02000123456");
            SetupInput(txtLastName, "txtLastName", "Enter last name");
            SetupInput(txtFirstName, "txtFirstName", "Enter first name");
            //
            // btnSubmitBorrowRequest
            //
            btnSubmitBorrowRequest.BackColor = Color.FromArgb(242, 183, 5);
            btnSubmitBorrowRequest.Dock = DockStyle.Fill;
            btnSubmitBorrowRequest.FlatStyle = FlatStyle.Flat;
            btnSubmitBorrowRequest.Margin = new Padding(0, 16, 0, 0);
            btnSubmitBorrowRequest.MinimumSize = new Size(0, 46);
            btnSubmitBorrowRequest.Name = "btnSubmitBorrowRequest";
            btnSubmitBorrowRequest.Text = "Borrow this book";
            btnSubmitBorrowRequest.UseVisualStyleBackColor = false;
            btnSubmitBorrowRequest.Click += btnSubmitBorrowRequest_Click;
            //
            // lblBorrowRulesSummary
            //
            lblBorrowRulesSummary.AutoSize = true;
            lblBorrowRulesSummary.Margin = new Padding(0, 12, 0, 0);
            lblBorrowRulesSummary.MaximumSize = new Size(330, 0);
            lblBorrowRulesSummary.Name = "lblBorrowRulesSummary";
            lblBorrowRulesSummary.Text = "Circulation books are lent for 5 days. Teacher accounts have no time limit.";
            //
            // flpSteps
            //
            flpSteps.AutoSize = true;
            flpSteps.Controls.Add(lblStepSubmitted);
            flpSteps.Controls.Add(lblStepPendingAdmin);
            flpSteps.Controls.Add(lblStepApproved);
            flpSteps.Dock = DockStyle.Fill;
            flpSteps.Margin = new Padding(0, 12, 0, 0);
            flpSteps.Name = "flpSteps";
            flpSteps.WrapContents = true;
            SetupStep(lblStepSubmitted, "lblStepSubmitted", "1 · Submitted");
            SetupStep(lblStepPendingAdmin, "lblStepPendingAdmin", "2 · Pending admin approval");
            SetupStep(lblStepApproved, "lblStepApproved", "3 · Approved");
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

        private static void SetupCaption(Label label, string name, string text)
        {
            label.AutoSize = true;
            label.Margin = new Padding(0, 12, 0, 2);
            label.Name = name;
            label.Text = text;
        }

        private static void SetupInput(TextBox box, string name, string placeholder)
        {
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Dock = DockStyle.Fill;
            box.Margin = new Padding(0);
            box.Name = name;
            box.PlaceholderText = placeholder;
        }

        private static void SetupStep(Label label, string name, string text)
        {
            label.AutoSize = true;
            label.BackColor = Color.FromArgb(238, 242, 248);
            label.Margin = new Padding(0, 0, 6, 6);
            label.Name = name;
            label.Padding = new Padding(8, 5, 8, 5);
            label.Text = text;
            label.UseMnemonic = false;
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