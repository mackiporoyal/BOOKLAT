#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Borrowing;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Scan
{
    public sealed class BorrowingForm : Form
    {
        private readonly BorrowingService _borrowingService;
        private readonly ScannedBookDto _book;
        private readonly TextBox _txtBorrowerId;
        private readonly Label _lblBookSummary;
        private readonly Label _lblQueueStatus;
        private readonly Button _btnSubmit;
        private readonly Button _btnCancelRequest;
        private bool _isLoading;

        public BorrowingForm(BorrowingService borrowingService, ScannedBookDto book)
        {
            _borrowingService = borrowingService ?? throw new ArgumentNullException(nameof(borrowingService));
            _book = book ?? throw new ArgumentNullException(nameof(book));

            Text = "Borrow or Join Queue";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(560, 390);
            BackColor = BooklatTheme.Canvas;
            ForeColor = BooklatTheme.Primary;

            Label heading = new()
            {
                Text = "Borrowing request",
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(24, 22)
            };
            _lblBookSummary = new Label
            {
                Font = BooklatTheme.BodyFont,
                ForeColor = BooklatTheme.TextPrimary,
                Location = new Point(24, 64),
                Size = new Size(512, 96)
            };
            Label idCaption = new()
            {
                Text = "BORROWER ID (11 DIGITS)",
                Font = BooklatTheme.CaptionFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(24, 176)
            };
            _txtBorrowerId = new TextBox
            {
                Font = BooklatTheme.BodyFont,
                MaxLength = 11,
                PlaceholderText = "e.g., 02000123456",
                Location = new Point(24, 200),
                Size = new Size(512, 32)
            };
            _txtBorrowerId.KeyPress += (_, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            _txtBorrowerId.TextChanged += async (_, _) => await RefreshQueueStatusAsync();

            _lblQueueStatus = new Label
            {
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(24, 244),
                Size = new Size(512, 42)
            };
            _btnSubmit = new Button
            {
                Text = "Submit borrow request",
                Font = BooklatTheme.SmallBoldFont,
                Size = new Size(250, 40),
                Location = new Point(24, 318),
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyButtonStyle(_btnSubmit, ButtonRole.Primary);
            _btnSubmit.Click += SubmitRequest_Click;

            _btnCancelRequest = new Button
            {
                Text = "Cancel my request",
                Font = BooklatTheme.SmallBoldFont,
                Size = new Size(190, 40),
                Location = new Point(288, 318),
                Cursor = Cursors.Hand,
                Visible = false
            };
            BooklatTheme.ApplyButtonStyle(_btnCancelRequest, ButtonRole.Secondary);
            _btnCancelRequest.Click += CancelRequest_Click;

            Controls.AddRange(new Control[]
            {
                heading, _lblBookSummary, idCaption, _txtBorrowerId,
                _lblQueueStatus, _btnSubmit, _btnCancelRequest
            });

            _lblBookSummary.Text =
                $"{_book.Title}\n{_book.Author}\n{_book.SectionName} · {_book.AvailableCopies} of {_book.TotalCopies} copies available\n" +
                (_book.AvailableCopies > 0
                    ? "Requests are recorded for librarian review before checkout."
                    : "No copies are currently available; your request will join the pickup queue.");
            Load += async (_, _) => await RefreshQueueStatusAsync();
        }

        private async Task RefreshQueueStatusAsync()
        {
            if (_isLoading) return;
            string borrowerId = _txtBorrowerId.Text.Trim();
            if (borrowerId.Length != 11 || borrowerId.Any(character => !char.IsDigit(character)))
            {
                _lblQueueStatus.Text = "Enter the borrower's 11-digit ID to check for an existing request.";
                _btnCancelRequest.Visible = false;
                return;
            }

            try
            {
                BorrowQueueStatus status = await _borrowingService.GetQueueStatusAsync(borrowerId, _book.Isbn);
                _btnCancelRequest.Visible = status.IsQueued && !status.IsNotified;
                _btnSubmit.Enabled = !status.IsQueued;
                _lblQueueStatus.Text = status.IsQueued
                    ? status.IsNotified
                        ? "This request has been notified for pickup."
                        : $"Request already pending · queue position #{status.QueuePosition}."
                    : "Ready to submit a borrowing request.";
            }
            catch (Exception ex)
            {
                _btnSubmit.Enabled = false;
                _lblQueueStatus.Text = $"Could not check the queue: {ex.Message}";
            }
        }

        private async void SubmitRequest_Click(object? sender, EventArgs e)
        {
            string borrowerId = _txtBorrowerId.Text.Trim();
            if (borrowerId.Length != 11 || borrowerId.Any(character => !char.IsDigit(character)))
            {
                _lblQueueStatus.ForeColor = BooklatTheme.Danger;
                _lblQueueStatus.Text = "Borrower ID must be exactly 11 digits.";
                _txtBorrowerId.Focus();
                return;
            }

            SetLoading(true);
            try
            {
                BorrowRequestResult result = await _borrowingService.AddToQueueAsync(borrowerId, _book.Isbn);
                DialogResult = DialogResult.OK;
                MessageBox.Show(this,
                    result.IsAlreadyQueued
                        ? $"A request already exists for this book at queue position #{result.QueuePosition}."
                        : $"Borrowing request submitted for \"{_book.Title}\" at queue position #{result.QueuePosition}. A librarian must review it.",
                    "Request submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                _lblQueueStatus.ForeColor = BooklatTheme.Danger;
                _lblQueueStatus.Text = ex.Message;
                SetLoading(false);
            }
        }

        private async void CancelRequest_Click(object? sender, EventArgs e)
        {
            string borrowerId = _txtBorrowerId.Text.Trim();
            SetLoading(true);
            try
            {
                await _borrowingService.ClearQueueAsync(borrowerId, _book.Isbn);
                _lblQueueStatus.ForeColor = BooklatTheme.Success;
                _lblQueueStatus.Text = "Your pending request was cancelled.";
                _btnCancelRequest.Visible = false;
                _btnSubmit.Enabled = true;
                SetLoading(false);
            }
            catch (Exception ex)
            {
                _lblQueueStatus.ForeColor = BooklatTheme.Danger;
                _lblQueueStatus.Text = ex.Message;
                SetLoading(false);
            }
        }

        private void SetLoading(bool loading)
        {
            _isLoading = loading;
            _txtBorrowerId.Enabled = !loading;
            _btnSubmit.Enabled = !loading && !_btnCancelRequest.Visible;
            _btnCancelRequest.Enabled = !loading;
            Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
