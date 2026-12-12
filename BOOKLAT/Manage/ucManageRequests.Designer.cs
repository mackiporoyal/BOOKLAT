#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    partial class ucManageRequests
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
            pnlMainCard = new Panel();
            lblPendingHeader = new Label();
            btnFilterAll = new Button();
            btnFilterBorrow = new Button();
            btnFilterReturn = new Button();
            lblColId = new Label();
            lblColType = new Label();
            lblColStudent = new Label();
            lblColBook = new Label();
            lblColRequested = new Label();
            lblTableHeaderLine = new Label();
            pnlRow1 = new Panel();
            lblRow1Id = new Label();
            lblRow1Type = new Label();
            lblRow1Student = new Label();
            lblRow1Book = new Label();
            lblRow1Time = new Label();
            pnlRow2 = new Panel();
            lblRow2Id = new Label();
            lblRow2Type = new Label();
            lblRow2Student = new Label();
            lblRow2Book = new Label();
            lblRow2Time = new Label();
            pnlRow3 = new Panel();
            lblRow3Id = new Label();
            lblRow3Type = new Label();
            lblRow3Student = new Label();
            lblRow3Book = new Label();
            lblRow3Time = new Label();
            pnlRow4 = new Panel();
            lblRow4Id = new Label();
            lblRow4Type = new Label();
            lblRow4Student = new Label();
            lblRow4Book = new Label();
            lblRow4Time = new Label();
            lblReviewDivider = new Label();
            lblSelectedHeading = new Label();
            lblSelectedStudent = new Label();
            lblSelectedStudentMeta = new Label();
            lblSelectedBook = new Label();
            lblSelectedBookMeta = new Label();
            lblSelectedOverdue = new Label();
            lblConditionCaption = new Label();
            rdoGoodCondition = new RadioButton();
            rdoDamaged = new RadioButton();
            rdoLost = new RadioButton();
            lblFineCaption = new Label();
            lblFineValue = new Label();
            lblFineLine = new Label();
            lblCreditCaption = new Label();
            lblCreditValue = new Label();
            lblCreditLine = new Label();
            btnAcceptReturned = new Button();
            lblRejectReasonCaption = new Label();
            cmbRejectReason = new ComboBox();
            btnReject = new Button();
            lblFooterNote = new Label();
            pnlReportsCard = new Panel();
            lblReportsHeader = new Label();
            btnTotalHoldings = new Button();
            btnBorrowedVsAvailable = new Button();
            btnOverdueBooks = new Button();
            btnMostBorrowed = new Button();
            pnlFinesCard = new Panel();
            lblFinesHeader = new Label();
            lblFineItem1Title = new Label();
            lblFineItem1Sub = new Label();
            lblFineItem1Line = new Label();
            lblFineItem2Title = new Label();
            lblFineItem2Sub = new Label();
            lblFineItem2Line = new Label();

            pnlMainCard.SuspendLayout();
            pnlRow1.SuspendLayout();
            pnlRow2.SuspendLayout();
            pnlRow3.SuspendLayout();
            pnlRow4.SuspendLayout();
            pnlReportsCard.SuspendLayout();
            pnlFinesCard.SuspendLayout();
            SuspendLayout();

            //
            // pnlMainCard
            //
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(lblFooterNote);
            pnlMainCard.Controls.Add(btnReject);
            pnlMainCard.Controls.Add(cmbRejectReason);
            pnlMainCard.Controls.Add(lblRejectReasonCaption);
            pnlMainCard.Controls.Add(btnAcceptReturned);
            pnlMainCard.Controls.Add(lblCreditLine);
            pnlMainCard.Controls.Add(lblCreditValue);
            pnlMainCard.Controls.Add(lblCreditCaption);
            pnlMainCard.Controls.Add(lblFineLine);
            pnlMainCard.Controls.Add(lblFineValue);
            pnlMainCard.Controls.Add(lblFineCaption);
            pnlMainCard.Controls.Add(rdoLost);
            pnlMainCard.Controls.Add(rdoDamaged);
            pnlMainCard.Controls.Add(rdoGoodCondition);
            pnlMainCard.Controls.Add(lblConditionCaption);
            pnlMainCard.Controls.Add(lblSelectedOverdue);
            pnlMainCard.Controls.Add(lblSelectedBookMeta);
            pnlMainCard.Controls.Add(lblSelectedBook);
            pnlMainCard.Controls.Add(lblSelectedStudentMeta);
            pnlMainCard.Controls.Add(lblSelectedStudent);
            pnlMainCard.Controls.Add(lblSelectedHeading);
            pnlMainCard.Controls.Add(lblReviewDivider);
            pnlMainCard.Controls.Add(pnlRow4);
            pnlMainCard.Controls.Add(pnlRow3);
            pnlMainCard.Controls.Add(pnlRow2);
            pnlMainCard.Controls.Add(pnlRow1);
            pnlMainCard.Controls.Add(lblTableHeaderLine);
            pnlMainCard.Controls.Add(lblColRequested);
            pnlMainCard.Controls.Add(lblColBook);
            pnlMainCard.Controls.Add(lblColStudent);
            pnlMainCard.Controls.Add(lblColType);
            pnlMainCard.Controls.Add(lblColId);
            pnlMainCard.Controls.Add(btnFilterReturn);
            pnlMainCard.Controls.Add(btnFilterBorrow);
            pnlMainCard.Controls.Add(btnFilterAll);
            pnlMainCard.Controls.Add(lblPendingHeader);
            pnlMainCard.Location = new Point(36, 20);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(642, 756);
            pnlMainCard.TabIndex = 0;

            //
            // lblPendingHeader
            //
            lblPendingHeader.AutoSize = true;
            lblPendingHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblPendingHeader.ForeColor = Color.FromArgb(16, 35, 72);
            lblPendingHeader.Location = new Point(22, 20);
            lblPendingHeader.Name = "lblPendingHeader";
            lblPendingHeader.Size = new Size(165, 21);
            lblPendingHeader.TabIndex = 0;
            lblPendingHeader.Text = "Pending requests";

            //
            // Filter Buttons
            //
            btnFilterAll.BackColor = Color.FromArgb(16, 35, 72);
            btnFilterAll.Cursor = Cursors.Hand;
            btnFilterAll.FlatAppearance.BorderSize = 0;
            btnFilterAll.FlatStyle = FlatStyle.Flat;
            btnFilterAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFilterAll.ForeColor = Color.White;
            btnFilterAll.Location = new Point(22, 54);
            btnFilterAll.Name = "btnFilterAll";
            btnFilterAll.Size = new Size(118, 36);
            btnFilterAll.TabIndex = 1;
            btnFilterAll.Text = "All 4";
            btnFilterAll.UseMnemonic = false;
            btnFilterAll.UseVisualStyleBackColor = false;

            btnFilterBorrow.BackColor = Color.White;
            btnFilterBorrow.Cursor = Cursors.Hand;
            btnFilterBorrow.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnFilterBorrow.FlatAppearance.BorderSize = 1;
            btnFilterBorrow.FlatStyle = FlatStyle.Flat;
            btnFilterBorrow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFilterBorrow.ForeColor = Color.FromArgb(16, 35, 72);
            btnFilterBorrow.Location = new Point(150, 54);
            btnFilterBorrow.Name = "btnFilterBorrow";
            btnFilterBorrow.Size = new Size(118, 36);
            btnFilterBorrow.TabIndex = 2;
            btnFilterBorrow.Text = "Borrow 2";
            btnFilterBorrow.UseMnemonic = false;
            btnFilterBorrow.UseVisualStyleBackColor = false;

            btnFilterReturn.BackColor = Color.White;
            btnFilterReturn.Cursor = Cursors.Hand;
            btnFilterReturn.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnFilterReturn.FlatAppearance.BorderSize = 1;
            btnFilterReturn.FlatStyle = FlatStyle.Flat;
            btnFilterReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFilterReturn.ForeColor = Color.FromArgb(16, 35, 72);
            btnFilterReturn.Location = new Point(22, 100);
            btnFilterReturn.Name = "btnFilterReturn";
            btnFilterReturn.Size = new Size(246, 36);
            btnFilterReturn.TabIndex = 3;
            btnFilterReturn.Text = "Return 2";
            btnFilterReturn.UseMnemonic = false;
            btnFilterReturn.UseVisualStyleBackColor = false;

            //
            // Table Headers
            //
            Font headerColFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Color colMuted = Color.FromArgb(95, 108, 128);

            lblColId.AutoSize = true;
            lblColId.Font = headerColFont;
            lblColId.ForeColor = colMuted;
            lblColId.Location = new Point(24, 158);
            lblColId.Name = "lblColId";
            lblColId.Text = "#";

            lblColType.AutoSize = true;
            lblColType.Font = headerColFont;
            lblColType.ForeColor = colMuted;
            lblColType.Location = new Point(78, 158);
            lblColType.Name = "lblColType";
            lblColType.Text = "TYPE";

            lblColStudent.AutoSize = true;
            lblColStudent.Font = headerColFont;
            lblColStudent.ForeColor = colMuted;
            lblColStudent.Location = new Point(176, 158);
            lblColStudent.Name = "lblColStudent";
            lblColStudent.Text = "STUDENT";

            lblColBook.AutoSize = true;
            lblColBook.Font = headerColFont;
            lblColBook.ForeColor = colMuted;
            lblColBook.Location = new Point(342, 158);
            lblColBook.Name = "lblColBook";
            lblColBook.Text = "BOOK";

            lblColRequested.AutoSize = true;
            lblColRequested.Font = headerColFont;
            lblColRequested.ForeColor = colMuted;
            lblColRequested.Location = new Point(544, 158);
            lblColRequested.Name = "lblColRequested";
            lblColRequested.Text = "REQUESTED";

            lblTableHeaderLine.BackColor = Color.FromArgb(226, 220, 208);
            lblTableHeaderLine.Location = new Point(22, 178);
            lblTableHeaderLine.Name = "lblTableHeaderLine";
            lblTableHeaderLine.Size = new Size(598, 1);

            //
            // Row 1 (0413 Borrow)
            //
            pnlRow1.BackColor = Color.White;
            pnlRow1.Controls.Add(lblRow1Time);
            pnlRow1.Controls.Add(lblRow1Book);
            pnlRow1.Controls.Add(lblRow1Student);
            pnlRow1.Controls.Add(lblRow1Type);
            pnlRow1.Controls.Add(lblRow1Id);
            pnlRow1.Cursor = Cursors.Hand;
            pnlRow1.Location = new Point(22, 180);
            pnlRow1.Name = "pnlRow1";
            pnlRow1.Size = new Size(598, 38);

            lblRow1Id.AutoSize = true;
            lblRow1Id.Font = new Font("Segoe UI", 8.75F);
            lblRow1Id.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow1Id.Location = new Point(2, 11);
            lblRow1Id.Name = "lblRow1Id";
            lblRow1Id.Text = "0413";

            lblRow1Type.AutoSize = true;
            lblRow1Type.BackColor = Color.FromArgb(234, 240, 250);
            lblRow1Type.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblRow1Type.ForeColor = Color.FromArgb(16, 35, 72);
            lblRow1Type.Location = new Point(56, 9);
            lblRow1Type.Name = "lblRow1Type";
            lblRow1Type.Padding = new Padding(6, 2, 6, 2);
            lblRow1Type.Text = "Borrow";

            lblRow1Student.AutoSize = true;
            lblRow1Student.Font = new Font("Segoe UI", 8.75F);
            lblRow1Student.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow1Student.Location = new Point(154, 11);
            lblRow1Student.Name = "lblRow1Student";
            lblRow1Student.Text = "Juan Dela Cruz";

            lblRow1Book.AutoSize = true;
            lblRow1Book.Font = new Font("Segoe UI", 8.75F);
            lblRow1Book.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow1Book.Location = new Point(320, 11);
            lblRow1Book.Name = "lblRow1Book";
            lblRow1Book.Text = "Organic Chemistry";

            lblRow1Time.AutoSize = true;
            lblRow1Time.Font = new Font("Segoe UI", 8.75F);
            lblRow1Time.ForeColor = Color.FromArgb(75, 88, 110);
            lblRow1Time.Location = new Point(522, 11);
            lblRow1Time.Name = "lblRow1Time";
            lblRow1Time.Text = "10:05 AM";

            //
            // Row 2 (0414 Borrow)
            //
            pnlRow2.BackColor = Color.White;
            pnlRow2.Controls.Add(lblRow2Time);
            pnlRow2.Controls.Add(lblRow2Book);
            pnlRow2.Controls.Add(lblRow2Student);
            pnlRow2.Controls.Add(lblRow2Type);
            pnlRow2.Controls.Add(lblRow2Id);
            pnlRow2.Cursor = Cursors.Hand;
            pnlRow2.Location = new Point(22, 219);
            pnlRow2.Name = "pnlRow2";
            pnlRow2.Size = new Size(598, 38);

            lblRow2Id.AutoSize = true;
            lblRow2Id.Font = new Font("Segoe UI", 8.75F);
            lblRow2Id.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow2Id.Location = new Point(2, 11);
            lblRow2Id.Name = "lblRow2Id";
            lblRow2Id.Text = "0414";

            lblRow2Type.AutoSize = true;
            lblRow2Type.BackColor = Color.FromArgb(234, 240, 250);
            lblRow2Type.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblRow2Type.ForeColor = Color.FromArgb(16, 35, 72);
            lblRow2Type.Location = new Point(56, 9);
            lblRow2Type.Name = "lblRow2Type";
            lblRow2Type.Padding = new Padding(6, 2, 6, 2);
            lblRow2Type.Text = "Borrow";

            lblRow2Student.AutoSize = true;
            lblRow2Student.Font = new Font("Segoe UI", 8.75F);
            lblRow2Student.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow2Student.Location = new Point(154, 11);
            lblRow2Student.Name = "lblRow2Student";
            lblRow2Student.Text = "Maria Lopez";

            lblRow2Book.AutoSize = true;
            lblRow2Book.Font = new Font("Segoe UI", 8.75F);
            lblRow2Book.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow2Book.Location = new Point(320, 11);
            lblRow2Book.Name = "lblRow2Book";
            lblRow2Book.Text = "Web Development";

            lblRow2Time.AutoSize = true;
            lblRow2Time.Font = new Font("Segoe UI", 8.75F);
            lblRow2Time.ForeColor = Color.FromArgb(75, 88, 110);
            lblRow2Time.Location = new Point(522, 11);
            lblRow2Time.Name = "lblRow2Time";
            lblRow2Time.Text = "10:22 AM";

            //
            // Row 3 (0416 Return - selected highlight)
            //
            pnlRow3.BackColor = Color.FromArgb(236, 241, 249);
            pnlRow3.Controls.Add(lblRow3Time);
            pnlRow3.Controls.Add(lblRow3Book);
            pnlRow3.Controls.Add(lblRow3Student);
            pnlRow3.Controls.Add(lblRow3Type);
            pnlRow3.Controls.Add(lblRow3Id);
            pnlRow3.Cursor = Cursors.Hand;
            pnlRow3.Location = new Point(22, 258);
            pnlRow3.Name = "pnlRow3";
            pnlRow3.Size = new Size(598, 38);

            lblRow3Id.AutoSize = true;
            lblRow3Id.Font = new Font("Segoe UI", 8.75F);
            lblRow3Id.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow3Id.Location = new Point(2, 11);
            lblRow3Id.Name = "lblRow3Id";
            lblRow3Id.Text = "0416";

            lblRow3Type.AutoSize = true;
            lblRow3Type.BackColor = Color.FromArgb(245, 184, 0);
            lblRow3Type.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblRow3Type.ForeColor = Color.FromArgb(16, 35, 72);
            lblRow3Type.Location = new Point(56, 9);
            lblRow3Type.Name = "lblRow3Type";
            lblRow3Type.Padding = new Padding(6, 2, 6, 2);
            lblRow3Type.Text = "Return";

            lblRow3Student.AutoSize = true;
            lblRow3Student.Font = new Font("Segoe UI", 8.75F);
            lblRow3Student.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow3Student.Location = new Point(154, 11);
            lblRow3Student.Name = "lblRow3Student";
            lblRow3Student.Text = "Juan Dela Cruz";

            lblRow3Book.AutoSize = true;
            lblRow3Book.Font = new Font("Segoe UI", 8.75F);
            lblRow3Book.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow3Book.Location = new Point(320, 11);
            lblRow3Book.Name = "lblRow3Book";
            lblRow3Book.Text = "Physics for Scientists";

            lblRow3Time.AutoSize = true;
            lblRow3Time.Font = new Font("Segoe UI", 8.75F);
            lblRow3Time.ForeColor = Color.FromArgb(75, 88, 110);
            lblRow3Time.Location = new Point(522, 11);
            lblRow3Time.Name = "lblRow3Time";
            lblRow3Time.Text = "10:48 AM";

            //
            // Row 4 (0417 Return)
            //
            pnlRow4.BackColor = Color.White;
            pnlRow4.Controls.Add(lblRow4Time);
            pnlRow4.Controls.Add(lblRow4Book);
            pnlRow4.Controls.Add(lblRow4Student);
            pnlRow4.Controls.Add(lblRow4Type);
            pnlRow4.Controls.Add(lblRow4Id);
            pnlRow4.Cursor = Cursors.Hand;
            pnlRow4.Location = new Point(22, 297);
            pnlRow4.Name = "pnlRow4";
            pnlRow4.Size = new Size(598, 38);

            lblRow4Id.AutoSize = true;
            lblRow4Id.Font = new Font("Segoe UI", 8.75F);
            lblRow4Id.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow4Id.Location = new Point(2, 11);
            lblRow4Id.Name = "lblRow4Id";
            lblRow4Id.Text = "0417";

            lblRow4Type.AutoSize = true;
            lblRow4Type.BackColor = Color.FromArgb(245, 184, 0);
            lblRow4Type.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblRow4Type.ForeColor = Color.FromArgb(16, 35, 72);
            lblRow4Type.Location = new Point(56, 9);
            lblRow4Type.Name = "lblRow4Type";
            lblRow4Type.Padding = new Padding(6, 2, 6, 2);
            lblRow4Type.Text = "Return";

            lblRow4Student.AutoSize = true;
            lblRow4Student.Font = new Font("Segoe UI", 8.75F);
            lblRow4Student.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow4Student.Location = new Point(154, 11);
            lblRow4Student.Name = "lblRow4Student";
            lblRow4Student.Text = "Ana Cruz";

            lblRow4Book.AutoSize = true;
            lblRow4Book.Font = new Font("Segoe UI", 8.75F);
            lblRow4Book.ForeColor = Color.FromArgb(40, 52, 72);
            lblRow4Book.Location = new Point(320, 11);
            lblRow4Book.Name = "lblRow4Book";
            lblRow4Book.Text = "Astronomy";

            lblRow4Time.AutoSize = true;
            lblRow4Time.Font = new Font("Segoe UI", 8.75F);
            lblRow4Time.ForeColor = Color.FromArgb(75, 88, 110);
            lblRow4Time.Location = new Point(522, 11);
            lblRow4Time.Name = "lblRow4Time";
            lblRow4Time.Text = "11:02 AM";

            //
            // Divider & Selected Request Review
            //
            lblReviewDivider.BackColor = Color.FromArgb(16, 35, 72);
            lblReviewDivider.Location = new Point(22, 354);
            lblReviewDivider.Name = "lblReviewDivider";
            lblReviewDivider.Size = new Size(598, 2);

            lblSelectedHeading.AutoSize = true;
            lblSelectedHeading.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblSelectedHeading.ForeColor = colMuted;
            lblSelectedHeading.Location = new Point(22, 370);
            lblSelectedHeading.Name = "lblSelectedHeading";
            lblSelectedHeading.Text = "RETURN REQUEST #0416";

            lblSelectedStudent.AutoSize = true;
            lblSelectedStudent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSelectedStudent.ForeColor = Color.FromArgb(16, 35, 72);
            lblSelectedStudent.Location = new Point(22, 390);
            lblSelectedStudent.Name = "lblSelectedStudent";
            lblSelectedStudent.Text = "Juan Dela Cruz";

            lblSelectedStudentMeta.AutoSize = true;
            lblSelectedStudentMeta.Font = new Font("Segoe UI", 8.75F);
            lblSelectedStudentMeta.ForeColor = Color.FromArgb(75, 88, 110);
            lblSelectedStudentMeta.Location = new Point(22, 410);
            lblSelectedStudentMeta.Name = "lblSelectedStudentMeta";
            lblSelectedStudentMeta.Text = "2026-00123 · Credit 92";

            lblSelectedBook.AutoSize = true;
            lblSelectedBook.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSelectedBook.ForeColor = Color.FromArgb(16, 35, 72);
            lblSelectedBook.Location = new Point(296, 390);
            lblSelectedBook.Name = "lblSelectedBook";
            lblSelectedBook.Text = "Physics for Scientists";

            lblSelectedBookMeta.AutoSize = true;
            lblSelectedBookMeta.Font = new Font("Segoe UI", 8.75F);
            lblSelectedBookMeta.ForeColor = Color.FromArgb(75, 88, 110);
            lblSelectedBookMeta.Location = new Point(296, 410);
            lblSelectedBookMeta.Name = "lblSelectedBookMeta";
            lblSelectedBookMeta.Text = "ACC-2026-0142 · Due Dec 5";

            lblSelectedOverdue.AutoSize = true;
            lblSelectedOverdue.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblSelectedOverdue.ForeColor = Color.FromArgb(185, 38, 38);
            lblSelectedOverdue.Location = new Point(296, 430);
            lblSelectedOverdue.Name = "lblSelectedOverdue";
            lblSelectedOverdue.Text = "2 days overdue";

            //
            // Condition on Return
            //
            lblConditionCaption.AutoSize = true;
            lblConditionCaption.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblConditionCaption.ForeColor = colMuted;
            lblConditionCaption.Location = new Point(22, 464);
            lblConditionCaption.Name = "lblConditionCaption";
            lblConditionCaption.Text = "CONDITION ON RETURN";

            rdoGoodCondition.AutoSize = true;
            rdoGoodCondition.Checked = true;
            rdoGoodCondition.Font = new Font("Segoe UI", 9F);
            rdoGoodCondition.ForeColor = Color.FromArgb(16, 35, 72);
            rdoGoodCondition.Location = new Point(22, 484);
            rdoGoodCondition.Name = "rdoGoodCondition";
            rdoGoodCondition.Text = "Good condition";

            rdoDamaged.AutoSize = true;
            rdoDamaged.Font = new Font("Segoe UI", 9F);
            rdoDamaged.ForeColor = Color.FromArgb(16, 35, 72);
            rdoDamaged.Location = new Point(242, 484);
            rdoDamaged.Name = "rdoDamaged";
            rdoDamaged.Text = "Damaged";

            rdoLost.AutoSize = true;
            rdoLost.Font = new Font("Segoe UI", 9F);
            rdoLost.ForeColor = Color.FromArgb(16, 35, 72);
            rdoLost.Location = new Point(352, 484);
            rdoLost.Name = "rdoLost";
            rdoLost.Text = "Lost";

            //
            // Fine & Credit Lines
            //
            lblFineCaption.AutoSize = true;
            lblFineCaption.Font = new Font("Segoe UI", 8.75F);
            lblFineCaption.ForeColor = Color.FromArgb(75, 88, 110);
            lblFineCaption.Location = new Point(22, 520);
            lblFineCaption.Name = "lblFineCaption";
            lblFineCaption.Text = "Overdue fine (2 days)";

            lblFineValue.AutoSize = true;
            lblFineValue.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblFineValue.ForeColor = Color.FromArgb(185, 38, 38);
            lblFineValue.Location = new Point(312, 520);
            lblFineValue.Name = "lblFineValue";
            lblFineValue.Text = "₱20.00";

            lblFineLine.BackColor = Color.FromArgb(236, 232, 224);
            lblFineLine.Location = new Point(22, 544);
            lblFineLine.Name = "lblFineLine";
            lblFineLine.Size = new Size(598, 1);

            lblCreditCaption.AutoSize = true;
            lblCreditCaption.Font = new Font("Segoe UI", 8.75F);
            lblCreditCaption.ForeColor = Color.FromArgb(75, 88, 110);
            lblCreditCaption.Location = new Point(22, 558);
            lblCreditCaption.Name = "lblCreditCaption";
            lblCreditCaption.Text = "Credit score";

            lblCreditValue.AutoSize = true;
            lblCreditValue.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblCreditValue.ForeColor = Color.FromArgb(16, 35, 72);
            lblCreditValue.Location = new Point(312, 558);
            lblCreditValue.Name = "lblCreditValue";
            lblCreditValue.Text = "92 → 87 (-5 pts)";

            lblCreditLine.BackColor = Color.FromArgb(236, 232, 224);
            lblCreditLine.Location = new Point(22, 582);
            lblCreditLine.Name = "lblCreditLine";
            lblCreditLine.Size = new Size(598, 1);

            //
            // Accept, Reject Reason & Reject Actions
            //
            btnAcceptReturned.BackColor = Color.FromArgb(24, 128, 68);
            btnAcceptReturned.Cursor = Cursors.Hand;
            btnAcceptReturned.FlatAppearance.BorderSize = 0;
            btnAcceptReturned.FlatStyle = FlatStyle.Flat;
            btnAcceptReturned.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAcceptReturned.ForeColor = Color.White;
            btnAcceptReturned.Location = new Point(22, 620);
            btnAcceptReturned.Name = "btnAcceptReturned";
            btnAcceptReturned.Size = new Size(202, 42);
            btnAcceptReturned.TabIndex = 10;
            btnAcceptReturned.Text = "Accept as returned";
            btnAcceptReturned.UseVisualStyleBackColor = false;

            lblRejectReasonCaption.AutoSize = true;
            lblRejectReasonCaption.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblRejectReasonCaption.ForeColor = colMuted;
            lblRejectReasonCaption.Location = new Point(236, 598);
            lblRejectReasonCaption.Name = "lblRejectReasonCaption";
            lblRejectReasonCaption.Text = "REJECT REASON";

            cmbRejectReason.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRejectReason.FlatStyle = FlatStyle.Flat;
            cmbRejectReason.Font = new Font("Segoe UI", 8.75F);
            cmbRejectReason.ForeColor = Color.FromArgb(16, 35, 72);
            cmbRejectReason.Items.AddRange(new object[]
            {
                "Book not received",
                "Wrong copy / accession mismatch",
                "Duplicate request"
            });
            cmbRejectReason.SelectedIndex = 0;
            cmbRejectReason.Location = new Point(236, 620);
            cmbRejectReason.Name = "cmbRejectReason";
            cmbRejectReason.Size = new Size(184, 24);
            cmbRejectReason.TabIndex = 11;

            btnReject.BackColor = Color.FromArgb(182, 34, 24);
            btnReject.Cursor = Cursors.Hand;
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(432, 620);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(188, 42);
            btnReject.TabIndex = 12;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;

            lblFooterNote.AutoSize = true;
            lblFooterNote.Font = new Font("Segoe UI", 8.25F);
            lblFooterNote.ForeColor = colMuted;
            lblFooterNote.Location = new Point(22, 676);
            lblFooterNote.Name = "lblFooterNote";
            lblFooterNote.Text = "The book is only marked returned once accepted here. The student is notified.";

            //
            // pnlReportsCard (Right Top)
            //
            pnlReportsCard.BackColor = Color.White;
            pnlReportsCard.Controls.Add(btnMostBorrowed);
            pnlReportsCard.Controls.Add(btnOverdueBooks);
            pnlReportsCard.Controls.Add(btnBorrowedVsAvailable);
            pnlReportsCard.Controls.Add(btnTotalHoldings);
            pnlReportsCard.Controls.Add(lblReportsHeader);
            pnlReportsCard.Location = new Point(698, 20);
            pnlReportsCard.Name = "pnlReportsCard";
            pnlReportsCard.Size = new Size(310, 266);
            pnlReportsCard.TabIndex = 1;

            lblReportsHeader.AutoSize = true;
            lblReportsHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblReportsHeader.ForeColor = Color.FromArgb(16, 35, 72);
            lblReportsHeader.Location = new Point(20, 20);
            lblReportsHeader.Name = "lblReportsHeader";
            lblReportsHeader.Text = "Reports";

            btnTotalHoldings.BackColor = Color.White;
            btnTotalHoldings.Cursor = Cursors.Hand;
            btnTotalHoldings.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnTotalHoldings.FlatAppearance.BorderSize = 1;
            btnTotalHoldings.FlatStyle = FlatStyle.Flat;
            btnTotalHoldings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTotalHoldings.ForeColor = Color.FromArgb(16, 35, 72);
            btnTotalHoldings.Location = new Point(20, 56);
            btnTotalHoldings.Name = "btnTotalHoldings";
            btnTotalHoldings.Size = new Size(270, 40);
            btnTotalHoldings.Text = "Total holdings";
            btnTotalHoldings.UseVisualStyleBackColor = false;

            btnBorrowedVsAvailable.BackColor = Color.White;
            btnBorrowedVsAvailable.Cursor = Cursors.Hand;
            btnBorrowedVsAvailable.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnBorrowedVsAvailable.FlatAppearance.BorderSize = 1;
            btnBorrowedVsAvailable.FlatStyle = FlatStyle.Flat;
            btnBorrowedVsAvailable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBorrowedVsAvailable.ForeColor = Color.FromArgb(16, 35, 72);
            btnBorrowedVsAvailable.Location = new Point(20, 106);
            btnBorrowedVsAvailable.Name = "btnBorrowedVsAvailable";
            btnBorrowedVsAvailable.Size = new Size(270, 40);
            btnBorrowedVsAvailable.Text = "Borrowed vs available";
            btnBorrowedVsAvailable.UseVisualStyleBackColor = false;

            btnOverdueBooks.BackColor = Color.White;
            btnOverdueBooks.Cursor = Cursors.Hand;
            btnOverdueBooks.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnOverdueBooks.FlatAppearance.BorderSize = 1;
            btnOverdueBooks.FlatStyle = FlatStyle.Flat;
            btnOverdueBooks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOverdueBooks.ForeColor = Color.FromArgb(16, 35, 72);
            btnOverdueBooks.Location = new Point(20, 156);
            btnOverdueBooks.Name = "btnOverdueBooks";
            btnOverdueBooks.Size = new Size(270, 40);
            btnOverdueBooks.Text = "Overdue books";
            btnOverdueBooks.UseVisualStyleBackColor = false;

            btnMostBorrowed.BackColor = Color.White;
            btnMostBorrowed.Cursor = Cursors.Hand;
            btnMostBorrowed.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            btnMostBorrowed.FlatAppearance.BorderSize = 1;
            btnMostBorrowed.FlatStyle = FlatStyle.Flat;
            btnMostBorrowed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMostBorrowed.ForeColor = Color.FromArgb(16, 35, 72);
            btnMostBorrowed.Location = new Point(20, 206);
            btnMostBorrowed.Name = "btnMostBorrowed";
            btnMostBorrowed.Size = new Size(270, 40);
            btnMostBorrowed.Text = "Most borrowed";
            btnMostBorrowed.UseVisualStyleBackColor = false;

            //
            // pnlFinesCard (Right Bottom)
            //
            pnlFinesCard.BackColor = Color.White;
            pnlFinesCard.Controls.Add(lblFineItem2Line);
            pnlFinesCard.Controls.Add(lblFineItem2Sub);
            pnlFinesCard.Controls.Add(lblFineItem2Title);
            pnlFinesCard.Controls.Add(lblFineItem1Line);
            pnlFinesCard.Controls.Add(lblFineItem1Sub);
            pnlFinesCard.Controls.Add(lblFineItem1Title);
            pnlFinesCard.Controls.Add(lblFinesHeader);
            pnlFinesCard.Location = new Point(698, 306);
            pnlFinesCard.Name = "pnlFinesCard";
            pnlFinesCard.Size = new Size(310, 214);
            pnlFinesCard.TabIndex = 2;

            lblFinesHeader.AutoSize = true;
            lblFinesHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblFinesHeader.ForeColor = Color.FromArgb(16, 35, 72);
            lblFinesHeader.Location = new Point(20, 20);
            lblFinesHeader.Name = "lblFinesHeader";
            lblFinesHeader.Text = "Unpaid fines";

            lblFineItem1Title.AutoSize = true;
            lblFineItem1Title.Font = new Font("Segoe UI", 8.75F);
            lblFineItem1Title.ForeColor = Color.FromArgb(40, 52, 72);
            lblFineItem1Title.Location = new Point(20, 58);
            lblFineItem1Title.Name = "lblFineItem1Title";
            lblFineItem1Title.Text = "Juan Dela Cruz · ₱20.00";

            lblFineItem1Sub.AutoSize = true;
            lblFineItem1Sub.Font = new Font("Segoe UI", 8F);
            lblFineItem1Sub.ForeColor = colMuted;
            lblFineItem1Sub.Location = new Point(20, 78);
            lblFineItem1Sub.Name = "lblFineItem1Sub";
            lblFineItem1Sub.Text = "Overdue · Settle · Waive";

            lblFineItem1Line.BackColor = Color.FromArgb(236, 232, 224);
            lblFineItem1Line.Location = new Point(20, 106);
            lblFineItem1Line.Name = "lblFineItem1Line";
            lblFineItem1Line.Size = new Size(270, 1);

            lblFineItem2Title.AutoSize = true;
            lblFineItem2Title.Font = new Font("Segoe UI", 8.75F);
            lblFineItem2Title.ForeColor = Color.FromArgb(40, 52, 72);
            lblFineItem2Title.Location = new Point(20, 122);
            lblFineItem2Title.Name = "lblFineItem2Title";
            lblFineItem2Title.Text = "Ana Cruz · ₱150.00";

            lblFineItem2Sub.AutoSize = true;
            lblFineItem2Sub.Font = new Font("Segoe UI", 8F);
            lblFineItem2Sub.ForeColor = colMuted;
            lblFineItem2Sub.Location = new Point(20, 142);
            lblFineItem2Sub.Name = "lblFineItem2Sub";
            lblFineItem2Sub.Text = "Damaged · Settle · Waive";

            lblFineItem2Line.BackColor = Color.FromArgb(236, 232, 224);
            lblFineItem2Line.Location = new Point(20, 170);
            lblFineItem2Line.Name = "lblFineItem2Line";
            lblFineItem2Line.Size = new Size(270, 1);

            //
            // ucManageRequests
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 246, 238);
            Controls.Add(pnlFinesCard);
            Controls.Add(pnlReportsCard);
            Controls.Add(pnlMainCard);
            Name = "ucManageRequests";
            Size = new Size(1048, 800);

            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            pnlRow1.ResumeLayout(false);
            pnlRow1.PerformLayout();
            pnlRow2.ResumeLayout(false);
            pnlRow2.PerformLayout();
            pnlRow3.ResumeLayout(false);
            pnlRow3.PerformLayout();
            pnlRow4.ResumeLayout(false);
            pnlRow4.PerformLayout();
            pnlReportsCard.ResumeLayout(false);
            pnlReportsCard.PerformLayout();
            pnlFinesCard.ResumeLayout(false);
            pnlFinesCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblPendingHeader;
        private Button btnFilterAll;
        private Button btnFilterBorrow;
        private Button btnFilterReturn;
        private Label lblColId;
        private Label lblColType;
        private Label lblColStudent;
        private Label lblColBook;
        private Label lblColRequested;
        private Label lblTableHeaderLine;
        private Panel pnlRow1;
        private Label lblRow1Id;
        private Label lblRow1Type;
        private Label lblRow1Student;
        private Label lblRow1Book;
        private Label lblRow1Time;
        private Panel pnlRow2;
        private Label lblRow2Id;
        private Label lblRow2Type;
        private Label lblRow2Student;
        private Label lblRow2Book;
        private Label lblRow2Time;
        private Panel pnlRow3;
        private Label lblRow3Id;
        private Label lblRow3Type;
        private Label lblRow3Student;
        private Label lblRow3Book;
        private Label lblRow3Time;
        private Panel pnlRow4;
        private Label lblRow4Id;
        private Label lblRow4Type;
        private Label lblRow4Student;
        private Label lblRow4Book;
        private Label lblRow4Time;
        private Label lblReviewDivider;
        private Label lblSelectedHeading;
        private Label lblSelectedStudent;
        private Label lblSelectedStudentMeta;
        private Label lblSelectedBook;
        private Label lblSelectedBookMeta;
        private Label lblSelectedOverdue;
        private Label lblConditionCaption;
        private RadioButton rdoGoodCondition;
        private RadioButton rdoDamaged;
        private RadioButton rdoLost;
        private Label lblFineCaption;
        private Label lblFineValue;
        private Label lblFineLine;
        private Label lblCreditCaption;
        private Label lblCreditValue;
        private Label lblCreditLine;
        private Button btnAcceptReturned;
        private Label lblRejectReasonCaption;
        private ComboBox cmbRejectReason;
        private Button btnReject;
        private Label lblFooterNote;
        private Panel pnlReportsCard;
        private Label lblReportsHeader;
        private Button btnTotalHoldings;
        private Button btnBorrowedVsAvailable;
        private Button btnOverdueBooks;
        private Button btnMostBorrowed;
        private Panel pnlFinesCard;
        private Label lblFinesHeader;
        private Label lblFineItem1Title;
        private Label lblFineItem1Sub;
        private Label lblFineItem1Line;
        private Label lblFineItem2Title;
        private Label lblFineItem2Sub;
        private Label lblFineItem2Line;
    }
}