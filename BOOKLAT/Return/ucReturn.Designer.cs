#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Return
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
            pnlHeader = new Panel();
            lblEyebrow = new Label();
            lblPageTitle = new Label();

            pnlFindLoansCard = new Panel();
            lblFindLoansHeader = new Label();
            lblStudentNoCaption = new Label();
            txtStudentNo = new TextBox();
            lblFilterCaption = new Label();
            txtFilterQuery = new TextBox();
            btnLookup = new Button();
            lblStudentSummary = new Label();

            pnlChooseBooksCard = new Panel();
            lblChooseBooksHeader = new Label();

            pnlBookRow1 = new Panel();
            chkBook1 = new CheckBox();
            lblBook1Title = new Label();
            lblBook1Meta = new Label();
            lblBook1Due = new Label();
            lblBook1Status = new Label();
            lblBook1Divider = new Label();

            pnlBookRow2 = new Panel();
            chkBook2 = new CheckBox();
            lblBook2Title = new Label();
            lblBook2Meta = new Label();
            lblBook2Due = new Label();
            lblBook2Status = new Label();
            lblBook2Divider = new Label();

            pnlBookRow3 = new Panel();
            chkBook3 = new CheckBox();
            lblBook3Title = new Label();
            lblBook3Meta = new Label();
            lblBook3Due = new Label();
            lblBook3Status = new Label();

            lblNoteCaption = new Label();
            txtLibrarianNote = new TextBox();
            lblReturnInstruction = new Label();
            btnSubmitReturn = new Button();

            pnlRequestStatusCard = new Panel();
            lblRequestStatusHeader = new Label();
            lblStep1 = new Label();
            lblStep2 = new Label();
            lblStep3 = new Label();

            pnlWhatNextCard = new Panel();
            lblWhatNextHeader = new Label();
            lblWhatNext1Title = new Label();
            lblWhatNext1Sub = new Label();
            lblWhatNextDivider1 = new Label();
            lblWhatNext2Title = new Label();
            lblWhatNext2Sub = new Label();
            lblWhatNextDivider2 = new Label();
            lblWhatNext3Title = new Label();
            lblWhatNext3Sub = new Label();

            pnlMyRequestsCard = new Panel();
            lblMyRequestsHeader = new Label();
            lblReqHistory1Title = new Label();
            lblReqHistory1Sub = new Label();
            lblReqHistoryDivider1 = new Label();
            lblReqHistory2Title = new Label();
            lblReqHistory2Sub = new Label();
            lblReqHistoryDivider2 = new Label();
            lblReqHistory3Title = new Label();
            lblReqHistory3Sub = new Label();

            pnlHeader.SuspendLayout();
            pnlFindLoansCard.SuspendLayout();
            pnlChooseBooksCard.SuspendLayout();
            pnlBookRow1.SuspendLayout();
            pnlBookRow2.SuspendLayout();
            pnlBookRow3.SuspendLayout();
            pnlRequestStatusCard.SuspendLayout();
            pnlWhatNextCard.SuspendLayout();
            pnlMyRequestsCard.SuspendLayout();
            SuspendLayout();

            Color navy = Color.FromArgb(16, 35, 72);
            Color cream = Color.FromArgb(250, 246, 238);
            Color gold = Color.FromArgb(245, 184, 0);
            Color muted = Color.FromArgb(95, 108, 128);
            Color lineGray = Color.FromArgb(236, 232, 224);
            Color greenText = Color.FromArgb(24, 128, 68);
            Color redText = Color.FromArgb(182, 34, 24);
            Font capFont = new Font("Segoe UI", 7.25F, FontStyle.Bold);

            //
            // pnlHeader
            //
            pnlHeader.BackColor = cream;
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(lblEyebrow);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1060, 86);

            lblEyebrow.AutoSize = true;
            lblEyebrow.Font = new Font("Segoe UI", 8.75F);
            lblEyebrow.ForeColor = muted;
            lblEyebrow.Location = new Point(36, 16);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.Text = "Circulation desk";

            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblPageTitle.ForeColor = navy;
            lblPageTitle.Location = new Point(34, 36);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Return book";

            //
            // pnlFindLoansCard (1 · Find your loans)
            //
            pnlFindLoansCard.BackColor = Color.White;
            pnlFindLoansCard.Controls.Add(lblStudentSummary);
            pnlFindLoansCard.Controls.Add(btnLookup);
            pnlFindLoansCard.Controls.Add(txtFilterQuery);
            pnlFindLoansCard.Controls.Add(lblFilterCaption);
            pnlFindLoansCard.Controls.Add(txtStudentNo);
            pnlFindLoansCard.Controls.Add(lblStudentNoCaption);
            pnlFindLoansCard.Controls.Add(lblFindLoansHeader);
            pnlFindLoansCard.Location = new Point(36, 94);
            pnlFindLoansCard.Name = "pnlFindLoansCard";
            pnlFindLoansCard.Size = new Size(654, 152);

            lblFindLoansHeader.AutoSize = true;
            lblFindLoansHeader.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblFindLoansHeader.ForeColor = navy;
            lblFindLoansHeader.Location = new Point(22, 18);
            lblFindLoansHeader.Name = "lblFindLoansHeader";
            lblFindLoansHeader.Text = "1 · Find your loans";

            lblStudentNoCaption.AutoSize = true;
            lblStudentNoCaption.Font = capFont;
            lblStudentNoCaption.ForeColor = muted;
            lblStudentNoCaption.Location = new Point(22, 52);
            lblStudentNoCaption.Name = "lblStudentNoCaption";
            lblStudentNoCaption.Text = "STUDENT NO.";

            txtStudentNo.BorderStyle = BorderStyle.FixedSingle;
            txtStudentNo.Font = new Font("Segoe UI", 9.5F);
            txtStudentNo.ForeColor = navy;
            txtStudentNo.Location = new Point(22, 70);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(164, 30);
            txtStudentNo.Text = "2026-00123";

            lblFilterCaption.AutoSize = true;
            lblFilterCaption.Font = capFont;
            lblFilterCaption.ForeColor = muted;
            lblFilterCaption.Location = new Point(198, 42);
            lblFilterCaption.MaximumSize = new Size(190, 0);
            lblFilterCaption.Name = "lblFilterCaption";
            lblFilterCaption.Text = "FILTER BY TITLE / ISBN (OPTIONAL)";

            txtFilterQuery.BorderStyle = BorderStyle.FixedSingle;
            txtFilterQuery.Font = new Font("Segoe UI", 9.5F);
            txtFilterQuery.ForeColor = navy;
            txtFilterQuery.Location = new Point(198, 70);
            txtFilterQuery.Name = "txtFilterQuery";
            txtFilterQuery.PlaceholderText = "Search your borrowed boo";
            txtFilterQuery.Size = new Size(192, 30);

            btnLookup.BackColor = navy;
            btnLookup.Cursor = Cursors.Hand;
            btnLookup.FlatAppearance.BorderSize = 0;
            btnLookup.FlatStyle = FlatStyle.Flat;
            btnLookup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLookup.ForeColor = Color.White;
            btnLookup.Location = new Point(402, 68);
            btnLookup.Name = "btnLookup";
            btnLookup.Size = new Size(230, 34);
            btnLookup.Text = "Look up";
            btnLookup.UseVisualStyleBackColor = false;

            lblStudentSummary.AutoSize = true;
            lblStudentSummary.Font = new Font("Segoe UI", 8.5F);
            lblStudentSummary.ForeColor = muted;
            lblStudentSummary.Location = new Point(22, 114);
            lblStudentSummary.Name = "lblStudentSummary";
            lblStudentSummary.Text = "Juan Dela Cruz · 3 books currently borrowed";

            //
            // pnlChooseBooksCard (2 · Choose the books you are returning)
            //
            pnlChooseBooksCard.BackColor = Color.White;
            pnlChooseBooksCard.Controls.Add(btnSubmitReturn);
            pnlChooseBooksCard.Controls.Add(lblReturnInstruction);
            pnlChooseBooksCard.Controls.Add(txtLibrarianNote);
            pnlChooseBooksCard.Controls.Add(lblNoteCaption);
            pnlChooseBooksCard.Controls.Add(pnlBookRow3);
            pnlChooseBooksCard.Controls.Add(pnlBookRow2);
            pnlChooseBooksCard.Controls.Add(pnlBookRow1);
            pnlChooseBooksCard.Controls.Add(lblChooseBooksHeader);
            pnlChooseBooksCard.Location = new Point(36, 264);
            pnlChooseBooksCard.Name = "pnlChooseBooksCard";
            pnlChooseBooksCard.Size = new Size(654, 424);

            lblChooseBooksHeader.AutoSize = true;
            lblChooseBooksHeader.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblChooseBooksHeader.ForeColor = navy;
            lblChooseBooksHeader.Location = new Point(22, 18);
            lblChooseBooksHeader.Name = "lblChooseBooksHeader";
            lblChooseBooksHeader.Text = "2 · Choose the books you are returning";

            // Row 1: Physics for Scientists (Checked, 2 days overdue)
            pnlBookRow1.BackColor = Color.White;
            pnlBookRow1.Controls.Add(lblBook1Divider);
            pnlBookRow1.Controls.Add(lblBook1Status);
            pnlBookRow1.Controls.Add(lblBook1Due);
            pnlBookRow1.Controls.Add(lblBook1Meta);
            pnlBookRow1.Controls.Add(lblBook1Title);
            pnlBookRow1.Controls.Add(chkBook1);
            pnlBookRow1.Location = new Point(22, 52);
            pnlBookRow1.Name = "pnlBookRow1";
            pnlBookRow1.Size = new Size(610, 62);

            chkBook1.AutoSize = true;
            chkBook1.Checked = true;
            chkBook1.Location = new Point(4, 14);
            chkBook1.Name = "chkBook1";
            chkBook1.Size = new Size(15, 14);

            lblBook1Title.AutoSize = true;
            lblBook1Title.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBook1Title.ForeColor = navy;
            lblBook1Title.Location = new Point(34, 6);
            lblBook1Title.Name = "lblBook1Title";
            lblBook1Title.Text = "Physics for Scientists";

            lblBook1Meta.AutoSize = true;
            lblBook1Meta.Font = new Font("Segoe UI", 8.25F);
            lblBook1Meta.ForeColor = muted;
            lblBook1Meta.Location = new Point(34, 27);
            lblBook1Meta.Name = "lblBook1Meta";
            lblBook1Meta.Text = "ACC-2026-0142 · Circulation";

            lblBook1Due.AutoSize = true;
            lblBook1Due.Font = new Font("Segoe UI", 8.25F);
            lblBook1Due.ForeColor = muted;
            lblBook1Due.Location = new Point(468, 12);
            lblBook1Due.Name = "lblBook1Due";
            lblBook1Due.Text = "Due Dec 5";

            lblBook1Status.AutoSize = true;
            lblBook1Status.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblBook1Status.ForeColor = redText;
            lblBook1Status.Location = new Point(526, 12);
            lblBook1Status.Name = "lblBook1Status";
            lblBook1Status.Text = "2 days overdue";

            lblBook1Divider.BackColor = lineGray;
            lblBook1Divider.Location = new Point(0, 58);
            lblBook1Divider.Name = "lblBook1Divider";
            lblBook1Divider.Size = new Size(610, 1);

            // Row 2: Database Systems (Unchecked, On time)
            pnlBookRow2.BackColor = Color.White;
            pnlBookRow2.Controls.Add(lblBook2Divider);
            pnlBookRow2.Controls.Add(lblBook2Status);
            pnlBookRow2.Controls.Add(lblBook2Due);
            pnlBookRow2.Controls.Add(lblBook2Meta);
            pnlBookRow2.Controls.Add(lblBook2Title);
            pnlBookRow2.Controls.Add(chkBook2);
            pnlBookRow2.Location = new Point(22, 116);
            pnlBookRow2.Name = "pnlBookRow2";
            pnlBookRow2.Size = new Size(610, 62);

            chkBook2.AutoSize = true;
            chkBook2.Location = new Point(4, 14);
            chkBook2.Name = "chkBook2";
            chkBook2.Size = new Size(15, 14);

            lblBook2Title.AutoSize = true;
            lblBook2Title.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBook2Title.ForeColor = navy;
            lblBook2Title.Location = new Point(34, 6);
            lblBook2Title.Name = "lblBook2Title";
            lblBook2Title.Text = "Database Systems";

            lblBook2Meta.AutoSize = true;
            lblBook2Meta.Font = new Font("Segoe UI", 8.25F);
            lblBook2Meta.ForeColor = muted;
            lblBook2Meta.Location = new Point(34, 27);
            lblBook2Meta.Name = "lblBook2Meta";
            lblBook2Meta.Text = "ACC-2026-0088 · Circulation";

            lblBook2Due.AutoSize = true;
            lblBook2Due.Font = new Font("Segoe UI", 8.25F);
            lblBook2Due.ForeColor = muted;
            lblBook2Due.Location = new Point(512, 12);
            lblBook2Due.Name = "lblBook2Due";
            lblBook2Due.Text = "Due Dec 9";

            lblBook2Status.AutoSize = true;
            lblBook2Status.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblBook2Status.ForeColor = greenText;
            lblBook2Status.Location = new Point(570, 12);
            lblBook2Status.Name = "lblBook2Status";
            lblBook2Status.Text = "On time";

            lblBook2Divider.BackColor = lineGray;
            lblBook2Divider.Location = new Point(0, 58);
            lblBook2Divider.Name = "lblBook2Divider";
            lblBook2Divider.Size = new Size(610, 1);

            // Row 3: Python Basics (Disabled/pending badge)
            pnlBookRow3.BackColor = Color.White;
            pnlBookRow3.Controls.Add(lblBook3Status);
            pnlBookRow3.Controls.Add(lblBook3Due);
            pnlBookRow3.Controls.Add(lblBook3Meta);
            pnlBookRow3.Controls.Add(lblBook3Title);
            pnlBookRow3.Controls.Add(chkBook3);
            pnlBookRow3.Location = new Point(22, 180);
            pnlBookRow3.Name = "pnlBookRow3";
            pnlBookRow3.Size = new Size(610, 58);

            chkBook3.AutoSize = true;
            chkBook3.Enabled = false;
            chkBook3.Location = new Point(4, 14);
            chkBook3.Name = "chkBook3";
            chkBook3.Size = new Size(15, 14);

            lblBook3Title.AutoSize = true;
            lblBook3Title.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBook3Title.ForeColor = Color.FromArgb(145, 155, 170);
            lblBook3Title.Location = new Point(34, 6);
            lblBook3Title.Name = "lblBook3Title";
            lblBook3Title.Text = "Python Basics";

            lblBook3Meta.AutoSize = true;
            lblBook3Meta.Font = new Font("Segoe UI", 8.25F);
            lblBook3Meta.ForeColor = Color.FromArgb(165, 172, 184);
            lblBook3Meta.Location = new Point(34, 27);
            lblBook3Meta.Name = "lblBook3Meta";
            lblBook3Meta.Text = "ACC-2026-0201 · Filipiniana";

            lblBook3Due.AutoSize = true;
            lblBook3Due.Font = new Font("Segoe UI", 8.25F);
            lblBook3Due.ForeColor = Color.FromArgb(165, 172, 184);
            lblBook3Due.Location = new Point(470, 12);
            lblBook3Due.Name = "lblBook3Due";
            lblBook3Due.Text = "Due Dec 6";

            lblBook3Status.AutoSize = true;
            lblBook3Status.BackColor = gold;
            lblBook3Status.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblBook3Status.ForeColor = navy;
            lblBook3Status.Location = new Point(526, 10);
            lblBook3Status.Name = "lblBook3Status";
            lblBook3Status.Padding = new Padding(6, 2, 6, 2);
            lblBook3Status.Text = "Return pending";

            // Note & Submit
            lblNoteCaption.AutoSize = true;
            lblNoteCaption.Font = capFont;
            lblNoteCaption.ForeColor = muted;
            lblNoteCaption.Location = new Point(22, 248);
            lblNoteCaption.Name = "lblNoteCaption";
            lblNoteCaption.Text = "NOTE FOR THE LIBRARIAN";

            txtLibrarianNote.BorderStyle = BorderStyle.FixedSingle;
            txtLibrarianNote.Font = new Font("Segoe UI", 9F);
            txtLibrarianNote.ForeColor = navy;
            txtLibrarianNote.Location = new Point(22, 266);
            txtLibrarianNote.Name = "txtLibrarianNote";
            txtLibrarianNote.PlaceholderText = "Optional";
            txtLibrarianNote.Size = new Size(610, 32);

            lblReturnInstruction.AutoSize = true;
            lblReturnInstruction.Font = new Font("Segoe UI", 8.25F);
            lblReturnInstruction.ForeColor = muted;
            lblReturnInstruction.Location = new Point(22, 306);
            lblReturnInstruction.Name = "lblReturnInstruction";
            lblReturnInstruction.Text = "Bring the selected books to the circulation desk. Each book becomes its own return request and is only\r\nrecorded once a librarian accepts it.";

            btnSubmitReturn.BackColor = navy;
            btnSubmitReturn.Cursor = Cursors.Hand;
            btnSubmitReturn.FlatAppearance.BorderSize = 0;
            btnSubmitReturn.FlatStyle = FlatStyle.Flat;
            btnSubmitReturn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSubmitReturn.ForeColor = Color.White;
            btnSubmitReturn.Location = new Point(22, 354);
            btnSubmitReturn.Name = "btnSubmitReturn";
            btnSubmitReturn.Size = new Size(196, 38);
            btnSubmitReturn.Text = "Submit return request (1 book)";
            btnSubmitReturn.UseVisualStyleBackColor = false;

            //
            // pnlRequestStatusCard (Bottom Left: Request status)
            //
            pnlRequestStatusCard.BackColor = Color.White;
            pnlRequestStatusCard.Controls.Add(lblStep3);
            pnlRequestStatusCard.Controls.Add(lblStep2);
            pnlRequestStatusCard.Controls.Add(lblStep1);
            pnlRequestStatusCard.Controls.Add(lblRequestStatusHeader);
            pnlRequestStatusCard.Location = new Point(36, 706);
            pnlRequestStatusCard.Name = "pnlRequestStatusCard";
            pnlRequestStatusCard.Size = new Size(654, 108);

            lblRequestStatusHeader.AutoSize = true;
            lblRequestStatusHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblRequestStatusHeader.ForeColor = navy;
            lblRequestStatusHeader.Location = new Point(22, 18);
            lblRequestStatusHeader.Name = "lblRequestStatusHeader";
            lblRequestStatusHeader.Text = "Request status";

            lblStep1.AutoSize = true;
            lblStep1.BackColor = Color.FromArgb(242, 239, 233);
            lblStep1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblStep1.ForeColor = navy;
            lblStep1.Location = new Point(22, 54);
            lblStep1.Name = "lblStep1";
            lblStep1.Padding = new Padding(8, 4, 8, 4);
            lblStep1.Text = "1 · Submitted";

            lblStep2.AutoSize = true;
            lblStep2.BackColor = gold;
            lblStep2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblStep2.ForeColor = navy;
            lblStep2.Location = new Point(196, 54);
            lblStep2.Name = "lblStep2";
            lblStep2.Padding = new Padding(8, 4, 8, 4);
            lblStep2.Text = "2 · Pending admin approval";

            lblStep3.AutoSize = true;
            lblStep3.BackColor = Color.FromArgb(242, 239, 233);
            lblStep3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblStep3.ForeColor = Color.FromArgb(145, 155, 170);
            lblStep3.Location = new Point(372, 54);
            lblStep3.Name = "lblStep3";
            lblStep3.Padding = new Padding(8, 4, 8, 4);
            lblStep3.Text = "3 · Returned";

            //
            // pnlWhatNextCard (Right Top: What happens next)
            //
            pnlWhatNextCard.BackColor = Color.White;
            pnlWhatNextCard.Controls.Add(lblWhatNext3Sub);
            pnlWhatNextCard.Controls.Add(lblWhatNext3Title);
            pnlWhatNextCard.Controls.Add(lblWhatNextDivider2);
            pnlWhatNextCard.Controls.Add(lblWhatNext2Sub);
            pnlWhatNextCard.Controls.Add(lblWhatNext2Title);
            pnlWhatNextCard.Controls.Add(lblWhatNextDivider1);
            pnlWhatNextCard.Controls.Add(lblWhatNext1Sub);
            pnlWhatNextCard.Controls.Add(lblWhatNext1Title);
            pnlWhatNextCard.Controls.Add(lblWhatNextHeader);
            pnlWhatNextCard.Location = new Point(710, 94);
            pnlWhatNextCard.Name = "pnlWhatNextCard";
            pnlWhatNextCard.Size = new Size(314, 272);

            lblWhatNextHeader.AutoSize = true;
            lblWhatNextHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblWhatNextHeader.ForeColor = navy;
            lblWhatNextHeader.Location = new Point(20, 20);
            lblWhatNextHeader.Name = "lblWhatNextHeader";
            lblWhatNextHeader.Text = "What happens next";

            lblWhatNext1Title.AutoSize = true;
            lblWhatNext1Title.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblWhatNext1Title.ForeColor = navy;
            lblWhatNext1Title.Location = new Point(20, 58);
            lblWhatNext1Title.Name = "lblWhatNext1Title";
            lblWhatNext1Title.Text = "The book stays on your record until it is accepted";

            lblWhatNext1Sub.AutoSize = true;
            lblWhatNext1Sub.Font = new Font("Segoe UI", 8F);
            lblWhatNext1Sub.ForeColor = muted;
            lblWhatNext1Sub.Location = new Point(20, 78);
            lblWhatNext1Sub.Name = "lblWhatNext1Sub";
            lblWhatNext1Sub.Text = "Status: Pending admin approval";

            lblWhatNextDivider1.BackColor = lineGray;
            lblWhatNextDivider1.Location = new Point(20, 104);
            lblWhatNextDivider1.Name = "lblWhatNextDivider1";
            lblWhatNextDivider1.Size = new Size(274, 1);

            lblWhatNext2Title.AutoSize = true;
            lblWhatNext2Title.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblWhatNext2Title.ForeColor = navy;
            lblWhatNext2Title.Location = new Point(20, 118);
            lblWhatNext2Title.Name = "lblWhatNext2Title";
            lblWhatNext2Title.Text = "A librarian checks the book's condition";

            lblWhatNext2Sub.AutoSize = true;
            lblWhatNext2Sub.Font = new Font("Segoe UI", 8F);
            lblWhatNext2Sub.ForeColor = muted;
            lblWhatNext2Sub.Location = new Point(20, 138);
            lblWhatNext2Sub.Name = "lblWhatNext2Sub";
            lblWhatNext2Sub.Text = "Good, damaged or lost";

            lblWhatNextDivider2.BackColor = lineGray;
            lblWhatNextDivider2.Location = new Point(20, 164);
            lblWhatNextDivider2.Name = "lblWhatNextDivider2";
            lblWhatNextDivider2.Size = new Size(274, 1);

            lblWhatNext3Title.AutoSize = true;
            lblWhatNext3Title.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblWhatNext3Title.ForeColor = navy;
            lblWhatNext3Title.Location = new Point(20, 178);
            lblWhatNext3Title.MaximumSize = new Size(274, 0);
            lblWhatNext3Title.Name = "lblWhatNext3Title";
            lblWhatNext3Title.Text = "Fines and credit changes are applied on\r\nacceptance";

            lblWhatNext3Sub.AutoSize = true;
            lblWhatNext3Sub.Font = new Font("Segoe UI", 8F);
            lblWhatNext3Sub.ForeColor = muted;
            lblWhatNext3Sub.Location = new Point(20, 218);
            lblWhatNext3Sub.Name = "lblWhatNext3Sub";
            lblWhatNext3Sub.Text = "Late returns may cost credit points and a fine";

            //
            // pnlMyRequestsCard (Right Bottom: My return requests)
            //
            pnlMyRequestsCard.BackColor = Color.White;
            pnlMyRequestsCard.Controls.Add(lblReqHistory3Sub);
            pnlMyRequestsCard.Controls.Add(lblReqHistory3Title);
            pnlMyRequestsCard.Controls.Add(lblReqHistoryDivider2);
            pnlMyRequestsCard.Controls.Add(lblReqHistory2Sub);
            pnlMyRequestsCard.Controls.Add(lblReqHistory2Title);
            pnlMyRequestsCard.Controls.Add(lblReqHistoryDivider1);
            pnlMyRequestsCard.Controls.Add(lblReqHistory1Sub);
            pnlMyRequestsCard.Controls.Add(lblReqHistory1Title);
            pnlMyRequestsCard.Controls.Add(lblMyRequestsHeader);
            pnlMyRequestsCard.Location = new Point(710, 386);
            pnlMyRequestsCard.Name = "pnlMyRequestsCard";
            pnlMyRequestsCard.Size = new Size(314, 256);

            lblMyRequestsHeader.AutoSize = true;
            lblMyRequestsHeader.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblMyRequestsHeader.ForeColor = navy;
            lblMyRequestsHeader.Location = new Point(20, 20);
            lblMyRequestsHeader.Name = "lblMyRequestsHeader";
            lblMyRequestsHeader.Text = "My return requests";

            lblReqHistory1Title.AutoSize = true;
            lblReqHistory1Title.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblReqHistory1Title.ForeColor = navy;
            lblReqHistory1Title.Location = new Point(20, 58);
            lblReqHistory1Title.Name = "lblReqHistory1Title";
            lblReqHistory1Title.Text = "Database Systems";

            lblReqHistory1Sub.AutoSize = true;
            lblReqHistory1Sub.Font = new Font("Segoe UI", 8F);
            lblReqHistory1Sub.ForeColor = greenText;
            lblReqHistory1Sub.Location = new Point(20, 78);
            lblReqHistory1Sub.Name = "lblReqHistory1Sub";
            lblReqHistory1Sub.Text = "Returned · Dec 4";

            lblReqHistoryDivider1.BackColor = lineGray;
            lblReqHistoryDivider1.Location = new Point(20, 104);
            lblReqHistoryDivider1.Name = "lblReqHistoryDivider1";
            lblReqHistoryDivider1.Size = new Size(274, 1);

            lblReqHistory2Title.AutoSize = true;
            lblReqHistory2Title.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblReqHistory2Title.ForeColor = navy;
            lblReqHistory2Title.Location = new Point(20, 118);
            lblReqHistory2Title.Name = "lblReqHistory2Title";
            lblReqHistory2Title.Text = "Python Basics";

            lblReqHistory2Sub.AutoSize = true;
            lblReqHistory2Sub.Font = new Font("Segoe UI", 8F);
            lblReqHistory2Sub.ForeColor = greenText;
            lblReqHistory2Sub.Location = new Point(20, 138);
            lblReqHistory2Sub.Name = "lblReqHistory2Sub";
            lblReqHistory2Sub.Text = "Returned · Nov 28";

            lblReqHistoryDivider2.BackColor = lineGray;
            lblReqHistoryDivider2.Location = new Point(20, 164);
            lblReqHistoryDivider2.Name = "lblReqHistoryDivider2";
            lblReqHistoryDivider2.Size = new Size(274, 1);

            lblReqHistory3Title.AutoSize = true;
            lblReqHistory3Title.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblReqHistory3Title.ForeColor = navy;
            lblReqHistory3Title.Location = new Point(20, 178);
            lblReqHistory3Title.Name = "lblReqHistory3Title";
            lblReqHistory3Title.Text = "Astronomy";

            lblReqHistory3Sub.AutoSize = true;
            lblReqHistory3Sub.Font = new Font("Segoe UI", 8F);
            lblReqHistory3Sub.ForeColor = redText;
            lblReqHistory3Sub.Location = new Point(20, 198);
            lblReqHistory3Sub.Name = "lblReqHistory3Sub";
            lblReqHistory3Sub.Text = "Rejected · Book not received · Nov 20";

            //
            // ucReturn
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = cream;
            Controls.Add(pnlMyRequestsCard);
            Controls.Add(pnlWhatNextCard);
            Controls.Add(pnlRequestStatusCard);
            Controls.Add(pnlChooseBooksCard);
            Controls.Add(pnlFindLoansCard);
            Controls.Add(pnlHeader);
            Name = "ucReturn";
            Size = new Size(1060, 840);

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFindLoansCard.ResumeLayout(false);
            pnlFindLoansCard.PerformLayout();
            pnlChooseBooksCard.ResumeLayout(false);
            pnlChooseBooksCard.PerformLayout();
            pnlBookRow1.ResumeLayout(false);
            pnlBookRow1.PerformLayout();
            pnlBookRow2.ResumeLayout(false);
            pnlBookRow2.PerformLayout();
            pnlBookRow3.ResumeLayout(false);
            pnlBookRow3.PerformLayout();
            pnlRequestStatusCard.ResumeLayout(false);
            pnlRequestStatusCard.PerformLayout();
            pnlWhatNextCard.ResumeLayout(false);
            pnlWhatNextCard.PerformLayout();
            pnlMyRequestsCard.ResumeLayout(false);
            pnlMyRequestsCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblEyebrow;
        private Label lblPageTitle;

        private Panel pnlFindLoansCard;
        private Label lblFindLoansHeader;
        private Label lblStudentNoCaption;
        private TextBox txtStudentNo;
        private Label lblFilterCaption;
        private TextBox txtFilterQuery;
        private Button btnLookup;
        private Label lblStudentSummary;

        private Panel pnlChooseBooksCard;
        private Label lblChooseBooksHeader;
        private Panel pnlBookRow1;
        private CheckBox chkBook1;
        private Label lblBook1Title;
        private Label lblBook1Meta;
        private Label lblBook1Due;
        private Label lblBook1Status;
        private Label lblBook1Divider;
        private Panel pnlBookRow2;
        private CheckBox chkBook2;
        private Label lblBook2Title;
        private Label lblBook2Meta;
        private Label lblBook2Due;
        private Label lblBook2Status;
        private Label lblBook2Divider;
        private Panel pnlBookRow3;
        private CheckBox chkBook3;
        private Label lblBook3Title;
        private Label lblBook3Meta;
        private Label lblBook3Due;
        private Label lblBook3Status;
        private Label lblNoteCaption;
        private TextBox txtLibrarianNote;
        private Label lblReturnInstruction;
        private Button btnSubmitReturn;

        private Panel pnlRequestStatusCard;
        private Label lblRequestStatusHeader;
        private Label lblStep1;
        private Label lblStep2;
        private Label lblStep3;

        private Panel pnlWhatNextCard;
        private Label lblWhatNextHeader;
        private Label lblWhatNext1Title;
        private Label lblWhatNext1Sub;
        private Label lblWhatNextDivider1;
        private Label lblWhatNext2Title;
        private Label lblWhatNext2Sub;
        private Label lblWhatNextDivider2;
        private Label lblWhatNext3Title;
        private Label lblWhatNext3Sub;

        private Panel pnlMyRequestsCard;
        private Label lblMyRequestsHeader;
        private Label lblReqHistory1Title;
        private Label lblReqHistory1Sub;
        private Label lblReqHistoryDivider1;
        private Label lblReqHistory2Title;
        private Label lblReqHistory2Sub;
        private Label lblReqHistoryDivider2;
        private Label lblReqHistory3Title;
        private Label lblReqHistory3Sub;
    }
}