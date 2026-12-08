#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI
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
            lblPageTitle = new Label();
            pnlLookup = new Panel();
            lblLookupHeader = new Label();
            txtBookQuery = new TextBox();
            txtStudentNo = new TextBox();
            btnLookup = new Button();
            pnlReturnForm = new Panel();
            lblFormHeader = new Label();
            lblBookSummary = new Label();
            lblBorrowerSummary = new Label();
            lblLoanDates = new Label();
            txtNote = new TextBox();
            btnSubmitReturn = new Button();
            pnlInfo = new Panel();
            lblInfoHeader = new Label();
            lblInfoBody = new Label();

            pnlLookup.SuspendLayout();
            pnlReturnForm.SuspendLayout();
            pnlInfo.SuspendLayout();
            SuspendLayout();

            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPageTitle.Location = new Point(32, 28);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(146, 32);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Return Book";

            //
            // pnlLookup
            //
            pnlLookup.BackColor = Color.White;
            pnlLookup.BorderStyle = BorderStyle.FixedSingle;
            pnlLookup.Controls.Add(btnLookup);
            pnlLookup.Controls.Add(txtStudentNo);
            pnlLookup.Controls.Add(txtBookQuery);
            pnlLookup.Controls.Add(lblLookupHeader);
            pnlLookup.Location = new Point(32, 80);
            pnlLookup.Name = "pnlLookup";
            pnlLookup.Size = new Size(640, 115);
            pnlLookup.TabIndex = 1;

            //
            // lblLookupHeader
            //
            lblLookupHeader.AutoSize = true;
            lblLookupHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLookupHeader.Location = new Point(18, 16);
            lblLookupHeader.Name = "lblLookupHeader";
            lblLookupHeader.Size = new Size(118, 20);
            lblLookupHeader.TabIndex = 0;
            lblLookupHeader.Text = "1. Find Loan";

            //
            // txtBookQuery
            //
            txtBookQuery.BorderStyle = BorderStyle.FixedSingle;
            txtBookQuery.Font = new Font("Segoe UI", 10F);
            txtBookQuery.Location = new Point(18, 52);
            txtBookQuery.Name = "txtBookQuery";
            txtBookQuery.PlaceholderText = "Book Title / ISBN / Accession No.";
            txtBookQuery.Size = new Size(240, 25);
            txtBookQuery.TabIndex = 1;

            //
            // txtStudentNo
            //
            txtStudentNo.BorderStyle = BorderStyle.FixedSingle;
            txtStudentNo.Font = new Font("Segoe UI", 10F);
            txtStudentNo.Location = new Point(272, 52);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.PlaceholderText = "Student No.";
            txtStudentNo.Size = new Size(190, 25);
            txtStudentNo.TabIndex = 2;

            //
            // btnLookup
            //
            btnLookup.FlatStyle = FlatStyle.Flat;
            btnLookup.Font = new Font("Segoe UI", 9.5F);
            btnLookup.Location = new Point(478, 50);
            btnLookup.Name = "btnLookup";
            btnLookup.Size = new Size(140, 30);
            btnLookup.TabIndex = 3;
            btnLookup.Text = "Look up";

            //
            // pnlReturnForm
            //
            pnlReturnForm.BackColor = Color.White;
            pnlReturnForm.BorderStyle = BorderStyle.FixedSingle;
            pnlReturnForm.Controls.Add(btnSubmitReturn);
            pnlReturnForm.Controls.Add(txtNote);
            pnlReturnForm.Controls.Add(lblLoanDates);
            pnlReturnForm.Controls.Add(lblBorrowerSummary);
            pnlReturnForm.Controls.Add(lblBookSummary);
            pnlReturnForm.Controls.Add(lblFormHeader);
            pnlReturnForm.Location = new Point(32, 215);
            pnlReturnForm.Name = "pnlReturnForm";
            pnlReturnForm.Size = new Size(640, 255);
            pnlReturnForm.TabIndex = 2;

            //
            // lblFormHeader
            //
            lblFormHeader.AutoSize = true;
            lblFormHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormHeader.Location = new Point(18, 16);
            lblFormHeader.Name = "lblFormHeader";
            lblFormHeader.Size = new Size(196, 20);
            lblFormHeader.TabIndex = 0;
            lblFormHeader.Text = "2. Return Request Details";

            //
            // lblBookSummary
            //
            lblBookSummary.AutoSize = true;
            lblBookSummary.Font = new Font("Segoe UI", 9.5F);
            lblBookSummary.ForeColor = Color.DimGray;
            lblBookSummary.Location = new Point(18, 52);
            lblBookSummary.Name = "lblBookSummary";
            lblBookSummary.Size = new Size(161, 17);
            lblBookSummary.TabIndex = 1;
            lblBookSummary.Text = "[ Book Title / ISBN / Section ]";

            //
            // lblBorrowerSummary
            //
            lblBorrowerSummary.AutoSize = true;
            lblBorrowerSummary.Font = new Font("Segoe UI", 9.5F);
            lblBorrowerSummary.ForeColor = Color.DimGray;
            lblBorrowerSummary.Location = new Point(18, 78);
            lblBorrowerSummary.Name = "lblBorrowerSummary";
            lblBorrowerSummary.Size = new Size(189, 17);
            lblBorrowerSummary.TabIndex = 2;
            lblBorrowerSummary.Text = "[ Borrower Name / Student No. ]";

            //
            // lblLoanDates
            //
            lblLoanDates.AutoSize = true;
            lblLoanDates.Font = new Font("Segoe UI", 9.5F);
            lblLoanDates.ForeColor = Color.DimGray;
            lblLoanDates.Location = new Point(18, 104);
            lblLoanDates.Name = "lblLoanDates";
            lblLoanDates.Size = new Size(218, 17);
            lblLoanDates.TabIndex = 3;
            lblLoanDates.Text = "[ Borrowed Date / Due Date / Status ]";

            //
            // txtNote
            //
            txtNote.BorderStyle = BorderStyle.FixedSingle;
            txtNote.Font = new Font("Segoe UI", 9.5F);
            txtNote.Location = new Point(18, 142);
            txtNote.Name = "txtNote";
            txtNote.PlaceholderText = "Optional note for librarian";
            txtNote.Size = new Size(600, 24);
            txtNote.TabIndex = 4;

            //
            // btnSubmitReturn
            //
            btnSubmitReturn.FlatStyle = FlatStyle.Flat;
            btnSubmitReturn.Font = new Font("Segoe UI", 9.5F);
            btnSubmitReturn.Location = new Point(18, 188);
            btnSubmitReturn.Name = "btnSubmitReturn";
            btnSubmitReturn.Size = new Size(180, 34);
            btnSubmitReturn.TabIndex = 5;
            btnSubmitReturn.Text = "Submit Return Request";

            //
            // pnlInfo
            //
            pnlInfo.BackColor = Color.White;
            pnlInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlInfo.Controls.Add(lblInfoBody);
            pnlInfo.Controls.Add(lblInfoHeader);
            pnlInfo.Location = new Point(692, 80);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(300, 210);
            pnlInfo.TabIndex = 3;

            //
            // lblInfoHeader
            //
            lblInfoHeader.AutoSize = true;
            lblInfoHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfoHeader.Location = new Point(18, 16);
            lblInfoHeader.Name = "lblInfoHeader";
            lblInfoHeader.Size = new Size(146, 20);
            lblInfoHeader.TabIndex = 0;
            lblInfoHeader.Text = "What Happens Next";

            //
            // lblInfoBody
            //
            lblInfoBody.Font = new Font("Segoe UI", 9F);
            lblInfoBody.ForeColor = Color.DimGray;
            lblInfoBody.Location = new Point(18, 50);
            lblInfoBody.Name = "lblInfoBody";
            lblInfoBody.Size = new Size(264, 140);
            lblInfoBody.TabIndex = 1;
            lblInfoBody.Text = "1. Request stays pending until accepted.\r\n\r\n2. Librarian checks book condition.\r\n\r\n3. Fines or credit changes apply on approval.";

            //
            // ucReturn
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(pnlInfo);
            Controls.Add(pnlReturnForm);
            Controls.Add(pnlLookup);
            Controls.Add(lblPageTitle);
            Name = "ucReturn";
            Size = new Size(1030, 720);
            pnlLookup.ResumeLayout(false);
            pnlLookup.PerformLayout();
            pnlReturnForm.ResumeLayout(false);
            pnlReturnForm.PerformLayout();
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPageTitle;
        private Panel pnlLookup;
        private Label lblLookupHeader;
        private TextBox txtBookQuery;
        private TextBox txtStudentNo;
        private Button btnLookup;
        private Panel pnlReturnForm;
        private Label lblFormHeader;
        private Label lblBookSummary;
        private Label lblBorrowerSummary;
        private Label lblLoanDates;
        private TextBox txtNote;
        private Button btnSubmitReturn;
        private Panel pnlInfo;
        private Label lblInfoHeader;
        private Label lblInfoBody;
    }
}