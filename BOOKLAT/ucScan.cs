#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Helpers;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI
{
    public partial class ucScan : UserControl
    {
        private readonly BarcodeWebcamScanner _scanner;

        public ucScan()
        {
            InitializeComponent();

            _scanner = new BarcodeWebcamScanner();
            _scanner.FrameCaptured += Scanner_FrameCaptured;
            _scanner.CodeDetected += Scanner_CodeDetected;
            _scanner.StatusChanged += Scanner_StatusChanged;

            if (Controls.Find("btnToggleCamera", true).FirstOrDefault() is Button toggleBtn)
            {
                toggleBtn.Click -= btnToggleCamera_Click;
                toggleBtn.Click += btnToggleCamera_Click;
            }

            VisibleChanged += ucScan_VisibleChanged;
            Disposed += ucScan_Disposed;
            SyncCameraButtonText();
        }

        private void ucScan_Load(object? sender, EventArgs e)
        {
            SetManualEntryMode(isManual: false);
            ResetBookDetailsDisplay();
            _scanner.Start();
            SyncCameraButtonText();
        }

        private void ucScan_VisibleChanged(object? sender, EventArgs e)
        {
            if (Visible && !IsDisposed)
            {
                if (!pnlManualIsbnBox.Visible)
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
            StopWebcamScanner();
            _scanner.Dispose();
        }

private void Scanner_FrameCaptured(object? sender, Bitmap newFrame)
{
    BeginInvokeIfNeeded(() =>
    {
        if (IsDisposed || Disposing || !_scanner.IsRunning)
        {
            newFrame.Dispose();
            return;
        }

        if (Controls.Find("pbScannerViewport", true).FirstOrDefault() is PictureBox viewport)
        {
            Image? oldImage = viewport.Image;
            viewport.Image = newFrame;
            oldImage?.Dispose();
        }
        else
        {
            newFrame.Dispose();
        }
    });
}

        private void Scanner_CodeDetected(object? sender, string code)
        {
            BeginInvokeIfNeeded(() =>
            {
                if (!IsDisposed && !Disposing)
                {
                    ApplyParsedScan(code);
                }
            });
        }

        private void Scanner_StatusChanged(object? sender, (string Status, string Message, bool IsError) info)
        {
            BeginInvokeIfNeeded(() =>
            {
                if (IsDisposed || Disposing)
                {
                    return;
                }

                lblScannerStatus.Text = info.Status;
                lblScannerStatus.ForeColor = info.IsError ? BooklatTheme.Danger : BooklatTheme.Primary;
                lblBannerSub.Text = info.Message;

                if (!info.IsError && _scanner.IsRunning)
                {
                    lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";
                }

                SyncCameraButtonText();
            });
        }
        private void BeginInvokeIfNeeded(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(action);
            }
            catch (ObjectDisposedException)
            {
                // Ignored if control disposed during view switch
            }
            catch (InvalidOperationException)
            {
                // Ignored if handle isn't created yet
            }
        }

        private void btnToggleCamera_Click(object? sender, EventArgs e)
        {
            SetManualEntryMode(isManual: false);

            if (_scanner.IsRunning)
            {
                StopWebcamScanner();
                lblScannerStatus.Text = "●  CAMERA PAUSED";
                lblScannerStatus.ForeColor = BooklatTheme.TextSecondary;
                lblBannerHeadline.Text = "Camera paused";
                lblBannerSub.Text = "Click \"On camera\" or \"Type ISBN instead\" to resume or enter an ISBN manually.";
            }
            else
            {
                lblScannerStatus.Text = "●  STARTING CAMERA";
                lblScannerStatus.ForeColor = BooklatTheme.Primary;
                lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";
                lblBannerSub.Text = "Starting webcam feed...";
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
            else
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
            lblLastScannedValue.Text = "—";
            lblChipIsbn.Text = "ISBN —";
            lblScannerStatus.Text = "CLEARED";
            lblScannerStatus.ForeColor = BooklatTheme.TextSecondary;
            ResetBookDetailsDisplay();
            SetManualEntryMode(isManual: false);
            SyncCameraButtonText();
        }

        private void btnViewFullDetails_Click(object? sender, EventArgs e)
        {
            ApplyParsedScan(txtManualIsbn.Visible ? txtManualIsbn.Text : lblLastScannedValue.Text);
        }

        private void ApplyParsedScan(string? rawInput)
        {
            ScanInputResult result = ScanParser.Parse(rawInput);

            lblScannerStatus.Text = result.IsValid ? $"●  {result.ScanKind} READY" : "●  INVALID CODE";
            lblScannerStatus.ForeColor = result.IsValid ? BooklatTheme.Primary : BooklatTheme.Danger;
            lblBannerSub.Text = result.Message;

            if (!result.IsValid)
            {
                return;
            }

            lblLastScannedValue.Text = result.NormalizedCode;
            lblChipIsbn.Text = $"ISBN {result.NormalizedCode}";
            SetManualEntryMode(isManual: false);

            string digitsOnly = new string(result.NormalizedCode.Where(char.IsDigit).ToArray());
            BookDisplayItem? matchedBook = SampleUiData.GetCatalogBooks().FirstOrDefault(b =>
            {
                string bookDigits = new string((b.Isbn ?? string.Empty).Where(char.IsDigit).ToArray());
                return (!string.IsNullOrEmpty(digitsOnly) && !string.IsNullOrEmpty(bookDigits) &&
                        string.Equals(digitsOnly, bookDigits, StringComparison.OrdinalIgnoreCase)) ||
                       string.Equals(b.Isbn?.Trim(), result.NormalizedCode, StringComparison.OrdinalIgnoreCase);
            });

            if (matchedBook != null)
            {
                SetDetailLabelText(new[] { "lblBookTitle", "lblDetailTitle", "lblTitleValue" }, matchedBook.Title);
                SetDetailLabelText(new[] { "lblBookAuthor", "lblDetailAuthor", "lblAuthorValue" }, matchedBook.Author);
                SetDetailLabelText(new[] { "lblBookSection", "lblBookCategory", "lblDetailSection", "lblSectionValue" }, matchedBook.SectionName);
                SetDetailLabelText(new[] { "lblBookIsbn", "lblDetailIsbn", "lblIsbnValue" }, matchedBook.Isbn);
                SetDetailLabelText(
                    new[] { "lblBookAvailability", "lblBookStatus", "lblAvailabilityValue" },
                    matchedBook.AvailableCopies > 0
                        ? $"Available ({matchedBook.AvailableCopies} copies)"
                        : "Unavailable (0 copies)");
            }
            else
            {
                SetDetailLabelText(new[] { "lblBookTitle", "lblDetailTitle", "lblTitleValue" }, $"Scanned Code ({result.NormalizedCode})");
                SetDetailLabelText(new[] { "lblBookAuthor", "lblDetailAuthor", "lblAuthorValue" }, "Not in sample catalog");
                SetDetailLabelText(new[] { "lblBookSection", "lblBookCategory", "lblDetailSection", "lblSectionValue" }, result.ScanKind);
                SetDetailLabelText(new[] { "lblBookIsbn", "lblDetailIsbn", "lblIsbnValue" }, result.NormalizedCode);
                SetDetailLabelText(new[] { "lblBookAvailability", "lblBookStatus", "lblAvailabilityValue" }, "Ready for lookup");
            }
        }

        private void ResetBookDetailsDisplay()
        {
            SetDetailLabelText(new[] { "lblBookTitle", "lblDetailTitle", "lblTitleValue" }, "—");
            SetDetailLabelText(new[] { "lblBookAuthor", "lblDetailAuthor", "lblAuthorValue" }, "—");
            SetDetailLabelText(new[] { "lblBookSection", "lblBookCategory", "lblDetailSection", "lblSectionValue" }, "—");
            SetDetailLabelText(new[] { "lblBookIsbn", "lblDetailIsbn", "lblIsbnValue" }, "—");
            SetDetailLabelText(new[] { "lblBookAvailability", "lblBookStatus", "lblAvailabilityValue" }, "—");
        }

        private void SetDetailLabelText(string[] candidateNames, string text)
        {
            foreach (string name in candidateNames)
            {
                if (Controls.Find(name, true).FirstOrDefault() is Label lbl)
                {
                    lbl.Text = text;
                }
            }
        }

        private void SetManualEntryMode(bool isManual)
        {
            pnlManualIsbnBox.Visible = isManual;
            lblLastScannedValue.Visible = !isManual;
            btnTypeIsbn.Text = isManual ? "Hide ISBN input" : "Type ISBN instead";
        }

        private void StopWebcamScanner()
        {
            _scanner.Stop();

            if (!IsDisposed && Controls.Find("pbScannerViewport", true).FirstOrDefault() is PictureBox viewport && viewport.Image != null)
            {
                Image? existing = viewport.Image;
                viewport.Image = null;
                existing.Dispose();
            }
        }

        private void SyncCameraButtonText()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            if (Controls.Find("btnToggleCamera", true).FirstOrDefault() is Button toggleBtn)
            {
                toggleBtn.Text = _scanner.IsRunning ? "Off camera" : "On camera";
            }
        }
    }
}