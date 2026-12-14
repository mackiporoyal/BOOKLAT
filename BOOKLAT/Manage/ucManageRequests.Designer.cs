#nullable disable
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
            tlpMain = new TableLayoutPanel();
            pnlTopBar = new Panel();
            pnlFilterSwitchHost = new Panel();
            lblPendingBadge = new Label();
            txtSearchReq = new TextBox();
            btnSearchReq = new Button();
            tlpBody = new TableLayoutPanel();
            pnlQueueCard = new Panel();
            pnlQueueAccent = new Panel();
            pnlQueueHeader = new Panel();
            lblQueueHeader = new Label();
            lblQueueSub = new Label();
            pnlGridContainer = new Panel();
            dgvRequests = new DataGridView();
            pnlDetailCard = new Panel();
            pnlDetailAccent = new Panel();
            lblDetailHeader = new Label();
            lblDetailSub = new Label();
            lblCheckedSummary = new Label();
            lblReturnCondition = new Label();
            cmbReturnCondition = new ComboBox();
            pnlDetailBox = new Panel();
            flpCheckedRequests = new FlowLayoutPanel();
            btnApproveReq = new Button();
            btnRejectReq = new Button();

            tlpMain.SuspendLayout();
            pnlTopBar.SuspendLayout();
            tlpBody.SuspendLayout();
            pnlQueueCard.SuspendLayout();
            pnlQueueHeader.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            pnlDetailCard.SuspendLayout();
            pnlDetailBox.SuspendLayout();
            flpCheckedRequests.SuspendLayout();
            SuspendLayout();

            Color capColor = Color.FromArgb(95, 108, 128);
            Color navy = Color.FromArgb(16, 35, 72);
            Color gold = Color.FromArgb(245, 180, 0);
            Color cream = Color.FromArgb(250, 246, 238);
            Color softTint = Color.FromArgb(248, 245, 238);

            //
            // tlpMain
            //
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlTopBar, 0, 0);
            tlpMain.Controls.Add(tlpBody, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlTopBar
            //
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.BorderStyle = BorderStyle.FixedSingle;
            pnlTopBar.Controls.Add(pnlFilterSwitchHost);
            pnlTopBar.Controls.Add(btnSearchReq);
            pnlTopBar.Controls.Add(txtSearchReq);
            pnlTopBar.Controls.Add(lblPendingBadge);
            pnlTopBar.Dock = DockStyle.Fill;
            pnlTopBar.Margin = new Padding(0, 0, 0, 12);
            pnlTopBar.Name = "pnlTopBar";

            txtSearchReq.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtSearchReq.BorderStyle = BorderStyle.FixedSingle;
            txtSearchReq.Font = new Font("Segoe UI", 8.75F);
            txtSearchReq.Location = new Point(12, 11);
            txtSearchReq.Name = "txtSearchReq";
            txtSearchReq.PlaceholderText = "Search REQ ID, borrower, or item";
            txtSearchReq.Size = new Size(204, 26);

            btnSearchReq.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnSearchReq.BackColor = navy;
            btnSearchReq.Cursor = Cursors.Hand;
            btnSearchReq.FlatAppearance.BorderSize = 0;
            btnSearchReq.FlatStyle = FlatStyle.Flat;
            btnSearchReq.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSearchReq.ForeColor = Color.White;
            btnSearchReq.Location = new Point(222, 10);
            btnSearchReq.Name = "btnSearchReq";
            btnSearchReq.Size = new Size(78, 38);
            btnSearchReq.Text = "Search";
            btnSearchReq.UseVisualStyleBackColor = false;

            lblPendingBadge.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblPendingBadge.AutoSize = true;
            lblPendingBadge.BackColor = gold;
            lblPendingBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPendingBadge.ForeColor = navy;
            lblPendingBadge.Location = new Point(310, 14);
            lblPendingBadge.Name = "lblPendingBadge";
            lblPendingBadge.Padding = new Padding(6, 3, 6, 3);
            lblPendingBadge.Text = "4 Pending";

            pnlFilterSwitchHost.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlFilterSwitchHost.BackColor = cream;
            pnlFilterSwitchHost.Location = new Point(550, 7);
            pnlFilterSwitchHost.Name = "pnlFilterSwitchHost";
            pnlFilterSwitchHost.Size = new Size(368, 34);

            //
            // tlpBody
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpBody.Controls.Add(pnlQueueCard, 0, 0);
            tlpBody.Controls.Add(pnlDetailCard, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlQueueCard
            //
            pnlQueueCard.BackColor = Color.White;
            pnlQueueCard.BorderStyle = BorderStyle.FixedSingle;
            pnlQueueCard.Controls.Add(pnlGridContainer);
            pnlQueueCard.Controls.Add(pnlQueueHeader);
            pnlQueueCard.Controls.Add(pnlQueueAccent);
            pnlQueueCard.Dock = DockStyle.Fill;
            pnlQueueCard.Margin = new Padding(0, 0, 12, 0);
            pnlQueueCard.Name = "pnlQueueCard";

            pnlQueueAccent.BackColor = navy;
            pnlQueueAccent.Dock = DockStyle.Top;
            pnlQueueAccent.Height = 4;
            pnlQueueAccent.Name = "pnlQueueAccent";

            pnlQueueHeader.BackColor = Color.White;
            pnlQueueHeader.Controls.Add(lblQueueSub);
            pnlQueueHeader.Controls.Add(lblQueueHeader);
            pnlQueueHeader.Dock = DockStyle.Top;
            pnlQueueHeader.Height = 62;
            pnlQueueHeader.Name = "pnlQueueHeader";

            lblQueueHeader.AutoSize = true;
            lblQueueHeader.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblQueueHeader.ForeColor = navy;
            lblQueueHeader.Location = new Point(16, 12);
            lblQueueHeader.Name = "lblQueueHeader";
            lblQueueHeader.Text = "Requests & book queues";
            lblQueueHeader.UseMnemonic = false;

            lblQueueSub.AutoSize = true;
            lblQueueSub.Font = new Font("Segoe UI", 8.25F);
            lblQueueSub.ForeColor = capColor;
            lblQueueSub.Location = new Point(16, 37);
            lblQueueSub.Name = "lblQueueSub";
            lblQueueSub.Text = "Live database requests. Select one category at a time to review.";

            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvRequests);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(16, 4, 16, 16);

            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.BorderStyle = BorderStyle.FixedSingle;
            dgvRequests.ColumnHeadersHeight = 30;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.EnableHeadersVisualStyles = false;
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.RowTemplate.Height = 30;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvRequests.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvRequests.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRequests.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dgvRequests.DefaultCellStyle.Font = new Font("Segoe UI", 8.25F);
            dgvRequests.DefaultCellStyle.ForeColor = navy;
            dgvRequests.DefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 240, 250);
            dgvRequests.DefaultCellStyle.SelectionForeColor = navy;

            //
            // pnlDetailCard
            //
            pnlDetailCard.BackColor = Color.White;
            pnlDetailCard.BorderStyle = BorderStyle.FixedSingle;
            pnlDetailCard.Controls.Add(btnRejectReq);
            pnlDetailCard.Controls.Add(btnApproveReq);
            pnlDetailCard.Controls.Add(cmbReturnCondition);
            pnlDetailCard.Controls.Add(lblReturnCondition);
            pnlDetailCard.Controls.Add(pnlDetailBox);
            pnlDetailCard.Controls.Add(lblCheckedSummary);
            pnlDetailCard.Controls.Add(lblDetailSub);
            pnlDetailCard.Controls.Add(lblDetailHeader);
            pnlDetailCard.Controls.Add(pnlDetailAccent);
            pnlDetailCard.Dock = DockStyle.Fill;
            pnlDetailCard.Margin = new Padding(0);
            pnlDetailCard.Name = "pnlDetailCard";

            pnlDetailAccent.BackColor = gold;
            pnlDetailAccent.Dock = DockStyle.Top;
            pnlDetailAccent.Height = 4;
            pnlDetailAccent.Name = "pnlDetailAccent";

            lblDetailHeader.AutoSize = true;
            lblDetailHeader.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblDetailHeader.ForeColor = navy;
            lblDetailHeader.Location = new Point(14, 14);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Text = "Request review";

            lblDetailSub.AutoSize = true;
            lblDetailSub.Font = new Font("Segoe UI", 8.25F);
            lblDetailSub.ForeColor = capColor;
            lblDetailSub.Location = new Point(14, 39);
            lblDetailSub.Name = "lblDetailSub";
            lblDetailSub.Text = "Checked requests listed top to bottom.";

            lblCheckedSummary.AutoSize = true;
            lblCheckedSummary.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCheckedSummary.ForeColor = navy;
            lblCheckedSummary.Location = new Point(14, 60);
            lblCheckedSummary.Name = "lblCheckedSummary";
            lblCheckedSummary.Text = "No requests checked";

            lblReturnCondition.AutoSize = true;
            lblReturnCondition.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblReturnCondition.ForeColor = navy;
            lblReturnCondition.Location = new Point(14, 450);
            lblReturnCondition.Name = "lblReturnCondition";
            lblReturnCondition.Text = "COPY CONDITION";
            lblReturnCondition.Visible = false;

            cmbReturnCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReturnCondition.Font = new Font("Segoe UI", 8.5F);
            cmbReturnCondition.Items.AddRange(new object[] { "Good", "Damaged", "Lost" });
            cmbReturnCondition.Location = new Point(120, 446);
            cmbReturnCondition.Name = "cmbReturnCondition";
            cmbReturnCondition.SelectedIndex = 0;
            cmbReturnCondition.Visible = false;

            pnlDetailBox.AutoScroll = true;
            pnlDetailBox.BackColor = softTint;
            pnlDetailBox.BorderStyle = BorderStyle.FixedSingle;
            pnlDetailBox.Controls.Add(flpCheckedRequests);
            pnlDetailBox.Location = new Point(14, 82);
            pnlDetailBox.Name = "pnlDetailBox";
            pnlDetailBox.Padding = new Padding(8);
            pnlDetailBox.Size = new Size(276, 360);

            flpCheckedRequests.AutoSize = true;
            flpCheckedRequests.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCheckedRequests.BackColor = Color.Transparent;
            flpCheckedRequests.FlowDirection = FlowDirection.TopDown;
            flpCheckedRequests.Location = new Point(8, 8);
            flpCheckedRequests.Name = "flpCheckedRequests";
            flpCheckedRequests.WrapContents = false;

            btnApproveReq.BackColor = Color.FromArgb(24, 128, 68);
            btnApproveReq.Cursor = Cursors.Hand;
            btnApproveReq.FlatAppearance.BorderSize = 0;
            btnApproveReq.FlatStyle = FlatStyle.Flat;
            btnApproveReq.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnApproveReq.ForeColor = Color.White;
            btnApproveReq.Location = new Point(14, 456);
            btnApproveReq.Name = "btnApproveReq";
            btnApproveReq.Size = new Size(130, 36);
            btnApproveReq.Text = "Approve";
            btnApproveReq.UseVisualStyleBackColor = false;

            btnRejectReq.BackColor = Color.FromArgb(182, 54, 42);
            btnRejectReq.Cursor = Cursors.Hand;
            btnRejectReq.FlatAppearance.BorderSize = 0;
            btnRejectReq.FlatStyle = FlatStyle.Flat;
            btnRejectReq.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnRejectReq.ForeColor = Color.White;
            btnRejectReq.Location = new Point(154, 456);
            btnRejectReq.Name = "btnRejectReq";
            btnRejectReq.Size = new Size(136, 36);
            btnRejectReq.Text = "Reject";
            btnRejectReq.UseVisualStyleBackColor = false;

            //
            // ucManageRequests
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = cream;
            Controls.Add(tlpMain);
            Name = "ucManageRequests";
            Padding = new Padding(32, 14, 32, 24);
            Size = new Size(1048, 700);

            tlpMain.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            tlpBody.ResumeLayout(false);
            pnlQueueCard.ResumeLayout(false);
            pnlQueueHeader.ResumeLayout(false);
            pnlQueueHeader.PerformLayout();
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            pnlDetailCard.ResumeLayout(false);
            pnlDetailCard.PerformLayout();
            pnlDetailBox.ResumeLayout(false);
            pnlDetailBox.PerformLayout();
            flpCheckedRequests.ResumeLayout(false);
            flpCheckedRequests.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlTopBar;
        private Panel pnlFilterSwitchHost;
        private Label lblPendingBadge;
        private TextBox txtSearchReq;
        private Button btnSearchReq;
        private TableLayoutPanel tlpBody;
        private Panel pnlQueueCard;
        private Panel pnlQueueAccent;
        private Panel pnlQueueHeader;
        private Label lblQueueHeader;
        private Label lblQueueSub;
        private Panel pnlGridContainer;
        private DataGridView dgvRequests;
        private Panel pnlDetailCard;
        private Panel pnlDetailAccent;
        private Label lblDetailHeader;
        private Label lblDetailSub;
        private Label lblCheckedSummary;
        private Label lblReturnCondition;
        private ComboBox cmbReturnCondition;
        private Panel pnlDetailBox;
        private FlowLayoutPanel flpCheckedRequests;
        private Button btnApproveReq;
        private Button btnRejectReq;
    }
}