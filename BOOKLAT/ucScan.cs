#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using ZXing;
using ZXing.Common;
using ZXing.Windows.Compatibility;
using Point = System.Drawing.Point;

namespace BOOKLAT.UI
{
    public partial class ucScan : UserControl
    {
        private static readonly Color NavyPrimary = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldHighlight = Color.FromArgb(245, 184, 0);
        private static readonly Color AvailableGreen = Color.FromArgb(22, 138, 72);
        private static readonly Color UnavailableRed = Color.FromArgb(201, 56, 56);

        private sealed record ScannedBookRecord(
            string IsbnFormatted,
            string LccHeader,
            string Title,
            string Author,
            string Year,
            string Pages,
            string Publisher,
            int AvailableCopies,
            int TotalCopies,
            string Synopsis,
            string SectionName,
            Color CoverColor,
            string? CoverPath = null);

        private readonly List<ScannedBookRecord> _catalog = new();
        private bool _manualEntryOpen;
        private bool _cameraActive;
        private ScannedBookRecord? _currentBook;

        private CancellationTokenSource? _cameraCts;
        private Task? _cameraTask;
        private string? _lastDecodedIsbn;
        private DateTime _lastDecodedAt = DateTime.MinValue;

        public ucScan()
        {
            InitializeComponent();
            SeedSampleBooks();
        }

        private void ucScan_Load(object? sender, EventArgs e)
        {
            pbScannerViewport.Image = RenderCameraPreviewPlaceholder(pbScannerViewport.Width, pbScannerViewport.Height);
            LookupIsbn("9780000000010");

            if (Visible)
                EnsureWebcamRunning();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!IsHandleCreated) return;

            if (Visible)
            {
                EnsureWebcamRunning();
            }
            else
            {
                StopWebcamScanner();
                _cameraActive = false;
            }
        }

        private void EnsureWebcamRunning()
        {
            _cameraActive = true;
            lblScannerStatus.Text = "●  CAMERA ACTIVE";
            lblScannerStatus.ForeColor = Color.FromArgb(74, 222, 128);
            btnToggleCamera.Text = "Restart webcam";
            lblBannerHeadline.Text = "Hold the ISBN barcode to the webcam";
            lblBannerSub.Text = "Align the barcode with the red guide line for automatic ISBN detection.";

            if (pbScannerViewport.Image == null)
                pbScannerViewport.Image = RenderCameraPreviewPlaceholder(pbScannerViewport.Width, pbScannerViewport.Height);

            StartWebcamScanner();
        }

        private void SeedSampleBooks()
        {
            _catalog.Add(new ScannedBookRecord(
                IsbnFormatted: "978-0-00-000001-0",
                LccHeader: "Q • SCIENCE",
                Title: "Physics for Scientists",
                Author: "Author Name",
                Year: "2024",
                Pages: "320 pages",
                Publisher: "Publisher Name",
                AvailableCopies: 2,
                TotalCopies: 3,
                Synopsis: "A clear introduction to mechanics, waves and thermodynamics, with worked examples and practice problems for first-year science students.",
                SectionName: "Circulation",
                CoverColor: Color.FromArgb(36, 72, 152)));

            _catalog.Add(new ScannedBookRecord(
                IsbnFormatted: "978-0-13-235088-4",
                LccHeader: "T • TECHNOLOGY",
                Title: "Clean Code",
                Author: "Robert C. Martin",
                Year: "2008",
                Pages: "464 pages",
                Publisher: "Prentice Hall",
                AvailableCopies: 3,
                TotalCopies: 4,
                Synopsis: "A handbook of agile software craftsmanship covering meaningful names, functions, unit testing, refactoring, and clean system architecture.",
                SectionName: "Circulation",
                CoverColor: Color.FromArgb(14, 92, 114)));

            _catalog.Add(new ScannedBookRecord(
                IsbnFormatted: "978-1-25-967651-2",
                LccHeader: "Q • SCIENCE",
                Title: "Discrete Mathematics",
                Author: "Kenneth H. Rosen",
                Year: "2019",
                Pages: "1,072 pages",
                Publisher: "McGraw-Hill",
                AvailableCopies: 0,
                TotalCopies: 2,
                Synopsis: "Foundational coverage of logic, set theory, proofs, combinatorics, graph theory, and discrete probability for computer science students.",
                SectionName: "Reserved",
                CoverColor: Color.FromArgb(82, 38, 86)));

            _catalog.Add(new ScannedBookRecord(
                IsbnFormatted: "978-9-71-000042-1",
                LccHeader: "D • PHILIPPINE HISTORY",
                Title: "Kasaysayan ng Pilipinas",
                Author: "Filipiniana Editorial",
                Year: "2022",
                Pages: "288 pages",
                Publisher: "Manila Academic Press",
                AvailableCopies: 1,
                TotalCopies: 1,
                Synopsis: "Comprehensive survey of Philippine history, civic development, and archival primary sources curated for the Filipiniana reading room.",
                SectionName: "Filipiniana",
                CoverColor: Color.FromArgb(124, 52, 34)));

            _catalog.Add(new ScannedBookRecord(
                IsbnFormatted: "979-8-21-848244-2",
                LccHeader: "T • TECHNOLOGY",
                Title: "Sample ISBN Edition",
                Author: "STI Library Catalog",
                Year: "2025",
                Pages: "240 pages",
                Publisher: "BOOKLAT Press",
                AvailableCopies: 1,
                TotalCopies: 1,
                Synopsis: "Sample book entry matching the 979-8-218-48244-2 ISBN barcode for webcam verification.",
                SectionName: "Circulation",
                CoverColor: Color.FromArgb(20, 76, 48)));
        }

