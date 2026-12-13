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

            pnlAddThesisCard = new Panel();
            lblAddThesisHeader = new Label();
            lblThesisTitleCaption = new Label();
            txtThesisTitle = new TextBox();
            lblThesisAbstractCaption = new Label();
            txtThesisAbstract = new TextBox();
            btnUploadThesisFile = new Button();
            lblThesisFileStatus = new Label();
            btnSaveThesis = new Button();

            pnlDeleteBookCard = new Panel();
            lblDeleteBookHeader = new Label();
            lblDeleteBookSub = new Label();
            lblDeleteTitleCaption = new Label();
            txtDeleteTitle = new TextBox();
            lblDeleteIsbnCaption = new Label();
            txtDeleteIsbn = new TextBox();
            btnConfirmDeletion = new Button();

            pnlRemoveThesisCard = new Panel();
            lblRemoveThesisHeader = new Label();
            lblRemoveThesisSub = new Label();
            lblRemoveThesisTitleCaption = new Label();
            txtRemoveThesisTitle = new TextBox();
            lblRemoveThesisCodeCaption = new Label();
            txtRemoveThesisCode = new TextBox();
            btnConfirmRemoveThesis = new Button();

            pnlAssistantsCard = new Panel();
            lblAssistantsHeader = new Label();
            lblAssistantsBody = new Label();

            pnlGuidelinesCard = new Panel();
            lblGuidelinesHeader = new Label();
            lblGuidelinesBody = new Label();

            pnlAddBookCard.SuspendLayout();
            pnlAddThesisCard.SuspendLayout();
            pnlDeleteBookCard.SuspendLayout();
            pnlRemoveThesisCard.SuspendLayout();
            pnlAssistantsCard.SuspendLayout();
            pnlGuidelinesCard.SuspendLayout();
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
            pnlAddBookCard.Location = new Point(28, 16);
            pnlAddBookCard.Name = "pnlAddBookCard";
            pnlAddBookCard.Size = new Size(492, 560);
            pnlAddBookCard.TabIndex = 0;

            lblAddBookHeader.AutoSize = true;
            lblAddBookHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAddBookHeader.ForeColor = navy;
            lblAddBookHeader.Location = new Point(20, 18);
            lblAddBookHeader.Name = "lblAddBookHeader";
            lblAddBookHeader.Text = "Add book";

            lblTitleCaption.AutoSize = true;
            lblTitleCaption.Font = capFont;
            lblTitleCaption.ForeColor = capColor;
            lblTitleCaption.Location = new Point(20, 52);
            lblTitleCaption.Name = "lblTitleCaption";
            lblTitleCaption.Text = "TITLE";

            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 9.25F);
            txtTitle.ForeColor = navy;
            txtTitle.Location = new Point(20, 70);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(220, 26);

            lblAuthorCaption.AutoSize = true;
            lblAuthorCaption.Font = capFont;
            lblAuthorCaption.ForeColor = capColor;
            lblAuthorCaption.Location = new Point(252, 52);
            lblAuthorCaption.Name = "lblAuthorCaption";
            lblAuthorCaption.Text = "AUTHOR";

            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Font = new Font("Segoe UI", 9.25F);
            txtAuthor.ForeColor = navy;
            txtAuthor.Location = new Point(252, 70);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(220, 26);

            lblSynopsisCaption.AutoSize = true;
            lblSynopsisCaption.Font = capFont;
            lblSynopsisCaption.ForeColor = capColor;
            lblSynopsisCaption.Location = new Point(20, 108);
            lblSynopsisCaption.Name = "lblSynopsisCaption";
            lblSynopsisCaption.Text = "SYNOPSIS";

            txtSynopsis.BorderStyle = BorderStyle.FixedSingle;
            txtSynopsis.Font = new Font("Segoe UI", 9.25F);
            txtSynopsis.ForeColor = navy;
            txtSynopsis.Location = new Point(20, 126);
            txtSynopsis.Multiline = true;
            txtSynopsis.Name = "txtSynopsis";
            txtSynopsis.Size = new Size(452, 52);

            lblIsbnCaption.AutoSize = true;
            lblIsbnCaption.Font = capFont;
            lblIsbnCaption.ForeColor = capColor;
            lblIsbnCaption.Location = new Point(20, 190);
            lblIsbnCaption.Name = "lblIsbnCaption";
            lblIsbnCaption.Text = "ISBN";

            txtIsbn.BorderStyle = BorderStyle.FixedSingle;
            txtIsbn.Font = new Font("Segoe UI", 9.25F);
            txtIsbn.ForeColor = navy;
            txtIsbn.Location = new Point(20, 208);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.PlaceholderText = "Scan or type";
            txtIsbn.Size = new Size(134, 28);

            btnScanWithCamera.BackColor = Color.White;
            btnScanWithCamera.Cursor = Cursors.Hand;
            btnScanWithCamera.FlatAppearance.BorderColor = navy;
            btnScanWithCamera.FlatAppearance.BorderSize = 1;
            btnScanWithCamera.FlatStyle = FlatStyle.Flat;
            btnScanWithCamera.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnScanWithCamera.ForeColor = navy;
            btnScanWithCamera.Location = new Point(162, 206);
            btnScanWithCamera.Name = "btnScanWithCamera";
            btnScanWithCamera.Size = new Size(156, 32);
            btnScanWithCamera.Text = "Scan with camera";
            btnScanWithCamera.UseVisualStyleBackColor = false;

            lblSourceCaption.AutoSize = true;
            lblSourceCaption.Font = capFont;
            lblSourceCaption.ForeColor = capColor;
            lblSourceCaption.Location = new Point(326, 190);
            lblSourceCaption.Name = "lblSourceCaption";
            lblSourceCaption.Text = "ACQUISITION SOURCE";

            cmbAcquisitionSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAcquisitionSource.FlatStyle = FlatStyle.Flat;
            cmbAcquisitionSource.Font = new Font("Segoe UI", 9F);
            cmbAcquisitionSource.ForeColor = navy;
            cmbAcquisitionSource.Items.AddRange(new object[] { "Purchase", "Donation", "Exchange" });
            cmbAcquisitionSource.SelectedIndex = 0;
            cmbAcquisitionSource.Location = new Point(326, 208);
            cmbAcquisitionSource.Name = "cmbAcquisitionSource";
            cmbAcquisitionSource.Size = new Size(146, 28);

            lblCatalogCaption.AutoSize = true;
            lblCatalogCaption.Font = capFont;
            lblCatalogCaption.ForeColor = capColor;
            lblCatalogCaption.Location = new Point(20, 250);
            lblCatalogCaption.Name = "lblCatalogCaption";
            lblCatalogCaption.Text = "CATALOG DATA";

            lblAccessionCaption.AutoSize = true;
            lblAccessionCaption.Font = capFont;
            lblAccessionCaption.ForeColor = capColor;
            lblAccessionCaption.Location = new Point(20, 268);
            lblAccessionCaption.Name = "lblAccessionCaption";
            lblAccessionCaption.Text = "ACCESSION NO.";

            txtAccessionNo.BorderStyle = BorderStyle.FixedSingle;
            txtAccessionNo.Font = new Font("Segoe UI", 9F);
            txtAccessionNo.ForeColor = navy;
            txtAccessionNo.Location = new Point(20, 286);
            txtAccessionNo.Name = "txtAccessionNo";
            txtAccessionNo.Size = new Size(106, 26);

            lblDateReceivedCaption.AutoSize = true;
            lblDateReceivedCaption.Font = capFont;
            lblDateReceivedCaption.ForeColor = capColor;
            lblDateReceivedCaption.Location = new Point(134, 268);
            lblDateReceivedCaption.Name = "lblDateReceivedCaption";
            lblDateReceivedCaption.Text = "DATE RECEIVED";

            txtDateReceived.BorderStyle = BorderStyle.FixedSingle;
            txtDateReceived.Font = new Font("Segoe UI", 9F);
            txtDateReceived.ForeColor = navy;
            txtDateReceived.Location = new Point(134, 286);
            txtDateReceived.Name = "txtDateReceived";
            txtDateReceived.Size = new Size(108, 26);

            lblCallNoCaption.AutoSize = true;
            lblCallNoCaption.Font = capFont;
            lblCallNoCaption.ForeColor = capColor;
            lblCallNoCaption.Location = new Point(250, 268);
            lblCallNoCaption.Name = "lblCallNoCaption";
            lblCallNoCaption.Text = "CALL NUMBER";

            txtCallNumber.BorderStyle = BorderStyle.FixedSingle;
            txtCallNumber.Font = new Font("Segoe UI", 9F);
            txtCallNumber.ForeColor = navy;
            txtCallNumber.Location = new Point(250, 286);
            txtCallNumber.Name = "txtCallNumber";
            txtCallNumber.Size = new Size(112, 26);

            lblEditionCaption.AutoSize = true;
            lblEditionCaption.Font = capFont;
            lblEditionCaption.ForeColor = capColor;
            lblEditionCaption.Location = new Point(370, 268);
            lblEditionCaption.Name = "lblEditionCaption";
            lblEditionCaption.Text = "EDITION";

            txtEdition.BorderStyle = BorderStyle.FixedSingle;
            txtEdition.Font = new Font("Segoe UI", 9F);
            txtEdition.ForeColor = navy;
            txtEdition.Location = new Point(370, 286);
            txtEdition.Name = "txtEdition";
            txtEdition.Size = new Size(102, 26);

            lblVolumesCaption.AutoSize = true;
            lblVolumesCaption.Font = capFont;
            lblVolumesCaption.ForeColor = capColor;
            lblVolumesCaption.Location = new Point(20, 324);
            lblVolumesCaption.Name = "lblVolumesCaption";
            lblVolumesCaption.Text = "VOLUMES";

            txtVolumes.BorderStyle = BorderStyle.FixedSingle;
            txtVolumes.Font = new Font("Segoe UI", 9F);
            txtVolumes.ForeColor = navy;
            txtVolumes.Location = new Point(20, 342);
            txtVolumes.Name = "txtVolumes";
            txtVolumes.Size = new Size(106, 26);

            lblPagesCaption.AutoSize = true;
            lblPagesCaption.Font = capFont;
            lblPagesCaption.ForeColor = capColor;
            lblPagesCaption.Location = new Point(134, 324);
            lblPagesCaption.Name = "lblPagesCaption";
            lblPagesCaption.Text = "PAGES";

            txtPages.BorderStyle = BorderStyle.FixedSingle;
            txtPages.Font = new Font("Segoe UI", 9F);
            txtPages.ForeColor = navy;
            txtPages.Location = new Point(134, 342);
            txtPages.Name = "txtPages";
            txtPages.Size = new Size(108, 26);

            lblPublisherCaption.AutoSize = true;
            lblPublisherCaption.Font = capFont;
            lblPublisherCaption.ForeColor = capColor;
            lblPublisherCaption.Location = new Point(250, 324);
            lblPublisherCaption.Name = "lblPublisherCaption";
            lblPublisherCaption.Text = "PUBLISHER";

            txtPublisher.BorderStyle = BorderStyle.FixedSingle;
            txtPublisher.Font = new Font("Segoe UI", 9F);
            txtPublisher.ForeColor = navy;
            txtPublisher.Location = new Point(250, 342);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(112, 26);

            lblYearCaption.AutoSize = true;
            lblYearCaption.Font = capFont;
            lblYearCaption.ForeColor = capColor;
            lblYearCaption.Location = new Point(370, 324);
            lblYearCaption.Name = "lblYearCaption";
            lblYearCaption.Text = "YEAR";

            txtYear.BorderStyle = BorderStyle.FixedSingle;
            txtYear.Font = new Font("Segoe UI", 9F);
            txtYear.ForeColor = navy;
            txtYear.Location = new Point(370, 342);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(102, 26);

            lblCostCaption.AutoSize = true;
            lblCostCaption.Font = capFont;
            lblCostCaption.ForeColor = capColor;
            lblCostCaption.Location = new Point(20, 380);
            lblCostCaption.Name = "lblCostCaption";
            lblCostCaption.Text = "COST";

            txtCost.BorderStyle = BorderStyle.FixedSingle;
            txtCost.Font = new Font("Segoe UI", 9.25F);
            txtCost.ForeColor = navy;
            txtCost.Location = new Point(20, 398);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(452, 26);

            lblRemarksCaption.AutoSize = true;
            lblRemarksCaption.Font = capFont;
            lblRemarksCaption.ForeColor = capColor;
            lblRemarksCaption.Location = new Point(20, 436);
            lblRemarksCaption.Name = "lblRemarksCaption";
            lblRemarksCaption.Text = "REMARKS";

            txtRemarks.BorderStyle = BorderStyle.FixedSingle;
            txtRemarks.Font = new Font("Segoe UI", 9.25F);
            txtRemarks.ForeColor = navy;
            txtRemarks.Location = new Point(20, 454);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(452, 26);

            btnConfirmBook.BackColor = navy;
            btnConfirmBook.Cursor = Cursors.Hand;
            btnConfirmBook.FlatAppearance.BorderSize = 0;
            btnConfirmBook.FlatStyle = FlatStyle.Flat;
            btnConfirmBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmBook.ForeColor = Color.White;
            btnConfirmBook.Location = new Point(20, 496);
            btnConfirmBook.Name = "btnConfirmBook";
            btnConfirmBook.Size = new Size(148, 38);
            btnConfirmBook.Text = "Confirm details";
            btnConfirmBook.UseVisualStyleBackColor = false;

            //
            // pnlAddThesisCard (Left Bottom — paired with Add book)
            //
            pnlAddThesisCard.BackColor = Color.White;
            pnlAddThesisCard.Controls.Add(btnSaveThesis);
            pnlAddThesisCard.Controls.Add(lblThesisFileStatus);
            pnlAddThesisCard.Controls.Add(btnUploadThesisFile);
            pnlAddThesisCard.Controls.Add(txtThesisAbstract);
            pnlAddThesisCard.Controls.Add(lblThesisAbstractCaption);
            pnlAddThesisCard.Controls.Add(txtThesisTitle);
            pnlAddThesisCard.Controls.Add(lblThesisTitleCaption);
            pnlAddThesisCard.Controls.Add(lblAddThesisHeader);
            pnlAddThesisCard.Location = new Point(28, 594);
            pnlAddThesisCard.Name = "pnlAddThesisCard";
            pnlAddThesisCard.Size = new Size(492, 316);
            pnlAddThesisCard.TabIndex = 1;

            lblAddThesisHeader.AutoSize = true;
            lblAddThesisHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAddThesisHeader.ForeColor = navy;
            lblAddThesisHeader.Location = new Point(20, 18);
            lblAddThesisHeader.Name = "lblAddThesisHeader";
            lblAddThesisHeader.Text = "Add thesis";

            lblThesisTitleCaption.AutoSize = true;
            lblThesisTitleCaption.Font = capFont;
            lblThesisTitleCaption.ForeColor = capColor;
            lblThesisTitleCaption.Location = new Point(20, 52);
            lblThesisTitleCaption.Name = "lblThesisTitleCaption";
            lblThesisTitleCaption.Text = "TITLE";

            txtThesisTitle.BorderStyle = BorderStyle.FixedSingle;
            txtThesisTitle.Font = new Font("Segoe UI", 9.25F);
            txtThesisTitle.ForeColor = navy;
            txtThesisTitle.Location = new Point(20, 70);
            txtThesisTitle.Name = "txtThesisTitle";
            txtThesisTitle.Size = new Size(452, 26);

            lblThesisAbstractCaption.AutoSize = true;
            lblThesisAbstractCaption.Font = capFont;
            lblThesisAbstractCaption.ForeColor = capColor;
            lblThesisAbstractCaption.Location = new Point(20, 108);
            lblThesisAbstractCaption.Name = "lblThesisAbstractCaption";
            lblThesisAbstractCaption.Text = "ABSTRACT";

            txtThesisAbstract.BorderStyle = BorderStyle.FixedSingle;
            txtThesisAbstract.Font = new Font("Segoe UI", 9.25F);
            txtThesisAbstract.ForeColor = navy;
            txtThesisAbstract.Location = new Point(20, 126);
            txtThesisAbstract.Multiline = true;
            txtThesisAbstract.Name = "txtThesisAbstract";
            txtThesisAbstract.Size = new Size(452, 54);

            btnUploadThesisFile.BackColor = Color.White;
            btnUploadThesisFile.Cursor = Cursors.Hand;
            btnUploadThesisFile.FlatAppearance.BorderColor = navy;
            btnUploadThesisFile.FlatAppearance.BorderSize = 1;
            btnUploadThesisFile.FlatStyle = FlatStyle.Flat;
            btnUploadThesisFile.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnUploadThesisFile.ForeColor = navy;
            btnUploadThesisFile.Location = new Point(20, 192);
            btnUploadThesisFile.Name = "btnUploadThesisFile";
            btnUploadThesisFile.Size = new Size(168, 34);
            btnUploadThesisFile.Text = "Upload file";
            btnUploadThesisFile.UseVisualStyleBackColor = false;

            lblThesisFileStatus.AutoSize = true;
            lblThesisFileStatus.Font = new Font("Segoe UI", 8.25F);
            lblThesisFileStatus.ForeColor = capColor;
            lblThesisFileStatus.Location = new Point(200, 200);
            lblThesisFileStatus.Name = "lblThesisFileStatus";
            lblThesisFileStatus.Text = "No file attached yet.";

            btnSaveThesis.BackColor = navy;
            btnSaveThesis.Cursor = Cursors.Hand;
            btnSaveThesis.FlatAppearance.BorderSize = 0;
            btnSaveThesis.FlatStyle = FlatStyle.Flat;
            btnSaveThesis.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSaveThesis.ForeColor = Color.White;
            btnSaveThesis.Location = new Point(20, 250);
            btnSaveThesis.Name = "btnSaveThesis";
            btnSaveThesis.Size = new Size(148, 38);
            btnSaveThesis.Text = "Save thesis";
            btnSaveThesis.UseVisualStyleBackColor = false;

            //
            // pnlDeleteBookCard (Middle Top — dedicated delete column)
            //
            pnlDeleteBookCard.BackColor = Color.White;
            pnlDeleteBookCard.Controls.Add(btnConfirmDeletion);
            pnlDeleteBookCard.Controls.Add(txtDeleteIsbn);
            pnlDeleteBookCard.Controls.Add(lblDeleteIsbnCaption);
            pnlDeleteBookCard.Controls.Add(txtDeleteTitle);
            pnlDeleteBookCard.Controls.Add(lblDeleteTitleCaption);
            pnlDeleteBookCard.Controls.Add(lblDeleteBookSub);
            pnlDeleteBookCard.Controls.Add(lblDeleteBookHeader);
            pnlDeleteBookCard.Location = new Point(538, 16);
            pnlDeleteBookCard.Name = "pnlDeleteBookCard";
            pnlDeleteBookCard.Size = new Size(340, 272);
            pnlDeleteBookCard.TabIndex = 2;

            lblDeleteBookHeader.AutoSize = true;
            lblDeleteBookHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblDeleteBookHeader.ForeColor = navy;
            lblDeleteBookHeader.Location = new Point(20, 18);
            lblDeleteBookHeader.Name = "lblDeleteBookHeader";
            lblDeleteBookHeader.Text = "Delete book";

            lblDeleteBookSub.AutoSize = true;
            lblDeleteBookSub.Font = new Font("Segoe UI", 8.25F);
            lblDeleteBookSub.ForeColor = capColor;
            lblDeleteBookSub.Location = new Point(20, 44);
            lblDeleteBookSub.MaximumSize = new Size(300, 0);
            lblDeleteBookSub.Name = "lblDeleteBookSub";
            lblDeleteBookSub.Text = "For obsolete books. Shows \"not found\" if missing.";

            lblDeleteTitleCaption.AutoSize = true;
            lblDeleteTitleCaption.Font = capFont;
            lblDeleteTitleCaption.ForeColor = capColor;
            lblDeleteTitleCaption.Location = new Point(20, 80);
            lblDeleteTitleCaption.Name = "lblDeleteTitleCaption";
            lblDeleteTitleCaption.Text = "TITLE";

            txtDeleteTitle.BorderStyle = BorderStyle.FixedSingle;
            txtDeleteTitle.Font = new Font("Segoe UI", 9.25F);
            txtDeleteTitle.ForeColor = navy;
            txtDeleteTitle.Location = new Point(20, 98);
            txtDeleteTitle.Name = "txtDeleteTitle";
            txtDeleteTitle.Size = new Size(300, 26);

            lblDeleteIsbnCaption.AutoSize = true;
            lblDeleteIsbnCaption.Font = capFont;
            lblDeleteIsbnCaption.ForeColor = capColor;
            lblDeleteIsbnCaption.Location = new Point(20, 134);
            lblDeleteIsbnCaption.Name = "lblDeleteIsbnCaption";
            lblDeleteIsbnCaption.Text = "ISBN";

            txtDeleteIsbn.BorderStyle = BorderStyle.FixedSingle;
            txtDeleteIsbn.Font = new Font("Segoe UI", 9.25F);
            txtDeleteIsbn.ForeColor = navy;
            txtDeleteIsbn.Location = new Point(20, 152);
            txtDeleteIsbn.Name = "txtDeleteIsbn";
            txtDeleteIsbn.Size = new Size(300, 26);

            btnConfirmDeletion.BackColor = dangerRed;
            btnConfirmDeletion.Cursor = Cursors.Hand;
            btnConfirmDeletion.FlatAppearance.BorderSize = 0;
            btnConfirmDeletion.FlatStyle = FlatStyle.Flat;
            btnConfirmDeletion.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmDeletion.ForeColor = Color.White;
            btnConfirmDeletion.Location = new Point(20, 198);
            btnConfirmDeletion.Name = "btnConfirmDeletion";
            btnConfirmDeletion.Size = new Size(148, 38);
            btnConfirmDeletion.Text = "Confirm deletion";
            btnConfirmDeletion.UseVisualStyleBackColor = false;

            //
            // pnlRemoveThesisCard (Middle Bottom — paired with Delete book)
            //
            pnlRemoveThesisCard.BackColor = Color.White;
            pnlRemoveThesisCard.Controls.Add(btnConfirmRemoveThesis);
            pnlRemoveThesisCard.Controls.Add(txtRemoveThesisCode);
            pnlRemoveThesisCard.Controls.Add(lblRemoveThesisCodeCaption);
            pnlRemoveThesisCard.Controls.Add(txtRemoveThesisTitle);
            pnlRemoveThesisCard.Controls.Add(lblRemoveThesisTitleCaption);
            pnlRemoveThesisCard.Controls.Add(lblRemoveThesisSub);
            pnlRemoveThesisCard.Controls.Add(lblRemoveThesisHeader);
            pnlRemoveThesisCard.Location = new Point(538, 306);
            pnlRemoveThesisCard.Name = "pnlRemoveThesisCard";
            pnlRemoveThesisCard.Size = new Size(340, 276);
            pnlRemoveThesisCard.TabIndex = 3;

            lblRemoveThesisHeader.AutoSize = true;
            lblRemoveThesisHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblRemoveThesisHeader.ForeColor = navy;
            lblRemoveThesisHeader.Location = new Point(20, 18);
            lblRemoveThesisHeader.Name = "lblRemoveThesisHeader";
            lblRemoveThesisHeader.Text = "Remove thesis";

            lblRemoveThesisSub.AutoSize = true;
            lblRemoveThesisSub.Font = new Font("Segoe UI", 8.25F);
            lblRemoveThesisSub.ForeColor = capColor;
            lblRemoveThesisSub.Location = new Point(20, 44);
            lblRemoveThesisSub.MaximumSize = new Size(300, 0);
            lblRemoveThesisSub.Name = "lblRemoveThesisSub";
            lblRemoveThesisSub.Text = "Archive or remove a thesis record by title or code.";

            lblRemoveThesisTitleCaption.AutoSize = true;
            lblRemoveThesisTitleCaption.Font = capFont;
            lblRemoveThesisTitleCaption.ForeColor = capColor;
            lblRemoveThesisTitleCaption.Location = new Point(20, 82);
            lblRemoveThesisTitleCaption.Name = "lblRemoveThesisTitleCaption";
            lblRemoveThesisTitleCaption.Text = "THESIS TITLE";

            txtRemoveThesisTitle.BorderStyle = BorderStyle.FixedSingle;
            txtRemoveThesisTitle.Font = new Font("Segoe UI", 9.25F);
            txtRemoveThesisTitle.ForeColor = navy;
            txtRemoveThesisTitle.Location = new Point(20, 100);
            txtRemoveThesisTitle.Name = "txtRemoveThesisTitle";
            txtRemoveThesisTitle.Size = new Size(300, 26);

            lblRemoveThesisCodeCaption.AutoSize = true;
            lblRemoveThesisCodeCaption.Font = capFont;
            lblRemoveThesisCodeCaption.ForeColor = capColor;
            lblRemoveThesisCodeCaption.Location = new Point(20, 136);
            lblRemoveThesisCodeCaption.Name = "lblRemoveThesisCodeCaption";
            lblRemoveThesisCodeCaption.Text = "ARCHIVE CODE (OPTIONAL)";

            txtRemoveThesisCode.BorderStyle = BorderStyle.FixedSingle;
            txtRemoveThesisCode.Font = new Font("Segoe UI", 9.25F);
            txtRemoveThesisCode.ForeColor = navy;
            txtRemoveThesisCode.Location = new Point(20, 154);
            txtRemoveThesisCode.Name = "txtRemoveThesisCode";
            txtRemoveThesisCode.Size = new Size(300, 26);

            btnConfirmRemoveThesis.BackColor = dangerRed;
            btnConfirmRemoveThesis.Cursor = Cursors.Hand;
            btnConfirmRemoveThesis.FlatAppearance.BorderSize = 0;
            btnConfirmRemoveThesis.FlatStyle = FlatStyle.Flat;
            btnConfirmRemoveThesis.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnConfirmRemoveThesis.ForeColor = Color.White;
            btnConfirmRemoveThesis.Location = new Point(20, 202);
            btnConfirmRemoveThesis.Name = "btnConfirmRemoveThesis";
            btnConfirmRemoveThesis.Size = new Size(148, 38);
            btnConfirmRemoveThesis.Text = "Remove thesis";
            btnConfirmRemoveThesis.UseVisualStyleBackColor = false;

            //
            // pnlAssistantsCard (Very Right Top)
            //
            pnlAssistantsCard.BackColor = Color.White;
            pnlAssistantsCard.Controls.Add(lblAssistantsBody);
            pnlAssistantsCard.Controls.Add(lblAssistantsHeader);
            pnlAssistantsCard.Location = new Point(896, 16);
            pnlAssistantsCard.Name = "pnlAssistantsCard";
            pnlAssistantsCard.Size = new Size(276, 156);
            pnlAssistantsCard.TabIndex = 4;

            lblAssistantsHeader.AutoSize = true;
            lblAssistantsHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblAssistantsHeader.ForeColor = navy;
            lblAssistantsHeader.Location = new Point(20, 18);
            lblAssistantsHeader.Name = "lblAssistantsHeader";
            lblAssistantsHeader.Text = "Student assistants";

            lblAssistantsBody.AutoSize = true;
            lblAssistantsBody.Font = new Font("Segoe UI", 8.5F);
            lblAssistantsBody.ForeColor = capColor;
            lblAssistantsBody.Location = new Point(20, 52);
            lblAssistantsBody.MaximumSize = new Size(236, 0);
            lblAssistantsBody.Name = "lblAssistantsBody";
            lblAssistantsBody.Text = "Limited to roles assigned by an admin. Catalog edits need Librarian or above.";

            //
            // pnlGuidelinesCard (Very Right Bottom)
            //
            pnlGuidelinesCard.BackColor = Color.White;
            pnlGuidelinesCard.Controls.Add(lblGuidelinesBody);
            pnlGuidelinesCard.Controls.Add(lblGuidelinesHeader);
            pnlGuidelinesCard.Location = new Point(896, 190);
            pnlGuidelinesCard.Name = "pnlGuidelinesCard";
            pnlGuidelinesCard.Size = new Size(276, 250);
            pnlGuidelinesCard.TabIndex = 5;

            lblGuidelinesHeader.AutoSize = true;
            lblGuidelinesHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblGuidelinesHeader.ForeColor = navy;
            lblGuidelinesHeader.Location = new Point(20, 18);
            lblGuidelinesHeader.Name = "lblGuidelinesHeader";
            lblGuidelinesHeader.Text = "Cataloging notes";

            lblGuidelinesBody.AutoSize = true;
            lblGuidelinesBody.Font = new Font("Segoe UI", 8.5F);
            lblGuidelinesBody.ForeColor = Color.FromArgb(65, 78, 98);
            lblGuidelinesBody.Location = new Point(20, 52);
            lblGuidelinesBody.MaximumSize = new Size(236, 0);
            lblGuidelinesBody.Name = "lblGuidelinesBody";
            lblGuidelinesBody.Text =
                "• Verify ISBN and accession number before confirming a book entry.\r\n\r\n" +
                "• Use Delete book or Remove thesis only for obsolete records.\r\n\r\n" +
                "• Audit trail entries are under the Activity Log tab.";

            //
            // ucManageBooksThesis
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlGuidelinesCard);
            Controls.Add(pnlAssistantsCard);
            Controls.Add(pnlRemoveThesisCard);
            Controls.Add(pnlDeleteBookCard);
            Controls.Add(pnlAddThesisCard);
            Controls.Add(pnlAddBookCard);
            Name = "ucManageBooksThesis";
            Size = new Size(1200, 930);

            pnlAddBookCard.ResumeLayout(false);
            pnlAddBookCard.PerformLayout();
            pnlAddThesisCard.ResumeLayout(false);
            pnlAddThesisCard.PerformLayout();
            pnlDeleteBookCard.ResumeLayout(false);
            pnlDeleteBookCard.PerformLayout();
            pnlRemoveThesisCard.ResumeLayout(false);
            pnlRemoveThesisCard.PerformLayout();
            pnlAssistantsCard.ResumeLayout(false);
            pnlAssistantsCard.PerformLayout();
            pnlGuidelinesCard.ResumeLayout(false);
            pnlGuidelinesCard.PerformLayout();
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

        private Panel pnlAddThesisCard;
        private Label lblAddThesisHeader;
        private Label lblThesisTitleCaption;
        private TextBox txtThesisTitle;
        private Label lblThesisAbstractCaption;
        private TextBox txtThesisAbstract;
        private Button btnUploadThesisFile;
        private Label lblThesisFileStatus;
        private Button btnSaveThesis;

        private Panel pnlDeleteBookCard;
        private Label lblDeleteBookHeader;
        private Label lblDeleteBookSub;
        private Label lblDeleteTitleCaption;
        private TextBox txtDeleteTitle;
        private Label lblDeleteIsbnCaption;
        private TextBox txtDeleteIsbn;
        private Button btnConfirmDeletion;

        private Panel pnlRemoveThesisCard;
        private Label lblRemoveThesisHeader;
        private Label lblRemoveThesisSub;
        private Label lblRemoveThesisTitleCaption;
        private TextBox txtRemoveThesisTitle;
        private Label lblRemoveThesisCodeCaption;
        private TextBox txtRemoveThesisCode;
        private Button btnConfirmRemoveThesis;

        private Panel pnlAssistantsCard;
        private Label lblAssistantsHeader;
        private Label lblAssistantsBody;

        private Panel pnlGuidelinesCard;
        private Label lblGuidelinesHeader;
        private Label lblGuidelinesBody;
    }
}