#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using Point = System.Drawing.Point;

namespace BOOKLAT.UI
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
            Color creamCanvas = Color.FromArgb(250, 246, 238);
            Color cardSurface = Color.FromArgb(255, 253, 249);
            Color navyPrimary = Color.FromArgb(16, 35, 72);
            Color greenAvailable = Color.FromArgb(22, 138, 72);
            Color textMuted = Color.FromArgb(95, 108, 128);
            Color chipBg = Color.FromArgb(232, 237, 246);

            lblSectionKicker = new Label();
            lblScanTitle = new Label();

            pnlScannerBanner = new Panel();
            pbScannerViewport = new PictureBox();
            lblScannerStatus = new Label();
            lblBannerHeadline = new Label();
            lblBannerSub = new Label();
            pnlBannerDivider = new Panel();
            lblLastScannedCaption = new Label();
            lblLastScannedValue = new Label();
            pnlManualIsbnBox = new Panel();
            txtManualIsbn = new TextBox();
            btnTypeIsbn = new Button();
            btnClearScan = new Button();
            btnToggleCamera = new Button();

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
            lblSynopsisHeading = new Label();
            lblSynopsisBody = new Label();

            pnlLocationCard = new Panel();
            lblLocationHeading = new Label();
            pbFloorMap = new PictureBox();
            lblLocationFooter = new Label();

            pnlScannerBanner.SuspendLayout();
            pnlManualIsbnBox.SuspendLayout();
            flpMetaChips.SuspendLayout();
            pnlSynopsisCard.SuspendLayout();
            pnlLocationCard.SuspendLayout();
            SuspendLayout();

            // 
            // lblSectionKicker
            // 
            lblSectionKicker.AutoSize = true;
            lblSectionKicker.Font = new Font("Segoe UI", 8.5F);
            lblSectionKicker.ForeColor = textMuted;
            lblSectionKicker.Location = new Point(28, 22);
            lblSectionKicker.Name = "lblSectionKicker";
            lblSectionKicker.TabIndex = 0;
            lblSectionKicker.Text = "Book lookup";

            // 
            // lblScanTitle
            // 
            lblScanTitle.AutoSize = true;
            lblScanTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblScanTitle.ForeColor = navyPrimary;
            lblScanTitle.Location = new Point(26, 40);
            lblScanTitle.Name = "lblScanTitle";
            lblScanTitle.TabIndex = 1;
            lblScanTitle.Text = "Scan ISBN";

            // 
            // pnlScannerBanner
            // 
            pnlScannerBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlScannerBanner.BackColor = navyPrimary;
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
            pnlScannerBanner.Location = new Point(28, 92);
            pnlScannerBanner.Name = "pnlScannerBanner";
            pnlScannerBanner.Size = new Size(1000, 186);
            pnlScannerBanner.TabIndex = 2;

            // 
            // pbScannerViewport (larger camera preview)
            // 
            pbScannerViewport.BackColor = Color.FromArgb(15, 23, 42);
            pbScannerViewport.Location = new Point(20, 15);
            pbScannerViewport.Name = "pbScannerViewport";
            pbScannerViewport.Size = new Size(260, 156);
            pbScannerViewport.SizeMode = PictureBoxSizeMode.Zoom;
            pbScannerViewport.TabIndex = 0;
            pbScannerViewport.TabStop = false;

            // 
            // lblScannerStatus
            // 
            lblScannerStatus.AutoSize = true;
            lblScannerStatus.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblScannerStatus.ForeColor = Color.FromArgb(74, 222, 128);
            lblScannerStatus.Location = new Point(300, 26);
            lblScannerStatus.Name = "lblScannerStatus";
            lblScannerStatus.Text = "●  CAMERA ACTIVE";

            // 
            // lblBannerHeadline
            // 
            lblBannerHeadline.AutoSize = true;
            lblBannerHeadline.Font = new Font("Georgia", 15.5F, FontStyle.Bold);
            lblBannerHeadline.ForeColor = Color.White;
            lblBannerHeadline.Location = new Point(298, 52);
            lblBannerHeadline.Name = "lblBannerHeadline";
            lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";

            // 
            // lblBannerSub
            // 
            lblBannerSub.AutoSize = true;
            lblBannerSub.Font = new Font("Segoe UI", 8.75F);
            lblBannerSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblBannerSub.Location = new Point(300, 88);
            lblBannerSub.Name = "lblBannerSub";
            lblBannerSub.Text = "Align the barcode with the red guide line for automatic ISBN detection.";

            // 
            // btnToggleCamera
            // 
            btnToggleCamera.BackColor = Color.FromArgb(30, 54, 102);
            btnToggleCamera.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnToggleCamera.FlatAppearance.BorderSize = 1;
            btnToggleCamera.FlatStyle = FlatStyle.Flat;
            btnToggleCamera.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnToggleCamera.ForeColor = Color.White;
            btnToggleCamera.Location = new Point(300, 136);
            btnToggleCamera.Name = "btnToggleCamera";
            btnToggleCamera.Size = new Size(124, 26);
            btnToggleCamera.TabIndex = 1;
            btnToggleCamera.Text = "Restart webcam";
            btnToggleCamera.UseVisualStyleBackColor = false;
            btnToggleCamera.Click += btnToggleCamera_Click;

            // 
            // pnlBannerDivider
            // 
            pnlBannerDivider.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlBannerDivider.BackColor = Color.FromArgb(46, 68, 114);
            pnlBannerDivider.Location = new Point(724, 24);
            pnlBannerDivider.Name = "pnlBannerDivider";
            pnlBannerDivider.Size = new Size(1, 138);

            // 
            // lblLastScannedCaption
            // 
            lblLastScannedCaption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastScannedCaption.AutoSize = true;
            lblLastScannedCaption.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblLastScannedCaption.ForeColor = Color.FromArgb(180, 194, 218);
            lblLastScannedCaption.Location = new Point(750, 32);
            lblLastScannedCaption.Name = "lblLastScannedCaption";
            lblLastScannedCaption.Text = "LAST SCANNED";

            // 
            // lblLastScannedValue
            // 
            lblLastScannedValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastScannedValue.AutoSize = true;
            lblLastScannedValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblLastScannedValue.ForeColor = Color.White;
            lblLastScannedValue.Location = new Point(748, 54);
            lblLastScannedValue.Name = "lblLastScannedValue";
            lblLastScannedValue.Text = "978-0-00-000001-0";

            // 
            // pnlManualIsbnBox
            // 
            pnlManualIsbnBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlManualIsbnBox.BackColor = Color.White;
            pnlManualIsbnBox.Controls.Add(txtManualIsbn);
            pnlManualIsbnBox.Location = new Point(750, 54);
            pnlManualIsbnBox.Name = "pnlManualIsbnBox";
            pnlManualIsbnBox.Size = new Size(224, 30);
            pnlManualIsbnBox.Visible = false;

            txtManualIsbn.BackColor = Color.White;
            txtManualIsbn.BorderStyle = BorderStyle.None;
            txtManualIsbn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtManualIsbn.ForeColor = navyPrimary;
            txtManualIsbn.Location = new Point(8, 6);
            txtManualIsbn.Name = "txtManualIsbn";
            txtManualIsbn.PlaceholderText = "Enter 10 or 13-digit ISBN";
            txtManualIsbn.Size = new Size(208, 17);
            txtManualIsbn.KeyDown += txtManualIsbn_KeyDown;

            // 
            // btnTypeIsbn
            // 
            btnTypeIsbn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTypeIsbn.BackColor = navyPrimary;
            btnTypeIsbn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnTypeIsbn.FlatAppearance.BorderSize = 1;
            btnTypeIsbn.FlatStyle = FlatStyle.Flat;
            btnTypeIsbn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnTypeIsbn.ForeColor = Color.White;
            btnTypeIsbn.Location = new Point(750, 106);
            btnTypeIsbn.Name = "btnTypeIsbn";
            btnTypeIsbn.Size = new Size(146, 36);
            btnTypeIsbn.TabIndex = 2;
            btnTypeIsbn.Text = "Type ISBN instead";
            btnTypeIsbn.UseVisualStyleBackColor = false;
            btnTypeIsbn.Click += btnTypeIsbn_Click;

            // 
            // btnClearScan
            // 
            btnClearScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearScan.BackColor = navyPrimary;
            btnClearScan.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnClearScan.FlatAppearance.BorderSize = 1;
            btnClearScan.FlatStyle = FlatStyle.Flat;
            btnClearScan.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnClearScan.ForeColor = Color.White;
            btnClearScan.Location = new Point(904, 106);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(70, 36);
            btnClearScan.TabIndex = 3;
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = false;
            btnClearScan.Click += btnClearScan_Click;

            // 
            // pbBookCover
            // 
            pbBookCover.BackColor = Color.FromArgb(36, 72, 152);
            pbBookCover.Location = new Point(28, 304);
            pbBookCover.Name = "pbBookCover";
            pbBookCover.Size = new Size(182, 266);
            pbBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            pbBookCover.TabIndex = 3;
            pbBookCover.TabStop = false;

            // 
            // lblAvailabilityBanner
            // 
            lblAvailabilityBanner.BackColor = greenAvailable;
            lblAvailabilityBanner.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAvailabilityBanner.ForeColor = Color.White;
            lblAvailabilityBanner.Location = new Point(28, 582);
            lblAvailabilityBanner.Name = "lblAvailabilityBanner";
            lblAvailabilityBanner.Size = new Size(182, 32);
            lblAvailabilityBanner.Text = "Available";
            lblAvailabilityBanner.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblCopiesHint
            // 
            lblCopiesHint.Font = new Font("Segoe UI", 8.25F);
            lblCopiesHint.ForeColor = textMuted;
            lblCopiesHint.Location = new Point(28, 620);
            lblCopiesHint.Name = "lblCopiesHint";
            lblCopiesHint.Size = new Size(182, 20);
            lblCopiesHint.Text = "2 of 3 copies available";
            lblCopiesHint.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnViewFullDetails
            // 
            btnViewFullDetails.BackColor = navyPrimary;
            btnViewFullDetails.FlatAppearance.BorderSize = 0;
            btnViewFullDetails.FlatStyle = FlatStyle.Flat;
            btnViewFullDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewFullDetails.ForeColor = Color.White;
            btnViewFullDetails.Location = new Point(28, 650);
            btnViewFullDetails.Name = "btnViewFullDetails";
            btnViewFullDetails.Size = new Size(182, 42);
            btnViewFullDetails.TabIndex = 4;
            btnViewFullDetails.Text = "View full details";
            btnViewFullDetails.UseVisualStyleBackColor = false;
            btnViewFullDetails.Click += btnViewFullDetails_Click;

            // 
            // lblLccTag
            // 
            lblLccTag.AutoSize = true;
            lblLccTag.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblLccTag.ForeColor = textMuted;
            lblLccTag.Location = new Point(236, 304);
            lblLccTag.Name = "lblLccTag";
            lblLccTag.Text = "Q • SCIENCE";

            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblBookTitle.ForeColor = navyPrimary;
            lblBookTitle.Location = new Point(234, 324);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Text = "Physics for Scientists";

            // 
            // lblBookAuthor
            // 
            lblBookAuthor.AutoSize = true;
            lblBookAuthor.Font = new Font("Segoe UI", 10F);
            lblBookAuthor.ForeColor = textMuted;
            lblBookAuthor.Location = new Point(236, 362);
            lblBookAuthor.Name = "lblBookAuthor";
            lblBookAuthor.Text = "Author Name";

            // 
            // flpMetaChips
            // 
            flpMetaChips.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpMetaChips.Controls.Add(lblChipYear);
            flpMetaChips.Controls.Add(lblChipPages);
            flpMetaChips.Controls.Add(lblChipPublisher);
            flpMetaChips.Controls.Add(lblChipIsbn);
            flpMetaChips.Location = new Point(236, 394);
            flpMetaChips.Name = "flpMetaChips";
            flpMetaChips.Size = new Size(792, 32);

            ConfigureMetaChip(lblChipYear, chipBg, navyPrimary, "2024");
            ConfigureMetaChip(lblChipPages, chipBg, navyPrimary, "320 pages");
            ConfigureMetaChip(lblChipPublisher, chipBg, navyPrimary, "Publisher Name");
            ConfigureMetaChip(lblChipIsbn, chipBg, navyPrimary, "ISBN 978-0-00-000001-0");

            // 
            // pnlSynopsisCard
            // 
            pnlSynopsisCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSynopsisCard.BackColor = cardSurface;
            pnlSynopsisCard.Controls.Add(lblSynopsisBody);
            pnlSynopsisCard.Controls.Add(lblSynopsisHeading);
            pnlSynopsisCard.Location = new Point(236, 442);
            pnlSynopsisCard.Name = "pnlSynopsisCard";
            pnlSynopsisCard.Size = new Size(446, 310);
            pnlSynopsisCard.Paint += WarmBorder_Paint;

            lblSynopsisHeading.AutoSize = true;
            lblSynopsisHeading.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            lblSynopsisHeading.ForeColor = navyPrimary;
            lblSynopsisHeading.Location = new Point(22, 20);
            lblSynopsisHeading.Text = "Synopsis";

            lblSynopsisBody.Font = new Font("Segoe UI", 9.5F);
            lblSynopsisBody.ForeColor = Color.FromArgb(51, 65, 85);
            lblSynopsisBody.Location = new Point(22, 52);
            lblSynopsisBody.Size = new Size(402, 236);
            lblSynopsisBody.Text = "A clear introduction to mechanics, waves and thermodynamics, with worked examples and practice problems for first-year science students.";

            // 
            // pnlLocationCard
            // 
            pnlLocationCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlLocationCard.BackColor = cardSurface;
            pnlLocationCard.Controls.Add(lblLocationFooter);
            pnlLocationCard.Controls.Add(pbFloorMap);
            pnlLocationCard.Controls.Add(lblLocationHeading);
            pnlLocationCard.Location = new Point(700, 442);
            pnlLocationCard.Name = "pnlLocationCard";
            pnlLocationCard.Size = new Size(328, 310);
            pnlLocationCard.Paint += WarmBorder_Paint;

            lblLocationHeading.AutoSize = true;
            lblLocationHeading.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            lblLocationHeading.ForeColor = navyPrimary;
            lblLocationHeading.Location = new Point(22, 20);
            lblLocationHeading.Text = "Where to find it";

            pbFloorMap.BackColor = cardSurface;
            pbFloorMap.Location = new Point(22, 52);
            pbFloorMap.Name = "pbFloorMap";
            pbFloorMap.Size = new Size(284, 210);
            pbFloorMap.SizeMode = PictureBoxSizeMode.Zoom;
            pbFloorMap.TabStop = false;

            lblLocationFooter.AutoSize = true;
            lblLocationFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLocationFooter.ForeColor = navyPrimary;
            lblLocationFooter.Location = new Point(22, 272);
            lblLocationFooter.Text = "Circulation";

            // 
            // ucScan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = creamCanvas;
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
            ForeColor = navyPrimary;
            Name = "ucScan";
            Size = new Size(1056, 786);
            Load += ucScan_Load;

            pnlScannerBanner.ResumeLayout(false);
            pnlScannerBanner.PerformLayout();
            pnlManualIsbnBox.ResumeLayout(false);
            pnlManualIsbnBox.PerformLayout();
            flpMetaChips.ResumeLayout(false);
            flpMetaChips.PerformLayout();
            pnlSynopsisCard.ResumeLayout(false);
            pnlSynopsisCard.PerformLayout();
            pnlLocationCard.ResumeLayout(false);
            pnlLocationCard.PerformLayout();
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