        public void LookupIsbn(string rawIsbn)
        {
            if (!TryExtractValidIsbn(rawIsbn, out string digits)) return;

            string formatted = FormatIsbn(digits);
            string digits13 = digits.Length == 10 ? ConvertIsbn10To13(digits) : digits;
            lblLastScannedValue.Text = formatted;

            ScannedBookRecord? match = _catalog.FirstOrDefault(b =>
            {
                string catalogNorm = NormalizeIsbn(b.IsbnFormatted);
                string catalog13 = catalogNorm.Length == 10 ? ConvertIsbn10To13(catalogNorm) : catalogNorm;
                return catalogNorm.Equals(digits, StringComparison.OrdinalIgnoreCase) ||
                       catalog13.Equals(digits13, StringComparison.OrdinalIgnoreCase);
            });

            if (match == null)
            {
                DisplayNotFoundState(formatted);
                return;
            }

            _currentBook = match;
            lblLccTag.Text = match.LccHeader;
            lblBookTitle.Text = match.Title;
            lblBookAuthor.Text = match.Author;
            lblChipYear.Text = match.Year;
            lblChipPages.Text = match.Pages;
            lblChipPublisher.Text = match.Publisher;
            lblChipIsbn.Text = $"ISBN {match.IsbnFormatted}";
            lblSynopsisBody.Text = match.Synopsis;

            bool available = match.AvailableCopies > 0;
            lblAvailabilityBanner.BackColor = available ? AvailableGreen : UnavailableRed;
            lblAvailabilityBanner.Text = available ? "Available" : "Unavailable";
            lblCopiesHint.Text = $"{match.AvailableCopies} of {match.TotalCopies} copies available";

            pbBookCover.BackColor = match.CoverColor;
            pbBookCover.Image = RenderBookCover(match, pbBookCover.Width, pbBookCover.Height);

            lblLocationFooter.Text = match.SectionName;
            pbFloorMap.Image = RenderFloorMap(match.SectionName, pbFloorMap.Width, pbFloorMap.Height);

            SystemSounds.Beep.Play();
        }

