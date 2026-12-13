#nullable enable
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Dashboard;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Forms
{
    public partial class frmEligibility : Form
    {
        private readonly BorrowerEligibilityService _eligibilityService = new();
        private readonly string _borrowerId;

        public frmEligibility(string borrowerId)
        {
            _borrowerId = borrowerId?.Trim() ?? string.Empty;
            InitializeComponent();
            ApplyTheme();
            Shown += FrmEligibility_Shown;
        }

        private void ApplyTheme()
        {
            BooklatTheme.ApplyViewCanvas(this);
            BooklatTheme.ApplySurface(pnlDetailsCard);
            BooklatTheme.ApplySurface(pnlBorrowedCard);

            BooklatTheme.ApplyCardBorder(pnlDetailsCard);
            BooklatTheme.ApplyCardBorder(pnlBorrowedCard);

            lblTitle.Font = BooklatTheme.HeadingFont;
            lblTitle.ForeColor = BooklatTheme.Primary;
            lblSubtitle.Font = BooklatTheme.SmallFont;
            lblSubtitle.ForeColor = BooklatTheme.TextSecondary;

            BooklatTheme.ApplyButtonStyle(btnClose, ButtonRole.Secondary);

            lblNotFound.Font = BooklatTheme.HeadingFont;
            lblNotFound.ForeColor = Color.FromArgb(180, 35, 24);

            lblBorrowerName.Font = BooklatTheme.HeadingFont;
            lblBorrowerName.ForeColor = BooklatTheme.Primary;
            lblBorrowerMeta.Font = BooklatTheme.SmallFont;
            lblBorrowerMeta.ForeColor = BooklatTheme.TextSecondary;

            lblStandingBadge.Font = BooklatTheme.SmallBoldFont;
            lblCreditScoreValue.Font = BooklatTheme.BoldFont;
            lblCreditScoreValue.ForeColor = BooklatTheme.TextPrimary;
            lblBorrowEligibilityNote.Font = BooklatTheme.SmallFont;

            lblBorrowedHeader.Font = BooklatTheme.SubHeadingFont;
            lblBorrowedHeader.ForeColor = BooklatTheme.Primary;
            BooklatTheme.StyleMutedLabel(lblNoBorrowedBooks);

            dgvBorrowedBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowedBooks.BackgroundColor = BooklatTheme.Surface;
            dgvBorrowedBooks.BorderStyle = BorderStyle.None;
            dgvBorrowedBooks.EnableHeadersVisualStyles = false;
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.BackColor = BooklatTheme.SurfaceSubtle;
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.ForeColor = BooklatTheme.Primary;
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.Font = BooklatTheme.SmallBoldFont;
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvBorrowedBooks.DefaultCellStyle.Font = BooklatTheme.SmallFont;
            dgvBorrowedBooks.DefaultCellStyle.ForeColor = BooklatTheme.TextPrimary;
            dgvBorrowedBooks.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }

        private async void FrmEligibility_Shown(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_borrowerId))
            {
                RenderNotFound();
                return;
            }

            try
            {
                BorrowerEligibilityDto result = await _eligibilityService.CheckEligibilityAsync(_borrowerId);
                RenderResult(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Error checking borrower eligibility: {ex.Message}",
                    "Check Eligibility",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RenderNotFound()
        {
            pnlDetailsCard.Visible = false;
            pnlBorrowedCard.Visible = false;
            lblNotFound.Text = "user not found";
            lblNotFound.Visible = true;
        }

        private void RenderResult(BorrowerEligibilityDto result)
        {
            if (!result.IsRegistered)
            {
                RenderNotFound();
                return;
            }

            lblNotFound.Visible = false;
            pnlDetailsCard.Visible = true;
            pnlBorrowedCard.Visible = true;

            lblBorrowerName.Text = result.FullName;
            lblBorrowerMeta.Text = $"{result.BorrowerId}  •  {result.Role}  •  {result.Email}";
            lblCreditScoreValue.Text = $"Credit Score: {result.CreditScore} pts — {result.CreditStanding}";

            ApplyStandingBadgeStyle(result.CreditStanding);

            if (!result.IsActive)
            {
                lblBorrowEligibilityNote.Text = "Account is inactive. Not eligible to borrow.";
                lblBorrowEligibilityNote.ForeColor = Color.FromArgb(180, 35, 24);
            }
            else if (!result.IsVerified)
            {
                lblBorrowEligibilityNote.Text = "Borrower ID is not verified yet.";
                lblBorrowEligibilityNote.ForeColor = Color.FromArgb(180, 83, 9);
            }
            else if (result.CanBorrow)
            {
                lblBorrowEligibilityNote.Text = "Status: Eligible to borrow.";
                lblBorrowEligibilityNote.ForeColor = Color.FromArgb(21, 128, 61);
            }
            else
            {
                lblBorrowEligibilityNote.Text = "Status: Restricted due to low credit standing or overdue loan.";
                lblBorrowEligibilityNote.ForeColor = Color.FromArgb(180, 35, 24);
            }

            dgvBorrowedBooks.Rows.Clear();
            if (result.CurrentlyBorrowedBooks.Count == 0)
            {
                dgvBorrowedBooks.Visible = false;
                lblNoBorrowedBooks.Visible = true;
            }
            else
            {
                lblNoBorrowedBooks.Visible = false;
                dgvBorrowedBooks.Visible = true;

                foreach (var book in result.CurrentlyBorrowedBooks)
                {
                    dgvBorrowedBooks.Rows.Add(
                        book.AccessionNumber,
                        book.Title,
                        book.Status,
                        book.DueDate.ToString("MMM dd, yyyy"));
                }
            }
        }

        private void ApplyStandingBadgeStyle(string standing)
        {
            lblStandingBadge.Text = standing;
            switch (standing)
            {
                case "Good Standing":
                    lblStandingBadge.BackColor = Color.FromArgb(220, 252, 231);
                    lblStandingBadge.ForeColor = Color.FromArgb(21, 128, 61);
                    break;
                case "Warning":
                    lblStandingBadge.BackColor = Color.FromArgb(254, 243, 199);
                    lblStandingBadge.ForeColor = Color.FromArgb(180, 83, 9);
                    break;
                default: // Suspended
                    lblStandingBadge.BackColor = Color.FromArgb(254, 226, 226);
                    lblStandingBadge.ForeColor = Color.FromArgb(180, 35, 24);
                    break;
            }

            lblStandingBadge.Location = new Point(
                Math.Max(380, pnlDetailsCard.ClientSize.Width - lblStandingBadge.Width - 20),
                18);
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}