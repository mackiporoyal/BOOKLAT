#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.Core.Borrowing;
using BOOKLAT.UI.Browse;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Scan
{
    public partial class ucScan : UserControl
    {
        private const string IdleHeadline = "Hold the ISBN barcode to the webcam";

        private readonly BarcodeWebcamScanner _scanner;
        private readonly BorrowingService _borrowingService = new();
        private BookDisplayItem? _currentBook;
        private ScannedBookDto? _scannedBook;
        private string _currentCode = string.Empty;
        private int _scanLookupVersion;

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
            lblBorrowCardHeading.Text = "Borrow request or queue";
            lblBorrowBadge.Text = "BORROWING";
            foreach (Label cap in new[] { lblStudentNoCaption, lblLastNameCaption, lblFirstNameCaption })
            {
                cap.Visible = false;
            }
            foreach (TextBox box in new[] { txtStudentNo, txtLastName, txtFirstName })
            {
                box.Visible = false;
            }
            btnSubmitBorrowRequest.Text = "Submit borrow request";
            btnSubmitBorrowRequest.Font = BooklatTheme.BoldFont;
            lblBorrowRulesSummary.Text = "Available copies with no waiting queue can be requested for librarian approval. Unavailable titles use the FIFO queue.";
            lblBorrowRulesSummary.Font = BooklatTheme.SmallFont;
            lblBorrowRulesSummary.ForeColor = BooklatTheme.TextSecondary;
            foreach (Label step in new[] { lblStepSubmitted, lblStepPendingAdmin, lblStepApproved })
            {
                step.Font = BooklatTheme.CaptionFont;
            }

            SetRequestStatus(hasBook: false, submitted: false);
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

            using var dlg = new frmFloorMap(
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
            _scanLookupVersion++;
            txtManualIsbn.Clear();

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
            if (_scannedBook == null)
            {
                MessageBox.Show(this, "Scan or type a catalog ISBN first.", "Scan Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using BorrowingForm form = new(_borrowingService, _scannedBook);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                bool isBorrowRequest = _scannedBook.AvailableCopies > 0 && _scannedBook.QueueCount == 0;
                SetRequestStatus(hasBook: true, submitted: true, isBorrowRequest);
                SetBorrowButton(enabled: false, text: isBorrowRequest ? "Borrow request submitted" : "Queue entry added");
            }
        }

        // ───────────────────────── Scan result ─────────────────────────

        private async void ApplyParsedScan(string? rawInput)
        {
            ScanInputResult result = ScanParser.Parse(rawInput);

            lblScannerStatus.Text = result.IsValid ? $"●  {result.ScanKind.ToUpperInvariant()} SCANNED" : "●  INVALID CODE";
            lblScannerStatus.ForeColor = result.IsValid ? Color.FromArgb(61, 220, 132) : Color.FromArgb(254, 202, 202);
            lblBannerSub.Text = result.Message;

            if (!result.IsValid) return;

            int requestId = ++_scanLookupVersion;
            _currentCode = result.NormalizedCode;
            SetManualEntryMode(isManual: false);
            lblBannerHeadline.Font = BooklatTheme.PageTitleFont;
            lblBannerHeadline.Text = result.NormalizedCode;
            txtManualIsbn.Text = result.ScanKind.StartsWith("ISBN", StringComparison.OrdinalIgnoreCase)
                ? result.NormalizedCode
                : txtManualIsbn.Text;
            lblBannerSub.Text = "Looking up the scanned code in the catalog...";

            try
            {
                ScannedBookDto? scannedBook = await _borrowingService.LookupBookByScanCodeAsync(result.NormalizedCode);
                if (requestId != _scanLookupVersion || IsDisposed) return;

                _scannedBook = scannedBook;
                _currentBook = scannedBook is null ? null : new BookDisplayItem(
                    scannedBook.Isbn,
                    scannedBook.Title,
                    scannedBook.Author,
                    scannedBook.SectionName,
                    scannedBook.TotalCopies,
                    scannedBook.AvailableCopies,
                    scannedBook.ReturnPendingCopies,
                    scannedBook.ShelfOrRemarks);

                if (_currentBook is not null && scannedBook is not null)
                {
                    string section = string.IsNullOrWhiteSpace(scannedBook.SectionName) ? "Circulation" : scannedBook.SectionName.Trim();
                    lblLccTag.Text = section.ToUpperInvariant();
                    lblBookTitle.Text = scannedBook.Title;
                    lblBookAuthor.Text = scannedBook.Author;
                    lblSynopsisBody.Text = string.IsNullOrWhiteSpace(scannedBook.Synopsis)
                        ? "No synopsis is available for this title."
                        : scannedBook.Synopsis;

                    UpdateAvailabilityVisuals(scannedBook);
                    UpdateBorrowRulesForSection(section);
                    ApplyCoverFromBook(_currentBook);
                    SetDetailsButton(true);
                    SetLocateButton(true);
                    bool isBorrowRequest = scannedBook.AvailableCopies > 0 && scannedBook.QueueCount == 0;
                    lblBorrowCardHeading.Text = isBorrowRequest ? "Request to borrow this book" : "Borrow or join queue";
                    lblBorrowBadge.Text = isBorrowRequest ? "AVAILABLE" : "FIFO QUEUE";
                    SetRequestStatus(hasBook: true, submitted: false, isBorrowRequest);
                    lblBannerSub.Text = "Book details loaded from the library catalog.";
                }
                else
                {
                    lblLccTag.Text = result.ScanKind.ToUpperInvariant();
                    lblBookTitle.Text = "Not in the catalog";
                    lblBookAuthor.Text = "No book matches this code";
                    lblSynopsisBody.Text = "No matching active book was found in the database catalog.";
                    lblBorrowCardHeading.Text = "Borrow request or queue";
                    lblBorrowBadge.Text = "BORROWING";
                    lblAvailabilityBanner.Text = "Unlisted";
                    lblAvailabilityBanner.BackColor = BooklatTheme.SurfaceSubtle;
                    lblAvailabilityBanner.ForeColor = BooklatTheme.TextSecondary;
                    lblCopiesHint.Text = "Not in the catalog";
                    SetBorrowButton(false, "Submit borrow request");
                    SetDetailsButton(false);
                    SetLocateButton(false);
                    ApplyCoverFromBook(null);
                    SetRequestStatus(hasBook: false, submitted: false);
                }
            }
            catch (Exception ex)
            {
                if (requestId != _scanLookupVersion || IsDisposed) return;
                _scannedBook = null;
                _currentBook = null;
                SetBorrowButton(false, "Submit borrow request");
                SetDetailsButton(false);
                SetLocateButton(false);
                lblScannerStatus.Text = "●  CATALOG ERROR";
                lblScannerStatus.ForeColor = Color.FromArgb(254, 202, 202);
                lblBannerSub.Text = $"Unable to look up this code: {ex.Message}";
                lblBookTitle.Text = "Catalog unavailable";
                lblBookAuthor.Text = string.Empty;
                lblSynopsisBody.Text = "The catalog lookup failed. Check the database connection and try again.";
                SetRequestStatus(hasBook: false, submitted: false);
            }

            pbBookCover.Invalidate();
        }

        private void UpdateAvailabilityVisuals(ScannedBookDto book)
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
                bool hasWaitingQueue = book.QueueCount > 0;
                SetBorrowButton(true, hasWaitingQueue ? "Join book queue" : "Request to borrow");
                lblBorrowCardHeading.Text = hasWaitingQueue ? "Borrow or join queue" : "Request to borrow this book";
                lblBorrowBadge.Text = hasWaitingQueue ? "FIFO QUEUE" : "AVAILABLE";
            }
            else
            {
                lblAvailabilityBanner.Text = book.ReturnPendingCopies > 0 ? "Return pending" : "Unavailable";
                lblAvailabilityBanner.BackColor = Color.FromArgb(254, 226, 226);
                lblAvailabilityBanner.ForeColor = BooklatTheme.Danger;
                lblCopiesHint.Text = $"0 of {total} copies on the shelf";
                SetBorrowButton(true, "Join queue");
                lblBorrowCardHeading.Text = "Join book queue";
                lblBorrowBadge.Text = "FIFO QUEUE";
            }
        }

        private void UpdateBorrowRulesForSection(string section)
        {
            string limit = section.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase)
                ? "Filipiniana books are lent for 3 days."
                : "Circulation books are lent for 5 days.";

            lblBorrowRulesSummary.Text =
                $"{limit} Available copies with no existing queue can be requested for librarian approval. Otherwise, requests join the FIFO queue.";
        }

        private void SetRequestStatus(bool hasBook, bool submitted, bool isBorrowRequest = false)
        {
            lblStepSubmitted.Text = submitted
                ? isBorrowRequest ? "Borrow request submitted" : "Queue entry added"
                : hasBook ? isBorrowRequest ? "Ready to request borrowing" : "Ready to join queue" : "Scan a book to begin";
            lblStepSubmitted.BackColor = submitted
                ? Color.FromArgb(222, 245, 231)
                : BooklatTheme.SurfaceSubtle;
            lblStepSubmitted.ForeColor = submitted
                ? BooklatTheme.Success
                : BooklatTheme.TextSecondary;
            lblStepPendingAdmin.Visible = false;
            lblStepApproved.Visible = false;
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
            _scanLookupVersion++;
            _currentBook = null;
            _scannedBook = null;
            _currentCode = string.Empty;

            lblLccTag.Text = "SECTION";
            lblBookTitle.Text = "—";
            lblBookAuthor.Text = "—";
            lblSynopsisBody.Text = "Scan an ISBN barcode or type an ISBN to see the book's details.";

            lblBorrowCardHeading.Text = "Borrow request or queue";
            lblBorrowBadge.Text = "BORROWING";
            lblAvailabilityBanner.Text = "Idle";
            lblAvailabilityBanner.BackColor = BooklatTheme.SurfaceSubtle;
            lblAvailabilityBanner.ForeColor = BooklatTheme.TextSecondary;
            lblCopiesHint.Text = "No book selected";

            UpdateBorrowRulesForSection("Circulation");
            SetBorrowButton(false, "Submit borrow request");
            SetDetailsButton(false);
            SetLocateButton(false);
            ApplyCoverFromBook(null);
            SetRequestStatus(hasBook: false, submitted: false);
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