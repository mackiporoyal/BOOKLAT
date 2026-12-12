#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using Point = System.Drawing.Point;

namespace BOOKLAT.UI.Scan
{
    partial class ucScan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StopWebcamScanner();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSectionKicker = new Label();
            lblScanTitle = new Label();
            pnlScannerBanner = new Panel();
            btnToggleCamera = new Button();
            btnClearScan = new Button();
            btnTypeIsbn = new Button();
            pnlManualIsbnBox = new Panel();
            txtManualIsbn = new TextBox();
            lblLastScannedValue = new Label();
            lblLastScannedCaption = new Label();
            pnlBannerDivider = new Panel();
            lblBannerSub = new Label();
            lblBannerHeadline = new Label();
            lblScannerStatus = new Label();
            pbScannerViewport = new PictureBox();
            pbBookCover = new PictureBox();
            lblAvailabilityBanner = new Label();
            lblCopiesHint = new Label();
            btnViewFullDetails = new Button();
            lblLccTag = new Label();
            lblBookTitle = new Label();
            lblBookAuthor = new Label();
            flpMetaChips = new FlowLayoutPanel();
            lblChipYear = new Label();
            lblChipPages = new Label();
            lblChipPublisher = new Label();
            lblChipIsbn = new Label();
            pnlSynopsisCard = new Panel();
            lblSynopsisBody = new Label();
            lblSynopsisHeading = new Label();
            pnlLocationCard = new Panel();
            lblLocationFooter = new Label();
            pbFloorMap = new PictureBox();
            lblLocationHeading = new Label();
            pnlScannerBanner.SuspendLayout();
            pnlManualIsbnBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbScannerViewport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBookCover).BeginInit();
            flpMetaChips.SuspendLayout();
            pnlSynopsisCard.SuspendLayout();
            pnlLocationCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbFloorMap).BeginInit();
            SuspendLayout();
            // 
            // lblSectionKicker
            // 
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Font = new Font("Segoe UI", 8.5F);
            lblSectionKicker.ForeColor = Color.FromArgb(95, 108, 128);
            lblSectionKicker.Location = new Point(40, 37);
            lblSectionKicker.Margin = new Padding(4, 0, 4, 0);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.Size = new Size(105, 23);
            lblSectionKicker.TabIndex = 0;
            lblSectionKicker.Text = "Book lookup";
            // 
            // lblScanTitle
            // 
            lblScanTitle.AutoSize = true;
            lblScanTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblScanTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblScanTitle.Location = new Point(37, 67);
            lblScanTitle.Margin = new Padding(4, 0, 4, 0);
            lblScanTitle.Name = "lblScanTitle";
            lblScanTitle.Size = new Size(260, 51);
            lblScanTitle.TabIndex = 1;
            lblScanTitle.Text = "Scan ISBN";
            // 
            // pnlScannerBanner
            // 
            pnlScannerBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlScannerBanner.BackColor = Color.FromArgb(16, 35, 72);
            pnlScannerBanner.Controls.Add(btnToggleCamera);
            pnlScannerBanner.Controls.Add(btnClearScan);
            pnlScannerBanner.Controls.Add(btnTypeIsbn);
            pnlScannerBanner.Controls.Add(pnlManualIsbnBox);
            pnlScannerBanner.Controls.Add(lblLastScannedValue);
            pnlScannerBanner.Controls.Add(lblLastScannedCaption);
            pnlScannerBanner.Controls.Add(pnlBannerDivider);
            pnlScannerBanner.Controls.Add(lblBannerSub);
            pnlScannerBanner.Controls.Add(lblBannerHeadline);
            pnlScannerBanner.Controls.Add(lblScannerStatus);
            pnlScannerBanner.Controls.Add(pbScannerViewport);
            pnlScannerBanner.Location = new Point(40, 153);
            pnlScannerBanner.Margin = new Padding(4, 5, 4, 5);
            pnlScannerBanner.Name = "pnlScannerBanner";
            pnlScannerBanner.Size = new Size(1429, 310);
            pnlScannerBanner.TabIndex = 2;
            // 
            // btnToggleCamera
            // 
            btnToggleCamera.BackColor = Color.FromArgb(30, 54, 102);
            btnToggleCamera.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnToggleCamera.FlatStyle = FlatStyle.Flat;
            btnToggleCamera.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnToggleCamera.ForeColor = Color.White;
            btnToggleCamera.Location = new Point(429, 227);
            btnToggleCamera.Margin = new Padding(4, 5, 4, 5);
            btnToggleCamera.Name = "btnToggleCamera";
            btnToggleCamera.Size = new Size(177, 43);
            btnToggleCamera.TabIndex = 1;
            btnToggleCamera.Text = "Turn on webcam";
            btnToggleCamera.UseVisualStyleBackColor = false;
            btnToggleCamera.Click += btnToggleCamera_Click;
            // 
            // btnClearScan
            // 
            btnClearScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearScan.BackColor = Color.FromArgb(16, 35, 72);
            btnClearScan.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnClearScan.FlatStyle = FlatStyle.Flat;
            btnClearScan.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnClearScan.ForeColor = Color.White;
            btnClearScan.Location = new Point(1291, 177);
            btnClearScan.Margin = new Padding(4, 5, 4, 5);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(100, 60);
            btnClearScan.TabIndex = 3;
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = false;
            btnClearScan.Click += btnClearScan_Click;
            // 
            // btnTypeIsbn
            // 
            btnTypeIsbn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTypeIsbn.BackColor = Color.FromArgb(16, 35, 72);
            btnTypeIsbn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnTypeIsbn.FlatStyle = FlatStyle.Flat;
            btnTypeIsbn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnTypeIsbn.ForeColor = Color.White;
            btnTypeIsbn.Location = new Point(1071, 177);
            btnTypeIsbn.Margin = new Padding(4, 5, 4, 5);
            btnTypeIsbn.Name = "btnTypeIsbn";
            btnTypeIsbn.Size = new Size(209, 60);
            btnTypeIsbn.TabIndex = 2;
            btnTypeIsbn.Text = "Type ISBN instead";
            btnTypeIsbn.UseVisualStyleBackColor = false;
            btnTypeIsbn.Click += btnTypeIsbn_Click;
            // 
            // pnlManualIsbnBox
            // 
            pnlManualIsbnBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlManualIsbnBox.BackColor = Color.White;
            pnlManualIsbnBox.Controls.Add(txtManualIsbn);
            pnlManualIsbnBox.Location = new Point(1071, 90);
            pnlManualIsbnBox.Margin = new Padding(4, 5, 4, 5);
            pnlManualIsbnBox.Name = "pnlManualIsbnBox";
            pnlManualIsbnBox.Size = new Size(320, 50);
            pnlManualIsbnBox.TabIndex = 4;
            pnlManualIsbnBox.Visible = false;
            // 
            // txtManualIsbn
            // 
            txtManualIsbn.BackColor = Color.White;
            txtManualIsbn.BorderStyle = BorderStyle.None;
            txtManualIsbn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtManualIsbn.ForeColor = Color.FromArgb(16, 35, 72);
            txtManualIsbn.Location = new Point(11, 10);
            txtManualIsbn.Margin = new Padding(4, 5, 4, 5);
            txtManualIsbn.Name = "txtManualIsbn";
            txtManualIsbn.PlaceholderText = "Enter 10 or 13-digit ISBN";
            txtManualIsbn.Size = new Size(297, 26);
            txtManualIsbn.TabIndex = 0;
            txtManualIsbn.KeyDown += txtManualIsbn_KeyDown;
            // 
            // lblLastScannedValue
            // 
            lblLastScannedValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastScannedValue.AutoSize = true;
            lblLastScannedValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblLastScannedValue.ForeColor = Color.White;
            lblLastScannedValue.Location = new Point(1069, 90);
            lblLastScannedValue.Margin = new Padding(4, 0, 4, 0);
            lblLastScannedValue.Name = "lblLastScannedValue";
            lblLastScannedValue.Size = new Size(269, 37);
            lblLastScannedValue.TabIndex = 5;
            lblLastScannedValue.Text = "978-0-00-000001-0";
            // 
            // lblLastScannedCaption
            // 
            lblLastScannedCaption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastScannedCaption.AutoSize = true;
            lblLastScannedCaption.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblLastScannedCaption.ForeColor = Color.FromArgb(180, 194, 218);
            lblLastScannedCaption.Location = new Point(1071, 53);
            lblLastScannedCaption.Margin = new Padding(4, 0, 4, 0);
            lblLastScannedCaption.Name = "lblLastScannedCaption";
            lblLastScannedCaption.Size = new Size(120, 20);
            lblLastScannedCaption.TabIndex = 6;
            lblLastScannedCaption.Text = "LAST SCANNED";
            // 
            // pnlBannerDivider
            // 
            pnlBannerDivider.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlBannerDivider.BackColor = Color.FromArgb(46, 68, 114);
            pnlBannerDivider.Location = new Point(1034, 40);
            pnlBannerDivider.Margin = new Padding(4, 5, 4, 5);
            pnlBannerDivider.Name = "pnlBannerDivider";
            pnlBannerDivider.Size = new Size(1, 230);
            pnlBannerDivider.TabIndex = 7;
            // 
            // lblBannerSub
            // 
            lblBannerSub.AutoSize = true;
            lblBannerSub.Font = new Font("Segoe UI", 8.75F);
            lblBannerSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblBannerSub.Location = new Point(429, 147);
            lblBannerSub.Margin = new Padding(4, 0, 4, 0);
            lblBannerSub.Name = "lblBannerSub";
            lblBannerSub.Size = new Size(572, 25);
            lblBannerSub.TabIndex = 8;
            lblBannerSub.Text = "Align the barcode with the red guide line for automatic ISBN detection.";
            // 
            // lblBannerHeadline
            // 
            lblBannerHeadline.AutoSize = true;
            lblBannerHeadline.Font = new Font("Georgia", 15.5F, FontStyle.Bold);
            lblBannerHeadline.ForeColor = Color.White;
            lblBannerHeadline.Location = new Point(426, 87);
            lblBannerHeadline.Margin = new Padding(4, 0, 4, 0);
            lblBannerHeadline.Name = "lblBannerHeadline";
            lblBannerHeadline.Size = new Size(619, 36);
            lblBannerHeadline.TabIndex = 9;
            lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";
            // 
            // lblScannerStatus
            // 
            lblScannerStatus.AutoSize = true;
            lblScannerStatus.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblScannerStatus.ForeColor = Color.FromArgb(74, 222, 128);
            lblScannerStatus.Location = new Point(429, 43);
            lblScannerStatus.Margin = new Padding(4, 0, 4, 0);
            lblScannerStatus.Name = "lblScannerStatus";
            lblScannerStatus.Size = new Size(153, 21);
            lblScannerStatus.TabIndex = 10;
            lblScannerStatus.Text = "●  CAMERA ACTIVE";
            // 
            // pbScannerViewport
            // 
            pbScannerViewport.BackColor = Color.FromArgb(15, 23, 42);
            pbScannerViewport.Location = new Point(29, 25);
            pbScannerViewport.Margin = new Padding(4, 5, 4, 5);
            pbScannerViewport.Name = "pbScannerViewport";
            pbScannerViewport.Size = new Size(371, 260);
            pbScannerViewport.SizeMode = PictureBoxSizeMode.Zoom;
            pbScannerViewport.TabIndex = 0;
            pbScannerViewport.TabStop = false;
            // 
            // pbBookCover
            // 
            pbBookCover.BackColor = Color.FromArgb(36, 72, 152);
            pbBookCover.Location = new Point(40, 507);
            pbBookCover.Margin = new Padding(4, 5, 4, 5);
            pbBookCover.Name = "pbBookCover";
            pbBookCover.Size = new Size(260, 443);
            pbBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            pbBookCover.TabIndex = 3;
            pbBookCover.TabStop = false;
            // 
            // lblAvailabilityBanner
            // 
            lblAvailabilityBanner.BackColor = Color.FromArgb(22, 138, 72);
            lblAvailabilityBanner.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAvailabilityBanner.ForeColor = Color.White;
            lblAvailabilityBanner.Location = new Point(40, 970);
            lblAvailabilityBanner.Margin = new Padding(4, 0, 4, 0);
            lblAvailabilityBanner.Name = "lblAvailabilityBanner";
            lblAvailabilityBanner.Size = new Size(260, 53);
            lblAvailabilityBanner.TabIndex = 7;
            lblAvailabilityBanner.Text = "Available";
            lblAvailabilityBanner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCopiesHint
            // 
            lblCopiesHint.Font = new Font("Segoe UI", 8.25F);
            lblCopiesHint.ForeColor = Color.FromArgb(95, 108, 128);
            lblCopiesHint.Location = new Point(40, 1033);
            lblCopiesHint.Margin = new Padding(4, 0, 4, 0);
            lblCopiesHint.Name = "lblCopiesHint";
            lblCopiesHint.Size = new Size(260, 33);
            lblCopiesHint.TabIndex = 6;
            lblCopiesHint.Text = "2 of 3 copies available";
            lblCopiesHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnViewFullDetails
            // 
            btnViewFullDetails.BackColor = Color.FromArgb(16, 35, 72);
            btnViewFullDetails.FlatAppearance.BorderSize = 0;
            btnViewFullDetails.FlatStyle = FlatStyle.Flat;
            btnViewFullDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewFullDetails.ForeColor = Color.White;
            btnViewFullDetails.Location = new Point(40, 1083);
            btnViewFullDetails.Margin = new Padding(4, 5, 4, 5);
            btnViewFullDetails.Name = "btnViewFullDetails";
            btnViewFullDetails.Size = new Size(260, 70);
            btnViewFullDetails.TabIndex = 4;
            btnViewFullDetails.Text = "View full details";
            btnViewFullDetails.UseVisualStyleBackColor = false;
            btnViewFullDetails.Click += btnViewFullDetails_Click;
            // 
            // lblLccTag
            // 
            lblLccTag.AutoSize = true;
            lblLccTag.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblLccTag.ForeColor = Color.FromArgb(95, 108, 128);
            lblLccTag.Location = new Point(337, 507);
            lblLccTag.Margin = new Padding(4, 0, 4, 0);
            lblLccTag.Name = "lblLccTag";
            lblLccTag.Size = new Size(102, 21);
            lblLccTag.TabIndex = 5;
            lblLccTag.Text = "Q • SCIENCE";
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblBookTitle.ForeColor = Color.FromArgb(16, 35, 72);
            lblBookTitle.Location = new Point(334, 540);
            lblBookTitle.Margin = new Padding(4, 0, 4, 0);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(456, 46);
            lblBookTitle.TabIndex = 4;
            lblBookTitle.Text = "Physics for Scientists";
            // 
            // lblBookAuthor
            // 
            lblBookAuthor.AutoSize = true;
            lblBookAuthor.Font = new Font("Segoe UI", 10F);
            lblBookAuthor.ForeColor = Color.FromArgb(95, 108, 128);
            lblBookAuthor.Location = new Point(337, 603);
            lblBookAuthor.Margin = new Padding(4, 0, 4, 0);
            lblBookAuthor.Name = "lblBookAuthor";
            lblBookAuthor.Size = new Size(130, 28);
            lblBookAuthor.TabIndex = 3;
            lblBookAuthor.Text = "Author Name";
            // 
            // flpMetaChips
            // 
            flpMetaChips.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpMetaChips.Controls.Add(lblChipYear);
            flpMetaChips.Controls.Add(lblChipPages);
            flpMetaChips.Controls.Add(lblChipPublisher);
            flpMetaChips.Controls.Add(lblChipIsbn);
            flpMetaChips.Location = new Point(337, 657);
            flpMetaChips.Margin = new Padding(4, 5, 4, 5);
            flpMetaChips.Name = "flpMetaChips";
            flpMetaChips.Size = new Size(1131, 53);
            flpMetaChips.TabIndex = 2;
            // 
            // lblChipYear
            // 
            lblChipYear.Location = new Point(4, 0);
            lblChipYear.Margin = new Padding(4, 0, 4, 0);
            lblChipYear.Name = "lblChipYear";
            lblChipYear.Size = new Size(143, 38);
            lblChipYear.TabIndex = 0;
            // 
            // lblChipPages
            // 
            lblChipPages.Location = new Point(155, 0);
            lblChipPages.Margin = new Padding(4, 0, 4, 0);
            lblChipPages.Name = "lblChipPages";
            lblChipPages.Size = new Size(143, 38);
            lblChipPages.TabIndex = 1;
            // 
            // lblChipPublisher
            // 
            lblChipPublisher.Location = new Point(306, 0);
            lblChipPublisher.Margin = new Padding(4, 0, 4, 0);
            lblChipPublisher.Name = "lblChipPublisher";
            lblChipPublisher.Size = new Size(143, 38);
            lblChipPublisher.TabIndex = 2;
            // 
            // lblChipIsbn
            // 
            lblChipIsbn.Location = new Point(457, 0);
            lblChipIsbn.Margin = new Padding(4, 0, 4, 0);
            lblChipIsbn.Name = "lblChipIsbn";
            lblChipIsbn.Size = new Size(143, 38);
            lblChipIsbn.TabIndex = 3;
            // 
            // pnlSynopsisCard
            // 
            pnlSynopsisCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSynopsisCard.BackColor = Color.FromArgb(255, 253, 249);
            pnlSynopsisCard.Controls.Add(lblSynopsisBody);
            pnlSynopsisCard.Controls.Add(lblSynopsisHeading);
            pnlSynopsisCard.Location = new Point(337, 737);
            pnlSynopsisCard.Margin = new Padding(4, 5, 4, 5);
            pnlSynopsisCard.Name = "pnlSynopsisCard";
            pnlSynopsisCard.Size = new Size(637, 517);
            pnlSynopsisCard.TabIndex = 1;
            pnlSynopsisCard.Paint += WarmBorder_Paint;
            // 
            // lblSynopsisBody
            // 
            lblSynopsisBody.Font = new Font("Segoe UI", 9.5F);
            lblSynopsisBody.ForeColor = Color.FromArgb(51, 65, 85);
            lblSynopsisBody.Location = new Point(31, 87);
            lblSynopsisBody.Margin = new Padding(4, 0, 4, 0);
            lblSynopsisBody.Name = "lblSynopsisBody";
            lblSynopsisBody.Size = new Size(574, 393);
            lblSynopsisBody.TabIndex = 0;
            lblSynopsisBody.Text = "A clear introduction to mechanics, waves and thermodynamics, with worked examples and practice problems for first-year science students.";
            // 
            // lblSynopsisHeading
            // 
            lblSynopsisHeading.AutoSize = true;
            lblSynopsisHeading.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            lblSynopsisHeading.ForeColor = Color.FromArgb(16, 35, 72);
            lblSynopsisHeading.Location = new Point(31, 33);
            lblSynopsisHeading.Margin = new Padding(4, 0, 4, 0);
            lblSynopsisHeading.Name = "lblSynopsisHeading";
            lblSynopsisHeading.Size = new Size(118, 27);
            lblSynopsisHeading.TabIndex = 1;
            lblSynopsisHeading.Text = "Synopsis";
            // 
            // pnlLocationCard
            // 
            pnlLocationCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlLocationCard.BackColor = Color.FromArgb(255, 253, 249);
            pnlLocationCard.Controls.Add(lblLocationFooter);
            pnlLocationCard.Controls.Add(pbFloorMap);
            pnlLocationCard.Controls.Add(lblLocationHeading);
            pnlLocationCard.Location = new Point(1000, 737);
            pnlLocationCard.Margin = new Padding(4, 5, 4, 5);
            pnlLocationCard.Name = "pnlLocationCard";
            pnlLocationCard.Size = new Size(469, 517);
            pnlLocationCard.TabIndex = 0;
            pnlLocationCard.Paint += WarmBorder_Paint;
            // 
            // lblLocationFooter
            // 
            lblLocationFooter.AutoSize = true;
            lblLocationFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLocationFooter.ForeColor = Color.FromArgb(16, 35, 72);
            lblLocationFooter.Location = new Point(31, 453);
            lblLocationFooter.Margin = new Padding(4, 0, 4, 0);
            lblLocationFooter.Name = "lblLocationFooter";
            lblLocationFooter.Size = new Size(109, 25);
            lblLocationFooter.TabIndex = 0;
            lblLocationFooter.Text = "Circulation";
            // 
            // pbFloorMap
            // 
            pbFloorMap.BackColor = Color.FromArgb(255, 253, 249);
            pbFloorMap.Location = new Point(31, 87);
            pbFloorMap.Margin = new Padding(4, 5, 4, 5);
            pbFloorMap.Name = "pbFloorMap";
            pbFloorMap.Size = new Size(406, 350);
            pbFloorMap.SizeMode = PictureBoxSizeMode.Zoom;
            pbFloorMap.TabIndex = 1;
            pbFloorMap.TabStop = false;
            // 
            // lblLocationHeading
            // 
            lblLocationHeading.AutoSize = true;
            lblLocationHeading.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            lblLocationHeading.ForeColor = Color.FromArgb(16, 35, 72);
            lblLocationHeading.Location = new Point(31, 33);
            lblLocationHeading.Margin = new Padding(4, 0, 4, 0);
            lblLocationHeading.Name = "lblLocationHeading";
            lblLocationHeading.Size = new Size(199, 27);
            lblLocationHeading.TabIndex = 2;
            lblLocationHeading.Text = "Where to find it";
            // 
            // ucScan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlLocationCard);
            Controls.Add(pnlSynopsisCard);
            Controls.Add(flpMetaChips);
            Controls.Add(lblBookAuthor);
            Controls.Add(lblBookTitle);
            Controls.Add(lblLccTag);
            Controls.Add(btnViewFullDetails);
            Controls.Add(lblCopiesHint);
            Controls.Add(lblAvailabilityBanner);
            Controls.Add(pbBookCover);
            Controls.Add(pnlScannerBanner);
            Controls.Add(lblScanTitle);
            Controls.Add(lblSectionKicker);
            ForeColor = Color.FromArgb(16, 35, 72);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ucScan";
            Size = new Size(1509, 1310);
            Load += ucScan_Load;
            pnlScannerBanner.ResumeLayout(false);
            pnlScannerBanner.PerformLayout();
            pnlManualIsbnBox.ResumeLayout(false);
            pnlManualIsbnBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbScannerViewport).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBookCover).EndInit();
            flpMetaChips.ResumeLayout(false);
            pnlSynopsisCard.ResumeLayout(false);
            pnlSynopsisCard.PerformLayout();
            pnlLocationCard.ResumeLayout(false);
            pnlLocationCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbFloorMap).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigureMetaChip(Label chip, Color bg, Color fg, string text)
        {
            chip.AutoSize = true;
            chip.BackColor = bg;
            chip.ForeColor = fg;
            chip.Font = new Font("Segoe UI", 8.25F);
            chip.Margin = new Padding(0, 0, 8, 4);
            chip.Padding = new Padding(10, 4, 10, 4);
            chip.Text = text;
        }

        private void WarmBorder_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Control c)
            {
                using Pen pen = new Pen(Color.FromArgb(224, 219, 208), 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
            }
        }

        #endregion

        private Label lblSectionKicker;
        private Label lblScanTitle;
        private Panel pnlScannerBanner;
        private PictureBox pbScannerViewport;
        private Label lblScannerStatus;
        private Label lblBannerHeadline;
        private Label lblBannerSub;
        private Panel pnlBannerDivider;
        private Label lblLastScannedCaption;
        private Label lblLastScannedValue;
        private Panel pnlManualIsbnBox;
        private TextBox txtManualIsbn;
        private Button btnTypeIsbn;
        private Button btnClearScan;
        private Button btnToggleCamera;
        private PictureBox pbBookCover;
        private Label lblAvailabilityBanner;
        private Label lblCopiesHint;
        private Button btnViewFullDetails;
        private Label lblLccTag;
        private Label lblBookTitle;
        private Label lblBookAuthor;
        private FlowLayoutPanel flpMetaChips;
        private Label lblChipYear;
        private Label lblChipPages;
        private Label lblChipPublisher;
        private Label lblChipIsbn;
        private Panel pnlSynopsisCard;
        private Label lblSynopsisHeading;
        private Label lblSynopsisBody;
        private Panel pnlLocationCard;
        private Label lblLocationHeading;
        private PictureBox pbFloorMap;
        private Label lblLocationFooter;
    }
}