        public static bool IsBarcodeMatchingBookIsbn(string scannedCode, string expectedBookIsbn, out string detailMessage)
        {
            detailMessage = string.Empty;

            if (!TryExtractValidIsbn(scannedCode, out string scannedNorm))
            {
                detailMessage = "Scanned code is not a valid 10- or 13-digit ISBN.";
                return false;
            }

            string expectedNorm = NormalizeIsbn(expectedBookIsbn);
            if (string.IsNullOrWhiteSpace(expectedNorm))
            {
                detailMessage = "Target book record has no ISBN on file.";
                return false;
            }

            string scanned13 = scannedNorm.Length == 10 ? ConvertIsbn10To13(scannedNorm) : scannedNorm;
            string expected13 = expectedNorm.Length == 10 ? ConvertIsbn10To13(expectedNorm) : expectedNorm;

            bool isMatch = string.Equals(scannedNorm, expectedNorm, StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(scanned13, expected13, StringComparison.OrdinalIgnoreCase);

            detailMessage = isMatch
                ? $"Matched ISBN {FormatIsbn(scannedNorm)}"
                : $"Mismatch: scanned {FormatIsbn(scannedNorm)} vs. expected {FormatIsbn(expectedNorm)}";

            return isMatch;
        }

        private void DisplayNotFoundState(string formattedIsbn)
        {
            _currentBook = null;
            lblLccTag.Text = "UNCATALOGED ISBN";
            lblBookTitle.Text = "No matching book found";
            lblBookAuthor.Text = $"No catalog record matches {formattedIsbn}";
            lblChipYear.Text = "—";
            lblChipPages.Text = "—";
            lblChipPublisher.Text = "Not in catalog";
            lblChipIsbn.Text = $"ISBN {formattedIsbn}";
            lblSynopsisBody.Text = "Verify the barcode digits or add this title under the Manage module.";

            lblAvailabilityBanner.BackColor = UnavailableRed;
            lblAvailabilityBanner.Text = "Not in catalog";
            lblCopiesHint.Text = "0 copies registered";

            pbBookCover.BackColor = Color.FromArgb(42, 52, 68);
            pbBookCover.Image = RenderBookCover(
                new ScannedBookRecord(formattedIsbn, "", "Unknown Title", "Check ISBN", "", "", "", 0, 0, "", "Circulation", Color.FromArgb(42, 52, 68)),
                pbBookCover.Width,
                pbBookCover.Height);

            lblLocationFooter.Text = "Circulation";
            pbFloorMap.Image = RenderFloorMap(string.Empty, pbFloorMap.Width, pbFloorMap.Height);
        }

        private void btnTypeIsbn_Click(object? sender, EventArgs e)
        {
            if (!_manualEntryOpen)
            {
                _manualEntryOpen = true;
                lblLastScannedCaption.Text = "ENTER ISBN";
                lblLastScannedValue.Visible = false;
                pnlManualIsbnBox.Visible = true;
                btnTypeIsbn.Text = "Look up ISBN";
                txtManualIsbn.Text = NormalizeIsbn(lblLastScannedValue.Text);
                txtManualIsbn.Focus();
                txtManualIsbn.SelectAll();
            }
            else
            {
                SubmitManualIsbn();
            }
        }

        private void txtManualIsbn_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SubmitManualIsbn();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                CloseManualIsbnBox();
            }
        }

        private void SubmitManualIsbn()
        {
            string input = txtManualIsbn.Text.Trim();
            CloseManualIsbnBox();
            if (!string.IsNullOrWhiteSpace(input))
                LookupIsbn(input);
        }

        private void CloseManualIsbnBox()
        {
            _manualEntryOpen = false;
            lblLastScannedCaption.Text = "LAST SCANNED";
            pnlManualIsbnBox.Visible = false;
            lblLastScannedValue.Visible = true;
            btnTypeIsbn.Text = "Type ISBN instead";
        }

        private void btnClearScan_Click(object? sender, EventArgs e)
        {
            CloseManualIsbnBox();
            _lastDecodedIsbn = null;
            _lastDecodedAt = DateTime.MinValue;
            lblLastScannedValue.Text = "—";
        }

        private void btnToggleCamera_Click(object? sender, EventArgs e)
        {
            StopWebcamScanner();
            EnsureWebcamRunning();
        }

        private static Bitmap MatToBitmap(Mat frame)
        {
            using var ms = frame.ToMemoryStream(".bmp");
            using var temp = new Bitmap(ms);
            return new Bitmap(temp);        
        }

        private void StartWebcamScanner()
        {
            if (_cameraTask != null && !_cameraTask.IsCompleted) return;

            _cameraCts = new CancellationTokenSource();
            CancellationToken token = _cameraCts.Token;

            _cameraTask = Task.Run(() =>
            {
                using var capture = new VideoCapture(0);
                if (!capture.IsOpened())
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            _cameraActive = false;
                            lblScannerStatus.Text = "●  CAMERA UNAVAILABLE";
                            lblScannerStatus.ForeColor = Color.FromArgb(251, 191, 36);
                            btnToggleCamera.Text = "Retry webcam";
                            lblBannerHeadline.Text = "No webcam detected";
                            lblBannerSub.Text = "Check webcam permissions or use Type ISBN instead.";
                            pbScannerViewport.Image = RenderCameraPreviewPlaceholder(pbScannerViewport.Width, pbScannerViewport.Height);
                        }));
                    }
                    return;
                }

                var reader = new BarcodeReader
                {
                    AutoRotate = true,
                    Options = new DecodingOptions
                    {
                        TryHarder = true,
                        PossibleFormats = new List<BarcodeFormat>
                        {
                            BarcodeFormat.EAN_13,
                            BarcodeFormat.CODE_128,
                            BarcodeFormat.CODE_39
                        }
                    }
                };

                using var frame = new Mat();

                while (!token.IsCancellationRequested)
                {
                    if (!capture.Read(frame) || frame.Empty())
                    {
                        Thread.Sleep(50);
                        continue;
                    }

                    Bitmap? bmp = null;
                    Bitmap? uiFrame = null;
                    string? validIsbn = null;

                    try
                    {
                        bmp = MatToBitmap(frame);
                        if (bmp.Width <= 0 || bmp.Height <= 0)
                            continue;

                        uiFrame = (Bitmap)bmp.Clone();
                        using (var g = Graphics.FromImage(uiFrame))
                        using (var laserPen = new Pen(Color.FromArgb(220, 38, 38), 3F))
                        {
                            int midY = uiFrame.Height / 2;
                            g.DrawLine(laserPen, 0, midY, uiFrame.Width, midY);
                        }

                        var result = reader.Decode(bmp);

                        if (result == null && bmp.Width > 100 && bmp.Height > 100)
                        {
                            int cropHeight = Math.Max(40, bmp.Height / 3);
                            int cropY = Math.Max(0, (bmp.Height - cropHeight) / 2);
                            var cropRect = new Rectangle(0, cropY, bmp.Width, cropHeight);
                            using Bitmap cropped = bmp.Clone(cropRect, bmp.PixelFormat);
                            result = reader.Decode(cropped);
                        }

                        if (result != null && TryExtractValidIsbn(result.Text, out string extracted))
                        {
                            validIsbn = extracted;
                        }
                    }
                    catch
                    {
                        uiFrame?.Dispose();
                        uiFrame = null;
                    }
                    finally
                    {
                        bmp?.Dispose();
                    }

                    if (uiFrame != null && !token.IsCancellationRequested)
                    {
                        if (!IsDisposed && IsHandleCreated)
                        {
                            Bitmap frameToShow = uiFrame;
                            uiFrame = null;

                            BeginInvoke(new Action(() =>
                            {
                                if (!_cameraActive || IsDisposed)
                                {
                                    frameToShow.Dispose();
                                    return;
                                }

                                var oldImg = pbScannerViewport.Image;
                                pbScannerViewport.Image = frameToShow;
                                oldImg?.Dispose();

                                if (!string.IsNullOrWhiteSpace(validIsbn))
                                {
                                    bool duplicateRecent =
                                        string.Equals(_lastDecodedIsbn, validIsbn, StringComparison.OrdinalIgnoreCase) &&
                                        (DateTime.UtcNow - _lastDecodedAt).TotalSeconds < 2.0;

                                    if (!duplicateRecent)
                                    {
                                        _lastDecodedIsbn = validIsbn;
                                        _lastDecodedAt = DateTime.UtcNow;
                                        LookupIsbn(validIsbn);
                                    }
                                }
                            }));
                        }
                        else
                        {
                            uiFrame.Dispose();
                        }
                    }

                    Thread.Sleep(120);
                }
            }, token);
        }

        private void StopWebcamScanner()
        {
            try
            {
                _cameraCts?.Cancel();
                _cameraTask?.Wait(500);
            }
            catch
            {
                // Ignore teardown wait errors
            }
            finally
            {
                _cameraCts?.Dispose();
                _cameraCts = null;
                _cameraTask = null;
            }
        }

        private static bool TryExtractValidIsbn(string rawText, out string normalizedIsbn)
        {
            normalizedIsbn = string.Empty;
            if (string.IsNullOrWhiteSpace(rawText)) return false;

            string cleaned = NormalizeIsbn(rawText);

            if (cleaned.Length == 13 && cleaned.All(char.IsDigit))
            {
                if (!cleaned.StartsWith("978", StringComparison.Ordinal) &&
                    !cleaned.StartsWith("979", StringComparison.Ordinal))
                    return false;

                if (!IsValidIsbn13CheckDigit(cleaned))
                    return false;

                normalizedIsbn = cleaned;
                return true;
            }

            if (cleaned.Length == 10 && IsValidIsbn10CheckDigit(cleaned))
            {
                normalizedIsbn = cleaned;
                return true;
            }

            return false;
        }

        private static bool IsValidIsbn13CheckDigit(string isbn13)
        {
            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int digit = isbn13[i] - '0';
                sum += (i % 2 == 0) ? digit : digit * 3;
            }

            int expectedCheck = (10 - (sum % 10)) % 10;
            int actualCheck = isbn13[12] - '0';
            return expectedCheck == actualCheck;
        }

        private static bool IsValidIsbn10CheckDigit(string isbn10)
        {
            for (int i = 0; i < 9; i++)
            {
                if (!char.IsDigit(isbn10[i])) return false;
            }

            char last = isbn10[9];
            if (!char.IsDigit(last) && last != 'X') return false;

            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                sum += (isbn10[i] - '0') * (10 - i);
            }

            int checkVal = (last == 'X') ? 10 : (last - '0');
            sum += checkVal;
            return sum % 11 == 0;
        }

        private static string ConvertIsbn10To13(string isbn10)
        {
            if (isbn10.Length != 10) return isbn10;
            string core = "978" + isbn10[..9];
            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int d = core[i] - '0';
                sum += (i % 2 == 0) ? d : d * 3;
            }
            int check = (10 - (sum % 10)) % 10;
            return core + check;
        }

        private void btnViewFullDetails_Click(object? sender, EventArgs e)
        {
            if (_currentBook == null) return;

            MessageBox.Show(
                this,
                $"{_currentBook.Title}\nAuthor: {_currentBook.Author}\nISBN: {_currentBook.IsbnFormatted}\nSection: {_currentBook.SectionName}\nAvailable: {_currentBook.AvailableCopies} of {_currentBook.TotalCopies}",
                "Book Record",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static string NormalizeIsbn(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            var sb = new StringBuilder(raw.Length);
            foreach (char c in raw.Trim().ToUpperInvariant())
            {
                if (char.IsDigit(c) || c == 'X')
                    sb.Append(c);
            }
            return sb.ToString();
        }

        private static string FormatIsbn(string digits)
        {
            if (digits.Length == 13)
                return $"{digits[..3]}-{digits[3]}-{digits[4..6]}-{digits[6..12]}-{digits[12]}";
            if (digits.Length == 10)
                return $"{digits[0]}-{digits[1..3]}-{digits[3..9]}-{digits[9]}";
            return digits;
        }

        private static Image RenderCameraPreviewPlaceholder(int width, int height)
        {
            int w = Math.Max(1, width);
            int h = Math.Max(1, height);
            var bmp = new Bitmap(w, h);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.FromArgb(15, 23, 42));

            using var bracketPen = new Pen(GoldHighlight, 2F);
            g.DrawLines(bracketPen, new[] { new Point(18, 32), new Point(18, 16), new Point(36, 16) });
            g.DrawLines(bracketPen, new[] { new Point(w - 36, 16), new Point(w - 18, 16), new Point(w - 18, 32) });
            g.DrawLines(bracketPen, new[] { new Point(18, h - 32), new Point(18, h - 16), new Point(36, h - 16) });
            g.DrawLines(bracketPen, new[] { new Point(w - 36, h - 16), new Point(w - 18, h - 16), new Point(w - 18, h - 32) });

            using var laserPen = new Pen(Color.FromArgb(239, 68, 68), 2F);
            g.DrawLine(laserPen, 24, h / 2, w - 24, h / 2);

            using var font = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var brush = new SolidBrush(Color.White);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("STARTING WEBCAM...", font, brush, new RectangleF(0, 0, w, h), sf);

            return bmp;
        }

        private static Image RenderBookCover(ScannedBookRecord book, int width, int height)
        {
            var bmp = new Bitmap(Math.Max(1, width), Math.Max(1, height));
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(book.CoverColor);

            if (!string.IsNullOrWhiteSpace(book.CoverPath) && File.Exists(book.CoverPath))
            {
                try
                {
                    using var fs = new FileStream(book.CoverPath, FileMode.Open, FileAccess.Read);
                    using var src = Image.FromStream(fs);

                    double scale = Math.Min((double)width / src.Width, (double)height / src.Height);
                    int drawW = Math.Max(1, (int)Math.Round(src.Width * scale));
                    int drawH = Math.Max(1, (int)Math.Round(src.Height * scale));
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, new Rectangle((width - drawW) / 2, (height - drawH) / 2, drawW, drawH));
                    return bmp;
                }
                catch
                {
                    // Fall back to stylized cover
                }
            }

            using var spineShade = new SolidBrush(Color.FromArgb(32, 0, 0, 0));
            g.FillRectangle(spineShade, 0, 0, 12, height);

            using var goldBrush = new SolidBrush(GoldHighlight);
            g.FillRectangle(goldBrush, 24, 24, 34, 4);

            using var titleFont = new Font("Georgia", 13.5F, FontStyle.Bold);
            using var whiteBrush = new SolidBrush(Color.White);
            g.DrawString(book.Title, titleFont, whiteBrush, new RectangleF(24, 42, width - 42, height - 96));

            using var authorFont = new Font("Segoe UI", 8.5F);
            using var mutedWhite = new SolidBrush(Color.FromArgb(220, 228, 242));
            g.DrawString(book.Author, authorFont, mutedWhite, new RectangleF(24, height - 34, width - 42, 20));

            return bmp;
        }

        private static Image RenderFloorMap(string activeSection, int width, int height)
        {
            var bmp = new Bitmap(Math.Max(1, width), Math.Max(1, height));
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(255, 253, 249));

            using var roomPen = new Pen(Color.FromArgb(214, 208, 196), 1.5F);
            g.DrawRectangle(roomPen, 4, 4, width - 9, height - 12);
            using var doorBrush = new SolidBrush(NavyPrimary);
            g.FillRectangle(doorBrush, (width - 56) / 2, height - 10, 56, 4);

            var zones = new[]
            {
                (Name: "Reference", Rect: new Rectangle(14, 16, 122, 68), Fill: Color.FromArgb(228, 241, 246), Border: Color.FromArgb(125, 179, 198)),
                (Name: "Filipiniana", Rect: new Rectangle(146, 16, 124, 68), Fill: Color.FromArgb(253, 243, 212), Border: Color.FromArgb(224, 180, 58)),
                (Name: "Circulation", Rect: new Rectangle(14, 94, 176, 88), Fill: Color.FromArgb(232, 237, 246), Border: Color.FromArgb(148, 168, 208)),
                (Name: "Reserved", Rect: new Rectangle(200, 94, 70, 88), Fill: Color.FromArgb(239, 232, 242), Border: Color.FromArgb(182, 152, 194))
            };

            using var zoneFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            foreach (var z in zones)
            {
                bool isActive = string.Equals(z.Name, activeSection, StringComparison.OrdinalIgnoreCase);

                using var fillBrush = new SolidBrush(isActive ? Color.FromArgb(42, 78, 162) : z.Fill);
                using var borderPen = new Pen(isActive ? NavyPrimary : z.Border, isActive ? 1.75F : 1.25F);
                g.FillRectangle(fillBrush, z.Rect);
                g.DrawRectangle(borderPen, z.Rect);

                using var textBrush = new SolidBrush(isActive ? Color.White : NavyPrimary);
                Rectangle textRect = isActive
                    ? new Rectangle(z.Rect.X, z.Rect.Y + 12, z.Rect.Width, 24)
                    : z.Rect;
                g.DrawString(z.Name, zoneFont, textBrush, textRect, sf);

                if (isActive)
                {
                    int cx = z.Rect.X + z.Rect.Width / 2;
                    int cy = z.Rect.Y + z.Rect.Height / 2 + 6;

                    using var pinFill = new SolidBrush(GoldHighlight);
                    using var pinPen = new Pen(NavyPrimary, 1.5F);
                    g.FillEllipse(pinFill, cx - 7, cy - 7, 14, 14);
                    g.DrawEllipse(pinPen, cx - 7, cy - 7, 14, 14);

                    Rectangle badgeRect = new Rectangle(cx - 20, cy + 10, 40, 16);
                    using var badgeBrush = new SolidBrush(NavyPrimary);
                    using var badgeFont = new Font("Segoe UI", 6.75F, FontStyle.Bold);
                    using var whiteBrush = new SolidBrush(Color.White);
                    g.FillRectangle(badgeBrush, badgeRect);
                    g.DrawString("Here", badgeFont, whiteBrush, badgeRect, sf);
                }
            }

            return bmp;
        }
    }
}