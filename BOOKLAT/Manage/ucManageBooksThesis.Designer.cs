#nullable disable
using System;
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
            pnlAddBookCard = new Panel();
            lblAddBookHeader = new Label();
            lblTitleCaption = new Label();
            txtTitle = new TextBox();
            lblAuthorCaption = new Label();
            txtAuthor = new TextBox();
            lblSynopsisCaption = new Label();
            txtSynopsis = new TextBox();
            lblIsbnCaption = new Label();
            txtIsbn = new TextBox();
            btnScanWithCamera = new Button();
            lblSourceCaption = new Label();
            cmbAcquisitionSource = new ComboBox();
            lblCatalogCaption = new Label();
            lblAccessionCaption = new Label();
            txtAccessionNo = new TextBox();
            lblDateReceivedCaption = new Label();
            txtDateReceived = new TextBox();
            lblCallNoCaption = new Label();
            txtCallNumber = new TextBox();
            lblEditionCaption = new Label();
            txtEdition = new TextBox();
            lblVolumesCaption = new Label();
            txtVolumes = new TextBox();
            lblPagesCaption = new Label();
            txtPages = new TextBox();
            lblPublisherCaption = new Label();
            txtPublisher = new TextBox();
            lblYearCaption = new Label();
            txtYear = new TextBox();
            lblCostCaption = new Label();
            txtCost = new TextBox();
            lblRemarksCaption = new Label();
            txtRemarks = new TextBox();
            btnConfirmBook = new Button();

            pnlDeleteBookCard = new Panel();
            lblDeleteBookHeader = new Label();
            lblDeleteBookSub = new Label();
            lblDeleteTitleCaption = new Label();
            txtDeleteTitle = new TextBox();
            lblDeleteIsbnCaption = new Label();
            txtDeleteIsbn = new TextBox();
            btnConfirmDeletion = new Button();

            pnlThesisCard = new Panel();
            lblThesisHeader = new Label();
            lblThesisTitleCaption = new Label();
            txtThesisTitle = new TextBox();
            lblThesisAbstractCaption = new Label();
            txtThesisAbstract = new TextBox();
            btnUploadThesisFile = new Button();
            btnSaveThesis = new Button();
            btnRemoveThesis = new Button();

            pnlActivityCard = new Panel();
            lblActivityHeader = new Label();
            lblActivityBody = new Label();
            lblSeeFullLog = new Label();

            pnlAssistantsCard = new Panel();
            lblAssistantsHeader = new Label();
            lblAssistantsBody = new Label();

            pnlAddBookCard.SuspendLayout();
            pnlDeleteBookCard.SuspendLayout();
            pnlThesisCard.SuspendLayout();
            pnlActivityCard.SuspendLayout();
            pnlAssistantsCard.SuspendLayout();
            SuspendLayout();

            Font capFont = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            Color capColor = Color.FromArgb(95, 108, 128);
            Color navy = Color.FromArgb(16, 35, 72);
            Color dangerRed = Color.FromArgb(182, 54, 42);

            //
            // pnlAddBookCard (Left Top)
            //
            pnlAddBookCard.BackColor = Color.White;
            pnlAddBookCard.Controls.Add(btnConfirmBook);
            pnlAddBookCard.Controls.Add(txtRemarks);
            pnlAddBookCard.Controls.Add(lblRemarksCaption);
            pnlAddBookCard.Controls.Add(txtCost);
            pnlAddBookCard.Controls.Add(lblCostCaption);
            pnlAddBookCard.Controls.Add(txtYear);
            pnlAddBookCard.Controls.Add(lblYearCaption);
            pnlAddBookCard.Controls.Add(txtPublisher);
            pnlAddBookCard.Controls.Add(lblPublisherCaption);
            pnlAddBookCard.Controls.Add(txtPages);
            pnlAddBookCard.Controls.Add(lblPagesCaption);
            pnlAddBookCard.Controls.Add(txtVolumes);
            pnlAddBookCard.Controls.Add(lblVolumesCaption);
            pnlAddBookCard.Controls.Add(txtEdition);
            pnlAddBookCard.Controls.Add(lblEditionCaption);
            pnlAddBookCard.Controls.Add(txtCallNumber);
            pnlAddBookCard.Controls.Add(lblCallNoCaption);
            pnlAddBookCard.Controls.Add(txtDateReceived);
            pnlAddBookCard.Controls.Add(lblDateReceivedCaption);
            pnlAddBookCard.Controls.Add(txtAccessionNo);
            pnlAddBookCard.Controls.Add(lblAccessionCaption);
            pnlAddBookCard.Controls.Add(lblCatalogCaption);
            pnlAddBookCard.Controls.Add(cmbAcquisitionSource);
            pnlAddBookCard.Controls.Add(lblSourceCaption);
            pnlAddBookCard.Controls.Add(btnScanWithCamera);
            pnlAddBookCard.Controls.Add(txtIsbn);
            pnlAddBookCard.Controls.Add(lblIsbnCaption);
            pnlAddBookCard.Controls.Add(txtSynopsis);
            pnlAddBookCard.Controls.Add(lblSynopsisCaption);
            pnlAddBookCard.Controls.Add(txtAuthor);
            pnlAddBookCard.Controls.Add(lblAuthorCaption);
            pnlAddBookCard.Controls.Add(txtTitle);
            pnlAddBookCard.Controls.Add(lblTitleCaption);
            pnlAddBookCard.Controls.Add(lblAddBookHeader);
            pnlAddBookCard.Location = new Point(36, 20);
            pnlAddBookCard.Name = "pnlAddBookCard";
            pnlAddBookCard.Size = new Size(642, 560);

            lblAddBookHeader.AutoSize = true;
            lblAddBookHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAddBookHeader.ForeColor = navy;
            lblAddBookHeader.Location = new Point(22, 20);
            lblAddBookHeader.Text = "Add book";

            lblTitleCaption.AutoSize = true;
            lblTitleCaption.Font = capFont;
            lblTitleCaption.ForeColor = capColor;
            lblTitleCaption.Location = new Point(22, 54);
            lblTitleCaption.Text = "TITLE";

            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 9.5F);
            txtTitle.Location = new Point(22, 72);
            txtTitle.Size = new Size(290, 26);

            lblAuthorCaption.AutoSize = true;
            lblAuthorCaption.Font = capFont;
            lblAuthorCaption.ForeColor = capColor;
            lblAuthorCaption.Location = new Point(328, 54);
            lblAuthorCaption.Text = "AUTHOR";

            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Font = new Font("Segoe UI", 9.5F);
            txtAuthor.Location = new Point(328, 72);
            txtAuthor.Size = new Size(292, 26);

            lblSynopsisCaption.AutoSize = true;
            lblSynopsisCaption.Font = capFont;
            lblSynopsisCaption.ForeColor = capColor;
            lblSynopsisCaption.Location = new Point(22, 110);
            lblSynopsisCaption.Text = "SYNOPSIS";

            txtSynopsis.BorderStyle = BorderStyle.FixedSingle;
            txtSynopsis.Font = new Font("Segoe UI", 9.5F);
            txtSynopsis.Location = new Point(22, 128);
            txtSynopsis.Multiline = true;
            txtSynopsis.Size = new Size(598, 54);

            lblIsbnCaption.AutoSize = true;
            lblIsbnCaption.Font = capFont;
            lblIsbnCaption.ForeColor = capColor;
            lblIsbnCaption.Location = new Point(22, 194);
            lblIsbnCaption.Text = "ISBN";

            txtIsbn.BorderStyle = BorderStyle.FixedSingle;
            txtIsbn.Font = new Font("Segoe UI", 9.5F);
            txtIsbn.Location = new Point(22, 212);
            txtIsbn.PlaceholderText = "Scan or type";
            txtIsbn.Size = new Size(174, 28);

            btnScanWithCamera.BackColor = Color.White;
            btnScanWithCamera.Cursor = Cursors.Hand;
            btnScanWithCamera.FlatAppearance.BorderColor = navy;
            btnScanWithCamera.FlatAppearance.BorderSize = 1;
            btnScanWithCamera.FlatStyle = FlatStyle.Flat;
            btnScanWithCamera.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnScanWithCamera.ForeColor = navy;
            btnScanWithCamera.Location = new Point(206, 210);
            btnScanWithCamera.Size = new Size(212, 32);
            btnScanWithCamera.Text = "Scan with camera";
            btnScanWithCamera.UseVisualStyleBackColor = false;

            lblSourceCaption.AutoSize = true;
            lblSourceCaption.Font = capFont;
            lblSourceCaption.ForeColor = capColor;
            lblSourceCaption.Location = new Point(428, 194);
            lblSourceCaption.Text = "ACQUISITION SOURCE";

            cmbAcquisitionSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAcquisitionSource.FlatStyle = FlatStyle.Flat;
            cmbAcquisitionSource.Font = new Font("Segoe UI", 9F);
            cmbAcquisitionSource.ForeColor = navy;
            cmbAcquisitionSource.Items.AddRange(new object[] { "Purchase", "Donation", "Exchange" });
            cmbAcquisitionSource.SelectedIndex = 0;
            cmbAcquisitionSource.Location = new Point(428, 212);
            cmbAcquisitionSource.Size = new Size(192, 28);

            lblCatalogCaption.AutoSize = true;
            lblCatalogCaption.Font = capFont;
            lblCatalogCaption.ForeColor = capColor;
            lblCatalogCaption.Location = new Point(22, 254);
            lblCatalogCaption.Text = "CATALOG DATA";

            lblAccessionCaption.AutoSize = true;
            lblAccessionCaption.Font = capFont;
            lblAccessionCaption.ForeColor = capColor;
            lblAccessionCaption.Location = new Point(22, 272);
            lblAccessionCaption.Text = "ACCESSION NO.";

            txtAccessionNo.BorderStyle = BorderStyle.FixedSingle;
            txtAccessionNo.Font = new Font("Segoe UI", 9F);
            txtAccessionNo.Location = new Point(22, 290);
            txtAccessionNo.Size = new Size(140, 26);

            lblDateReceivedCaption.AutoSize = true;
            lblDateReceivedCaption.Font = capFont;
            lblDateReceivedCaption.ForeColor = capColor;
            lblDateReceivedCaption.Location = new Point(174, 272);
            lblDateReceivedCaption.Text = "DATE RECEIVED";

            txtDateReceived.BorderStyle = BorderStyle.FixedSingle;
            txtDateReceived.Font = new Font("Segoe UI", 9F);
            txtDateReceived.Location = new Point(174, 290);
            txtDateReceived.Size = new Size(140, 26);

            lblCallNoCaption.AutoSize = true;
            lblCallNoCaption.Font = capFont;
            lblCallNoCaption.ForeColor = capColor;
            lblCallNoCaption.Location = new Point(326, 272);
            lblCallNoCaption.Text = "CALL NUMBER";

            txtCallNumber.BorderStyle = BorderStyle.FixedSingle;
            txtCallNumber.Font = new Font("Segoe UI", 9F);
            txtCallNumber.Location = new Point(326, 290);
            txtCallNumber.Size = new Size(142, 26);

            lblEditionCaption.AutoSize = true;
            lblEditionCaption.Font = capFont;
            lblEditionCaption.ForeColor = capColor;
            lblEditionCaption.Location = new Point(480, 272);
            lblEditionCaption.Text = "EDITION";

            txtEdition.BorderStyle = BorderStyle.FixedSingle;
            txtEdition.Font = new Font("Segoe UI", 9F);
            txtEdition.Location = new Point(480, 290);
            txtEdition.Size = new Size(140, 26);

            lblVolumesCaption.AutoSize = true;
            lblVolumesCaption.Font = capFont;
            lblVolumesCaption.ForeColor = capColor;
            lblVolumesCaption.Location = new Point(22, 328);
            lblVolumesCaption.Text = "VOLUMES";

            txtVolumes.BorderStyle = BorderStyle.FixedSingle;
            txtVolumes.Font = new Font("Segoe UI", 9F);
            txtVolumes.Location = new Point(22, 346);
            txtVolumes.Size = new Size(140, 26);

            lblPagesCaption.AutoSize = true;
            lblPagesCaption.Font = capFont;
            lblPagesCaption.ForeColor = capColor;
            lblPagesCaption.Location = new Point(174, 328);
            lblPagesCaption.Text = "PAGES";

            txtPages.BorderStyle = BorderStyle.FixedSingle;
            txtPages.Font = new Font("Segoe UI", 9F);
            txtPages.Location = new Point(174, 346);
            txtPages.Size = new Size(140, 26);

            lblPublisherCaption.AutoSize = true;
            lblPublisherCaption.Font = capFont;
            lblPublisherCaption.ForeColor = capColor;
            lblPublisherCaption.Location = new Point(326, 328);
            lblPublisherCaption.Text = "PUBLISHER";

            txtPublisher.BorderStyle = BorderStyle.FixedSingle;
            txtPublisher.Font = new Font("Segoe UI", 9F);
            txtPublisher.Location = new Point(326, 346);
            txtPublisher.Size = new Size(142, 26);

            lblYearCaption.AutoSize = true;
            lblYearCaption.Font = capFont;
            lblYearCaption.ForeColor = capColor;
            lblYearCaption.Location = new Point(480, 328);
            lblYearCaption.Text = "YEAR";

            txtYear.BorderStyle = BorderStyle.FixedSingle;
            txtYear.Font = new Font("Segoe UI", 9F);
            txtYear.Location = new Point(480, 346);
            txtYear.Size = new Size(140, 26);

            lblCostCaption.AutoSize = true;
            lblCostCaption.Font = capFont;
            lblCostCaption.ForeColor = capColor;
            lblCostCaption.Location = new Point(22, 384);
            lblCostCaption.Text = "COST";

            txtCost.BorderStyle = BorderStyle.FixedSingle;
            txtCost.Font = new Font("Segoe UI", 9.5F);
            txtCost.Location = new Point(22, 402);
            txtCost.Size = new Size(598, 26);

            lblRemarksCaption.AutoSize = true;
            lblRemarksCaption.Font = capFont;
            lblRemarksCaption.ForeColor = capColor;
            lblRemarksCaption.Location = new Point(22, 440);
            lblRemarksCaption.Text = "REMARKS";

            txtRemarks.BorderStyle = BorderStyle.FixedSingle;
            txtRemarks.Font = new Font("Segoe UI", 9.5F);
            txtRemarks.Location = new Point(22, 458);
            txtRemarks.Size = new Size(598, 26);

            btnConfirmBook.BackColor = navy;
            btnConfirmBook.Cursor = Cursors.Hand;
            btnConfirmBook.FlatAppearance.BorderSize = 0;
            btnConfirmBook.FlatStyle = FlatStyle.Flat;
            btnConfirmBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmBook.ForeColor = Color.White;
            btnConfirmBook.Location = new Point(22, 498);
            btnConfirmBook.Size = new Size(148, 38);
            btnConfirmBook.Text = "Confirm details";
            btnConfirmBook.UseVisualStyleBackColor = false;

            //
            // pnlDeleteBookCard (Lower Left)
            //
            pnlDeleteBookCard.BackColor = Color.White;
            pnlDeleteBookCard.Controls.Add(btnConfirmDeletion);
            pnlDeleteBookCard.Controls.Add(txtDeleteIsbn);
            pnlDeleteBookCard.Controls.Add(lblDeleteIsbnCaption);
            pnlDeleteBookCard.Controls.Add(txtDeleteTitle);
            pnlDeleteBookCard.Controls.Add(lblDeleteTitleCaption);
            pnlDeleteBookCard.Controls.Add(lblDeleteBookSub);
            pnlDeleteBookCard.Controls.Add(lblDeleteBookHeader);
            pnlDeleteBookCard.Location = new Point(36, 598);
            pnlDeleteBookCard.Name = "pnlDeleteBookCard";
            pnlDeleteBookCard.Size = new Size(312, 276);

            lblDeleteBookHeader.AutoSize = true;
            lblDeleteBookHeader.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            lblDeleteBookHeader.ForeColor = navy;
            lblDeleteBookHeader.Location = new Point(20, 20);
            lblDeleteBookHeader.Text = "Delete book";

            lblDeleteBookSub.AutoSize = true;
            lblDeleteBookSub.Font = new Font("Segoe UI", 8.25F);
            lblDeleteBookSub.ForeColor = capColor;
            lblDeleteBookSub.Location = new Point(20, 46);
            lblDeleteBookSub.Text = "For obsolete books. Shows \"not found\" if missing.";

            lblDeleteTitleCaption.AutoSize = true;
            lblDeleteTitleCaption.Font = capFont;
            lblDeleteTitleCaption.ForeColor = capColor;
            lblDeleteTitleCaption.Location = new Point(20, 74);
            lblDeleteTitleCaption.Text = "TITLE";

            txtDeleteTitle.BorderStyle = BorderStyle.FixedSingle;
            txtDeleteTitle.Font = new Font("Segoe UI", 9F);
            txtDeleteTitle.Location = new Point(20, 92);
            txtDeleteTitle.Size = new Size(272, 26);

            lblDeleteIsbnCaption.AutoSize = true;
            lblDeleteIsbnCaption.Font = capFont;
            lblDeleteIsbnCaption.ForeColor = capColor;
            lblDeleteIsbnCaption.Location = new Point(20, 128);
            lblDeleteIsbnCaption.Text = "ISBN";

            txtDeleteIsbn.BorderStyle = BorderStyle.FixedSingle;
            txtDeleteIsbn.Font = new Font("Segoe UI", 9F);
            txtDeleteIsbn.Location = new Point(20, 146);
            txtDeleteIsbn.Size = new Size(272, 26);

            btnConfirmDeletion.BackColor = dangerRed;
            btnConfirmDeletion.Cursor = Cursors.Hand;
            btnConfirmDeletion.FlatAppearance.BorderSize = 0;
            btnConfirmDeletion.FlatStyle = FlatStyle.Flat;
            btnConfirmDeletion.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmDeletion.ForeColor = Color.White;
            btnConfirmDeletion.Location = new Point(20, 192);
            btnConfirmDeletion.Size = new Size(134, 38);
            btnConfirmDeletion.Text = "Confirm deletion";
            btnConfirmDeletion.UseVisualStyleBackColor = false;

            //
            // pnlThesisCard (Lower Middle)
            //
            pnlThesisCard.BackColor = Color.White;
            pnlThesisCard.Controls.Add(btnRemoveThesis);
            pnlThesisCard.Controls.Add(btnSaveThesis);
            pnlThesisCard.Controls.Add(btnUploadThesisFile);
            pnlThesisCard.Controls.Add(txtThesisAbstract);
            pnlThesisCard.Controls.Add(lblThesisAbstractCaption);
            pnlThesisCard.Controls.Add(txtThesisTitle);
            pnlThesisCard.Controls.Add(lblThesisTitleCaption);
            pnlThesisCard.Controls.Add(lblThesisHeader);
            pnlThesisCard.Location = new Point(366, 598);
            pnlThesisCard.Name = "pnlThesisCard";
            pnlThesisCard.Size = new Size(312, 336);

            lblThesisHeader.AutoSize = true;
            lblThesisHeader.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            lblThesisHeader.ForeColor = navy;
            lblThesisHeader.Location = new Point(20, 20);
            lblThesisHeader.Text = "Thesis";

            lblThesisTitleCaption.AutoSize = true;
            lblThesisTitleCaption.Font = capFont;
            lblThesisTitleCaption.ForeColor = capColor;
            lblThesisTitleCaption.Location = new Point(20, 52);
            lblThesisTitleCaption.Text = "TITLE";

            txtThesisTitle.BorderStyle = BorderStyle.FixedSingle;
            txtThesisTitle.Font = new Font("Segoe UI", 9F);
            txtThesisTitle.Location = new Point(20, 70);
            txtThesisTitle.Size = new Size(272, 26);

            lblThesisAbstractCaption.AutoSize = true;
            lblThesisAbstractCaption.Font = capFont;
            lblThesisAbstractCaption.ForeColor = capColor;
            lblThesisAbstractCaption.Location = new Point(20, 106);
            lblThesisAbstractCaption.Text = "ABSTRACT";

            txtThesisAbstract.BorderStyle = BorderStyle.FixedSingle;
            txtThesisAbstract.Font = new Font("Segoe UI", 9F);
            txtThesisAbstract.Location = new Point(20, 124);
            txtThesisAbstract.Multiline = true;
            txtThesisAbstract.Size = new Size(272, 54);

            btnUploadThesisFile.BackColor = Color.White;
            btnUploadThesisFile.Cursor = Cursors.Hand;
            btnUploadThesisFile.FlatAppearance.BorderColor = navy;
            btnUploadThesisFile.FlatAppearance.BorderSize = 1;
            btnUploadThesisFile.FlatStyle = FlatStyle.Flat;
            btnUploadThesisFile.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnUploadThesisFile.ForeColor = navy;
            btnUploadThesisFile.Location = new Point(20, 190);
            btnUploadThesisFile.Size = new Size(272, 34);
            btnUploadThesisFile.Text = "Upload file";
            btnUploadThesisFile.UseVisualStyleBackColor = false;

            btnSaveThesis.BackColor = navy;
            btnSaveThesis.Cursor = Cursors.Hand;
            btnSaveThesis.FlatAppearance.BorderSize = 0;
            btnSaveThesis.FlatStyle = FlatStyle.Flat;
            btnSaveThesis.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSaveThesis.ForeColor = Color.White;
            btnSaveThesis.Location = new Point(20, 234);
            btnSaveThesis.Size = new Size(272, 36);
            btnSaveThesis.Text = "Save thesis";
            btnSaveThesis.UseVisualStyleBackColor = false;

            btnRemoveThesis.BackColor = Color.White;
            btnRemoveThesis.Cursor = Cursors.Hand;
            btnRemoveThesis.FlatAppearance.BorderColor = dangerRed;
            btnRemoveThesis.FlatAppearance.BorderSize = 1;
            btnRemoveThesis.FlatStyle = FlatStyle.Flat;
            btnRemoveThesis.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRemoveThesis.ForeColor = dangerRed;
            btnRemoveThesis.Location = new Point(20, 280);
            btnRemoveThesis.Size = new Size(132, 34);
            btnRemoveThesis.Text = "Remove thesis...";
            btnRemoveThesis.UseVisualStyleBackColor = false;

            //
            // pnlActivityCard (Right Top)
            //
            pnlActivityCard.BackColor = Color.White;
            pnlActivityCard.Controls.Add(lblSeeFullLog);
            pnlActivityCard.Controls.Add(lblActivityBody);
            pnlActivityCard.Controls.Add(lblActivityHeader);
            pnlActivityCard.Location = new Point(698, 20);
            pnlActivityCard.Name = "pnlActivityCard";
            pnlActivityCard.Size = new Size(310, 326);

            lblActivityHeader.AutoSize = true;
            lblActivityHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblActivityHeader.ForeColor = navy;
            lblActivityHeader.Location = new Point(20, 20);
            lblActivityHeader.Text = "Recent activity";

            lblActivityBody.Font = new Font("Segoe UI", 8.5F);
            lblActivityBody.ForeColor = Color.FromArgb(65, 78, 98);
            lblActivityBody.Location = new Point(20, 56);
            lblActivityBody.Size = new Size(270, 210);
            lblActivityBody.Text =
                "Added book \"Cloud Computing\"\r\njMandac · 10:31 AM · BOOK_ADDED\r\n\r\n" +
                "Uploaded thesis \"IoT Irrigation\"\r\nbCarpio · 9:50 AM · THESIS_UPLOADED\r\n\r\n" +
                "Archived book ISBN 978-0-00-000412-3\r\nadmin · Yesterday · BOOK_ARCHIVED\r\n\r\n" +
                "Approved request #0412\r\nmreyes · Yesterday · REQUEST_APPROVED";

            lblSeeFullLog.AutoSize = true;
            lblSeeFullLog.Cursor = Cursors.Hand;
            lblSeeFullLog.Font = new Font("Segoe UI", 8.5F, FontStyle.Underline);
            lblSeeFullLog.ForeColor = navy;
            lblSeeFullLog.Location = new Point(20, 286);
            lblSeeFullLog.Text = "See full activity log";

            //
            // pnlAssistantsCard (Right Bottom)
            //
            pnlAssistantsCard.BackColor = Color.White;
            pnlAssistantsCard.Controls.Add(lblAssistantsBody);
            pnlAssistantsCard.Controls.Add(lblAssistantsHeader);
            pnlAssistantsCard.Location = new Point(698, 366);
            pnlAssistantsCard.Name = "pnlAssistantsCard";
            pnlAssistantsCard.Size = new Size(310, 146);

            lblAssistantsHeader.AutoSize = true;
            lblAssistantsHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAssistantsHeader.ForeColor = navy;
            lblAssistantsHeader.Location = new Point(20, 20);
            lblAssistantsHeader.Text = "Student assistants";

            lblAssistantsBody.AutoSize = true;
            lblAssistantsBody.Font = new Font("Segoe UI", 8.5F);
            lblAssistantsBody.ForeColor = capColor;
            lblAssistantsBody.Location = new Point(20, 56);
            lblAssistantsBody.MaximumSize = new Size(270, 0);
            lblAssistantsBody.Text = "Limited to roles assigned by an admin. Catalog edits need Librarian or above.";

            //
            // ucManageBooksThesis
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlAssistantsCard);
            Controls.Add(pnlActivityCard);
            Controls.Add(pnlThesisCard);
            Controls.Add(pnlDeleteBookCard);
            Controls.Add(pnlAddBookCard);
            Name = "ucManageBooksThesis";
            Size = new Size(1048, 960);

            pnlAddBookCard.ResumeLayout(false);
            pnlAddBookCard.PerformLayout();
            pnlDeleteBookCard.ResumeLayout(false);
            pnlDeleteBookCard.PerformLayout();
            pnlThesisCard.ResumeLayout(false);
            pnlThesisCard.PerformLayout();
            pnlActivityCard.ResumeLayout(false);
            pnlActivityCard.PerformLayout();
            pnlAssistantsCard.ResumeLayout(false);
            pnlAssistantsCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAddBookCard;
        private Label lblAddBookHeader;
        private Label lblTitleCaption;
        private TextBox txtTitle;
        private Label lblAuthorCaption;
        private TextBox txtAuthor;
        private Label lblSynopsisCaption;
        private TextBox txtSynopsis;
        private Label lblIsbnCaption;
        private TextBox txtIsbn;
        private Button btnScanWithCamera;
        private Label lblSourceCaption;
        private ComboBox cmbAcquisitionSource;
        private Label lblCatalogCaption;
        private Label lblAccessionCaption;
        private TextBox txtAccessionNo;
        private Label lblDateReceivedCaption;
        private TextBox txtDateReceived;
        private Label lblCallNoCaption;
        private TextBox txtCallNumber;
        private Label lblEditionCaption;
        private TextBox txtEdition;
        private Label lblVolumesCaption;
        private TextBox txtVolumes;
        private Label lblPagesCaption;
        private TextBox txtPages;
        private Label lblPublisherCaption;
        private TextBox txtPublisher;
        private Label lblYearCaption;
        private TextBox txtYear;
        private Label lblCostCaption;
        private TextBox txtCost;
        private Label lblRemarksCaption;
        private TextBox txtRemarks;
        private Button btnConfirmBook;

        private Panel pnlDeleteBookCard;
        private Label lblDeleteBookHeader;
        private Label lblDeleteBookSub;
        private Label lblDeleteTitleCaption;
        private TextBox txtDeleteTitle;
        private Label lblDeleteIsbnCaption;
        private TextBox txtDeleteIsbn;
        private Button btnConfirmDeletion;

        private Panel pnlThesisCard;
        private Label lblThesisHeader;
        private Label lblThesisTitleCaption;
        private TextBox txtThesisTitle;
        private Label lblThesisAbstractCaption;
        private TextBox txtThesisAbstract;
        private Button btnUploadThesisFile;
        private Button btnSaveThesis;
        private Button btnRemoveThesis;

        private Panel pnlActivityCard;
        private Label lblActivityHeader;
        private Label lblActivityBody;
        private Label lblSeeFullLog;

        private Panel pnlAssistantsCard;
        private Label lblAssistantsHeader;
        private Label lblAssistantsBody;
    }
}