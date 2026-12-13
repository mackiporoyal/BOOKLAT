#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Browse;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Scan
{
    public sealed record BorrowRequestSubmission(
        BookDisplayItem Book,
        string NormalizedCode,
        string StudentNo,
        string LastName,
        string FirstName,
        string Status);

    public partial class ucScan : UserControl
    {
        private const string IdleHeadline = "Hold the ISBN barcode to the webcam";

        private readonly BarcodeWebcamScanner _scanner;
        private BookDisplayItem? _currentBook;
        private string _currentCode = string.Empty;

        public event EventHandler<BorrowRequestSubmission>? BorrowRequestSubmitted;
        public event EventHandler<BookDisplayItem>? ViewFullDetailsRequested;

        public ucScan()
        {
            InitializeComponent();
            ApplyTheme();

            _scanner = new BarcodeWebcamScanner();
            _scanner.FrameCaptured += Scanner_FrameCaptured;
            _scanner.CodeDetected += Scanner_CodeDetected;
            _scanner.StatusChanged += Scanner_StatusChanged;

            // Click / Load / Paint / KeyDown handlers are wired in the Designer.
            VisibleChanged += ucScan_VisibleChanged;
            Disposed += ucScan_Disposed;

            SyncCameraButtonText();
        }

        // ───────────────────────── Theme ─────────────────────────

        private void ApplyTheme()
        {
            AutoScaleMode = AutoScaleMode.None;
            BooklatTheme.ApplyViewCanvas(this);

            BooklatTheme.ApplyCardBorder(pnlSynopsisCard);
            BooklatTheme.ApplyCardBorder(pnlBorrowRequestCard);

            // Header
            lblSectionKicker.Font = BooklatTheme.SmallFont;
            lblSectionKicker.ForeColor = BooklatTheme.TextSecondary;
            lblScanTitle.Font = BooklatTheme.HeroTitleFont;
            lblScanTitle.ForeColor = BooklatTheme.Primary;

            // Banner
            lblScannerStatus.Font = BooklatTheme.CaptionFont;
            lblScannerStatus.ForeColor = BooklatTheme.AccentGold;
            lblBannerHeadline.Font = BooklatTheme.HeadingFont;
            lblBannerSub.Font = BooklatTheme.SmallFont;
            foreach (Button b in new[] { btnToggleCamera, btnTypeIsbn, btnClearScan })
            {
                b.Font = BooklatTheme.SmallBoldFont;
                b.Cursor = Cursors.Hand;
            }
            txtManualIsbn.Font = BooklatTheme.BodyFont;
            txtManualIsbn.ForeColor = BooklatTheme.Primary;

            // Cover column
            lblAvailabilityBanner.Font = BooklatTheme.SmallBoldFont;
            lblCopiesHint.Font = BooklatTheme.SmallFont;
            lblCopiesHint.ForeColor = BooklatTheme.TextSecondary;
            btnViewFullDetails.Font = BooklatTheme.SmallBoldFont;
            btnLocateFloorMap.Font = BooklatTheme.SmallBoldFont;

            // Details column
            lblLccTag.Font = BooklatTheme.CaptionFont;
            lblLccTag.ForeColor = BooklatTheme.TextSecondary;
            lblBookTitle.Font = BooklatTheme.HeroTitleFont;
            lblBookTitle.ForeColor = BooklatTheme.Primary;
            lblBookAuthor.Font = new Font("Georgia", BooklatTheme.SubHeadingFont.Size, FontStyle.Regular);
            lblBookAuthor.ForeColor = BooklatTheme.TextSecondary;

            lblSynopsisHeading.Font = BooklatTheme.SubHeadingFont;
            lblSynopsisHeading.ForeColor = BooklatTheme.Primary;
            lblSynopsisBody.Font = BooklatTheme.SmallFont;
            lblSynopsisBody.ForeColor = BooklatTheme.TextSecondary;

            // Borrow card
            lblBorrowCardHeading.Font = BooklatTheme.HeadingFont;
            lblBorrowCardHeading.ForeColor = BooklatTheme.Primary;
            lblBorrowBadge.Font = BooklatTheme.CaptionFont;
            lblBorrowBadge.ForeColor = BooklatTheme.Primary;
            foreach (Label cap in new[] { lblStudentNoCaption, lblLastNameCaption, lblFirstNameCaption })
            {
                cap.Font = BooklatTheme.CaptionFont;
                cap.ForeColor = BooklatTheme.TextSecondary;
            }
            foreach (TextBox box in new[] { txtStudentNo, txtLastName, txtFirstName })
            {
                box.Font = BooklatTheme.BodyFont;
                box.ForeColor = BooklatTheme.Primary;
            }
            btnSubmitBorrowRequest.Font = BooklatTheme.BoldFont;
            lblBorrowRulesSummary.Font = BooklatTheme.SmallFont;
            lblBorrowRulesSummary.ForeColor = BooklatTheme.TextSecondary;
            foreach (Label step in new[] { lblStepSubmitted, lblStepPendingAdmin, lblStepApproved })
            {
                step.Font = BooklatTheme.CaptionFont;
            }

            SetRequestStatusStage(hasBook: false, submittedPendingAdmin: false);
        }

        /// <summary>Readable enabled/disabled look for flat buttons (disabled dark-on-dark was unreadable).</summary>
        private static void StyleCta(Button button, bool enabled, Color enabledBack, Color enabledFore)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.BorderSize = 1;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;

            if (enabled)
            {
                button.BackColor = enabledBack;
                button.ForeColor = enabledFore;
                button.FlatAppearance.BorderColor = enabledBack;
            }
            else
            {
                button.BackColor = BooklatTheme.SurfaceSubtle;
                button.ForeColor = BooklatTheme.TextSecondary;
                button.FlatAppearance.BorderColor = BooklatTheme.BorderWarm;
            }
        }

        private void SetBorrowButton(bool enabled, string text)
        {
            btnSubmitBorrowRequest.Enabled = enabled;
            btnSubmitBorrowRequest.Text = text;
            StyleCta(btnSubmitBorrowRequest, enabled, BooklatTheme.AccentGold, BooklatTheme.Primary);
        }

        private void SetDetailsButton(bool enabled)
        {
            btnViewFullDetails.Enabled = enabled;
            StyleCta(btnViewFullDetails, enabled, BooklatTheme.Primary, Color.White);
        }

        private void SetLocateButton(bool enabled)
        {
            btnLocateFloorMap.Enabled = enabled;
            StyleCta(btnLocateFloorMap, enabled, BooklatTheme.Surface, BooklatTheme.Primary);
            if (enabled) btnLocateFloorMap.FlatAppearance.BorderColor = BooklatTheme.Primary;
        }

        // ───────────────────────── Floor map pop-up / cover painting ─────────────────────────

        private void OpenFloorMap_Click(object? sender, EventArgs e) => OpenFloorMapDialog();

        private void OpenFloorMapDialog()
        {
            if (_currentBook == null) return;

            using var dlg = new BOOKLAT.UI.Browse.frmFloorMap(
                _currentBook.Title,
                _currentBook.SectionName ?? "Circulation",
                _currentBook.ShelfOrRemarks ?? string.Empty);
            dlg.ShowDialog(FindForm());
        }

        /// <summary>When no cached cover exists, draw the title on the blue cover instead of a blank box.</summary>
        private void PbBookCover_Paint(object? sender, PaintEventArgs e)
        {
            if (pbBookCover.Image != null || _currentBook == null) return;

            Graphics g = e.Graphics;
            using var gold = new SolidBrush(BooklatTheme.AccentGold);
            using var white = new SolidBrush(Color.White);
            using var titleFont = BooklatTheme.CoverTitleFont;
            using var authorFont = BooklatTheme.CoverAuthorFont;

            g.FillRectangle(gold, 18, 20, 40, 4);

            var titleBox = new RectangleF(18, 34, pbBookCover.Width - 36, pbBookCover.Height - 100);
            g.DrawString(_currentBook.Title, titleFont, white, titleBox);

            using var authorFormat = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            var authorBox = new RectangleF(18, pbBookCover.Height - 44, pbBookCover.Width - 36, 28);
            g.DrawString(_currentBook.Author, authorFont, white, authorBox, authorFormat);
        }

        // ───────────────────────── Lifecycle ─────────────────────────

        private void ucScan_Load(object? sender, EventArgs e)
        {
            SetManualEntryMode(isManual: false);
            ResetBookDetailsDisplay();
            _scanner.Start();
            SyncCameraButtonText();
        }

        private void ucScan_VisibleChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || Disposing) return;

            if (Visible)
            {
                if (!pnlManualIsbnBox.Visible && btnToggleCamera.Text == "Turn off")
                {
                    _scanner.Start();
                }
            }
            else
            {
                StopWebcamScanner();
            }

            SyncCameraButtonText();
        }

        private void ucScan_Disposed(object? sender, EventArgs e)
        {
            _scanner.FrameCaptured -= Scanner_FrameCaptured;
            _scanner.CodeDetected -= Scanner_CodeDetected;
            _scanner.StatusChanged -= Scanner_StatusChanged;

            StopWebcamScanner();
            _scanner.Dispose();
        }

        // ───────────────────────── Scanner events ─────────────────────────

        private void Scanner_FrameCaptured(object? sender, Bitmap newFrame)
        {
            BeginInvokeIfNeeded(() =>
            {
                if (IsDisposed || Disposing || !_scanner.IsRunning)
                {
                    newFrame.Dispose();
                    return;
                }

                Image? oldImage = pbScannerViewport.Image;
                pbScannerViewport.Image = newFrame;
                oldImage?.Dispose();
            });
        }

        private void Scanner_CodeDetected(object? sender, string code)
        {
            BeginInvokeIfNeeded(() =>
            {
                if (!IsDisposed && !Disposing) ApplyParsedScan(code);
            });
        }

        private void Scanner_StatusChanged(object? sender, (string Status, string Message, bool IsError) info)
        {
            BeginInvokeIfNeeded(() =>
            {
                if (IsDisposed || Disposing) return;

                lblScannerStatus.Text = info.Status;
                lblScannerStatus.ForeColor = info.IsError ? Color.FromArgb(254, 202, 202) : BooklatTheme.AccentGold;
                lblBannerSub.Text = info.Message;

                // Don't overwrite a scanned ISBN with the idle headline.
                if (!info.IsError && _scanner.IsRunning && string.IsNullOrEmpty(_currentCode))
                {
                    ShowIdleHeadline();
                }

                SyncCameraButtonText();
            });
        }

        private void BeginInvokeIfNeeded(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;

            try { BeginInvoke(action); }
            catch (ObjectDisposedException) { /* disposing */ }
            catch (InvalidOperationException) { /* handle not ready */ }
        }

        // ───────────────────────── Button handlers (wired in Designer) ─────────────────────────

        private void btnToggleCamera_Click(object? sender, EventArgs e)
        {
            SetManualEntryMode(isManual: false);

            if (_scanner.IsRunning)
            {
                StopWebcamScanner();
                SetBannerState("●  CAMERA OFF", Color.FromArgb(226, 232, 240),
                    "Webcam is turned off",
                    "Click \"Turn on\" to scan again, or \"Type ISBN instead\".");
            }
            else
            {
                SetBannerState("●  STARTING CAMERA", BooklatTheme.AccentGold, IdleHeadline, "Starting webcam feed...");
                _scanner.ResetLastCode();
                _scanner.Start();
            }

            SyncCameraButtonText();
        }

        private void btnTypeIsbn_Click(object? sender, EventArgs e)
        {
            bool nextManualState = !pnlManualIsbnBox.Visible;
            SetManualEntryMode(nextManualState);

            if (nextManualState)
            {
                StopWebcamScanner();
                txtManualIsbn.Focus();
            }
            else if (btnToggleCamera.Text == "Turn off")
            {
                _scanner.ResetLastCode();
                _scanner.Start();
            }

            SyncCameraButtonText();
        }

        private void txtManualIsbn_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyParsedScan(txtManualIsbn.Text);
            }
        }

        private void btnClearScan_Click(object? sender, EventArgs e)
        {
            _scanner.ResetLastCode();
            txtManualIsbn.Clear();
            txtStudentNo.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();

            lblScannerStatus.Text = "●  CLEARED";
            lblScannerStatus.ForeColor = BooklatTheme.AccentGold;
            ShowIdleHeadline();
            lblBannerSub.Text = "The book's details show up below.";

            ResetBookDetailsDisplay();
            SetManualEntryMode(isManual: false);
            SyncCameraButtonText();
        }

        private void btnViewFullDetails_Click(object? sender, EventArgs e)
        {
            if (_currentBook == null) return;

            // Raised for any parent that wants to know. Remove this line if a parent
            // form subscribes to it AND also opens its own details window.
            ViewFullDetailsRequested?.Invoke(this, _currentBook);

            using var dlg = new frmBookDetails(_currentBook);
            dlg.ShowDialog(FindForm());
        }

        private void btnSubmitBorrowRequest_Click(object? sender, EventArgs e)
        {
            if (_currentBook == null)
            {
                MessageBox.Show(this, "Scan or type a valid book ISBN first before borrowing.", "Scan Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string studentNo = txtStudentNo.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNo) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show(this, "Please enter Student No., Last Name, and First Name.", "Borrower Details Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentNo.Focus();
                return;
            }

            if (_currentBook.AvailableCopies <= 0)
            {
                MessageBox.Show(this, $"\"{_currentBook.Title}\" currently has 0 available copies.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetRequestStatusStage(hasBook: true, submittedPendingAdmin: true);
            SetBorrowButton(enabled: false, text: "Pending admin approval");

            var submission = new BorrowRequestSubmission(
                _currentBook, _currentCode, studentNo, lastName, firstName, "Pending admin approval");
            BorrowRequestSubmitted?.Invoke(this, submission);

            MessageBox.Show(
                this,
                $"Borrow request submitted for \"{_currentBook.Title}\" ({firstName} {lastName} · {studentNo}).\n\nStatus: Pending admin approval. A librarian must approve it before the loan is finalized.",
                "Borrow Request Submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ───────────────────────── Scan result ─────────────────────────

        private void ApplyParsedScan(string? rawInput)
        {
            ScanInputResult result = ScanParser.Parse(rawInput);

            lblScannerStatus.Text = result.IsValid ? $"●  {result.ScanKind.ToUpperInvariant()} SCANNED" : "●  INVALID CODE";
            lblScannerStatus.ForeColor = result.IsValid ? Color.FromArgb(61, 220, 132) : Color.FromArgb(254, 202, 202);
            lblBannerSub.Text = result.Message;

            if (!result.IsValid) return;

            _currentCode = result.NormalizedCode;
            SetManualEntryMode(isManual: false);

            // The scanned code is shown here, and only here.
            lblBannerHeadline.Font = BooklatTheme.PageTitleFont;
            lblBannerHeadline.Text = result.NormalizedCode;

            string digitsOnly = new string(result.NormalizedCode.Where(char.IsDigit).ToArray());
            BookDisplayItem? matchedBook = SampleUiData.GetCatalogBooks().FirstOrDefault(b =>
            {
                string bookDigits = new string((b.Isbn ?? string.Empty).Where(char.IsDigit).ToArray());
                return (!string.IsNullOrEmpty(digitsOnly) && !string.IsNullOrEmpty(bookDigits) &&
                        string.Equals(digitsOnly, bookDigits, StringComparison.OrdinalIgnoreCase)) ||
                       string.Equals(b.Isbn?.Trim(), result.NormalizedCode, StringComparison.OrdinalIgnoreCase);
            });

            _currentBook = matchedBook;

            if (matchedBook != null)
            {
                string section = string.IsNullOrWhiteSpace(matchedBook.SectionName) ? "Circulation" : matchedBook.SectionName.Trim();

                lblLccTag.Text = section.ToUpperInvariant();
                lblBookTitle.Text = matchedBook.Title;
                lblBookAuthor.Text = matchedBook.Author;
                lblSynopsisBody.Text = SampleUiData.GetSynopsis(matchedBook);

                UpdateAvailabilityVisuals(matchedBook);
                UpdateBorrowRulesForSection(section);
                ApplyCoverFromBook(matchedBook);
                SetDetailsButton(true);
                SetLocateButton(true);
                SetRequestStatusStage(hasBook: true, submittedPendingAdmin: false);
            }
            else
            {
                lblLccTag.Text = result.ScanKind.ToUpperInvariant();
                lblBookTitle.Text = "Not in the catalog";
                lblBookAuthor.Text = "No book matches this code";
                lblSynopsisBody.Text = "No matching book was found in the sample catalog for this code.";

                lblAvailabilityBanner.Text = "Unlisted";
                lblAvailabilityBanner.BackColor = BooklatTheme.SurfaceSubtle;
                lblAvailabilityBanner.ForeColor = BooklatTheme.TextSecondary;
                lblCopiesHint.Text = "Not in the catalog";
                SetBorrowButton(false, "Borrow this book");
                SetDetailsButton(false);
                SetLocateButton(false);
                ApplyCoverFromBook(null);
                SetRequestStatusStage(hasBook: false, submittedPendingAdmin: false);
            }

            pbBookCover.Invalidate();
        }

        private void UpdateAvailabilityVisuals(BookDisplayItem book)
        {
            int available = book.AvailableCopies;
            int total = Math.Max(available, book.TotalCopies);

            if (available > 0)
            {
                bool lastCopy = available == 1;
                lblAvailabilityBanner.Text = lastCopy ? "Last copy available" : "Available";
                lblAvailabilityBanner.BackColor = lastCopy ? Color.FromArgb(254, 243, 199) : Color.FromArgb(222, 245, 231);
                lblAvailabilityBanner.ForeColor = lastCopy ? BooklatTheme.Primary : BooklatTheme.Success;
                lblCopiesHint.Text = $"{available} of {total} copies on the shelf";
                SetBorrowButton(true, lastCopy ? "Borrow the last copy" : "Borrow this book");
            }
            else
            {
                lblAvailabilityBanner.Text = "Unavailable";
                lblAvailabilityBanner.BackColor = Color.FromArgb(254, 226, 226);
                lblAvailabilityBanner.ForeColor = BooklatTheme.Danger;
                lblCopiesHint.Text = $"0 of {total} copies on the shelf";
                SetBorrowButton(false, "Borrow this book");
            }
        }

        private void UpdateBorrowRulesForSection(string section)
        {
            string limit = section.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase)
                ? "Filipiniana books are lent for 3 days."
                : "Circulation books are lent for 5 days.";

            lblBorrowRulesSummary.Text =
                $"{limit} Teacher accounts have no time limit. " +
                "Your request goes to a librarian and shows as Pending admin approval.";
        }

        private void SetRequestStatusStage(bool hasBook, bool submittedPendingAdmin)
        {
            bool submittedOn = hasBook || submittedPendingAdmin;

            lblStepSubmitted.BackColor = submittedOn ? Color.FromArgb(222, 245, 231) : BooklatTheme.SurfaceSubtle;
            lblStepSubmitted.ForeColor = submittedOn ? BooklatTheme.Success : BooklatTheme.TextSecondary;

            lblStepPendingAdmin.BackColor = submittedPendingAdmin ? BooklatTheme.AccentGold : BooklatTheme.SurfaceSubtle;
            lblStepPendingAdmin.ForeColor = submittedPendingAdmin ? BooklatTheme.Primary : BooklatTheme.TextSecondary;

            lblStepApproved.BackColor = BooklatTheme.SurfaceSubtle;
            lblStepApproved.ForeColor = BooklatTheme.TextSecondary;
        }

        private void ApplyCoverFromBook(BookDisplayItem? book)
        {
            pbBookCover.BackColor = Color.FromArgb(36, 72, 152);
            Image? cached = book != null ? BookCoverService.TryLoadCachedCover(book.Isbn) : null;

            if (pbBookCover.Image != null && pbBookCover.Image != cached)
            {
                Image old = pbBookCover.Image;
                pbBookCover.Image = null;
                old.Dispose();
            }

            pbBookCover.Image = cached;
            pbBookCover.Invalidate();
        }

        private void ResetBookDetailsDisplay()
        {
            _currentBook = null;
            _currentCode = string.Empty;

            lblLccTag.Text = "SECTION";
            lblBookTitle.Text = "—";
            lblBookAuthor.Text = "—";
            lblSynopsisBody.Text = "Scan an ISBN barcode or type an ISBN to see the book's details.";

            lblAvailabilityBanner.Text = "Idle";
            lblAvailabilityBanner.BackColor = BooklatTheme.SurfaceSubtle;
            lblAvailabilityBanner.ForeColor = BooklatTheme.TextSecondary;
            lblCopiesHint.Text = "No book selected";

            UpdateBorrowRulesForSection("Circulation");
            SetBorrowButton(false, "Borrow this book");
            SetDetailsButton(false);
            SetLocateButton(false);
            ApplyCoverFromBook(null);
            SetRequestStatusStage(hasBook: false, submittedPendingAdmin: false);
        }

        // ───────────────────────── Banner / camera helpers ─────────────────────────

        private void ShowIdleHeadline()
        {
            lblBannerHeadline.Font = BooklatTheme.HeadingFont;
            lblBannerHeadline.Text = IdleHeadline;
        }

        private void SetBannerState(string status, Color statusColor, string headline, string subtitle)
        {
            lblScannerStatus.Text = status;
            lblScannerStatus.ForeColor = statusColor;
            lblBannerHeadline.Font = BooklatTheme.HeadingFont;
            lblBannerHeadline.Text = headline;
            lblBannerSub.Text = subtitle;
        }

        private void SetManualEntryMode(bool isManual)
        {
            pnlManualIsbnBox.Visible = isManual;
            btnTypeIsbn.Text = isManual ? "Hide ISBN input" : "Type ISBN instead";
        }

        private void StopWebcamScanner()
        {
            _scanner.Stop();

            if (!IsDisposed && pbScannerViewport.Image != null)
            {
                Image? existing = pbScannerViewport.Image;
                pbScannerViewport.Image = null;
                existing.Dispose();
            }
        }

        private void SyncCameraButtonText()
        {
            if (IsDisposed || Disposing) return;
            btnToggleCamera.Text = _scanner.IsRunning ? "Turn off" : "Turn on";
        }
    }
}