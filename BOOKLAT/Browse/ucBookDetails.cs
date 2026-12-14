#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOOKLAT.Core.Borrowing;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Scan;
using BOOKLAT.UI.Styling;
using Button = System.Windows.Forms.Button;
using Control = System.Windows.Forms.Control;
using Label = System.Windows.Forms.Label;
using Panel = System.Windows.Forms.Panel;

namespace BOOKLAT.UI.Browse
{
    public sealed record BookQueueEntry(
        int Position,
        string BorrowerName,
        string JoinedText,
        string Status,
        bool IsReadyForPickup,
        string? PickupDeadlineText = null);

    public partial class ucBookDetails : UserControl
    {
        private readonly BorrowingService _borrowingService = new();
        private BookDisplayItem? _book;
        private List<BookQueueEntry> _queue = new();
        private bool _queueLoading;
        private string? _queueLoadError;
        private int _queueLoadVersion;
        private bool _requestOpening;
        private readonly Button _btnLocateOnMap;
        private readonly Panel _pnlQueueRulesBar;
        private readonly Panel _pnlThesisQrCard;
        private readonly PictureBox _pbThesisQrMatrix;
        private readonly Label _lblThesisQrCodeValue;
        private readonly Label _lblThesisQrHint;
        private string _activeQrPayload = string.Empty;

        public event EventHandler? BackToBrowseRequested;

        public ucBookDetails()
        {
            InitializeComponent();
            AutoScaleMode = AutoScaleMode.None;
            BooklatTheme.ApplyViewCanvas(this);

            _btnLocateOnMap = new Button
            {
                Name = "_btnLocateOnMap",
                Text = "Locate on floor map",
                Size = new Size(192, 36),
                Font = BooklatTheme.SmallBoldFont,
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyButtonStyle(_btnLocateOnMap, ButtonRole.Secondary);
            _btnLocateOnMap.Click += (_, _) => OpenFloorMapDialog();
            if (!Controls.Contains(_btnLocateOnMap))
            {
                Controls.Add(_btnLocateOnMap);
            }

            _pnlMapCard.Visible = false;
            _pnlMapCanvas.Visible = false;

            _pnlQueueRulesBar = BorrowRulesBannerRenderer.CreateBanner(
                BorrowRulesBannerRenderer.QueueRulesText,
                "QUEUE RULES");
            if (!_pnlQueueCard.Controls.Contains(_pnlQueueRulesBar))
            {
                _pnlQueueCard.Controls.Add(_pnlQueueRulesBar);
            }

            // QR Code card shown in the lower area for Thesis Archive items
            _pnlThesisQrCard = new Panel
            {
                Name = "_pnlThesisQrCard",
                Visible = false
            };
            BooklatTheme.ApplyCardBorder(_pnlThesisQrCard);

            Label lblQrHeader = new()
            {
                Text = "Thesis Archive QR Code",
                Font = BooklatTheme.SubHeadingFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(20, 16)
            };

            _pbThesisQrMatrix = new PictureBox
            {
                Size = new Size(176, 176),
                Location = new Point(20, 52),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            _pbThesisQrMatrix.Paint += PbThesisQrMatrix_Paint;

            _lblThesisQrCodeValue = new Label
            {
                Text = "BOOKLAT-THESIS-0001",
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(216, 66)
            };

            _lblThesisQrHint = new Label
            {
                Text = "Scan this QR code at the archive kiosk to access the digital thesis record. Physical borrowing is not available for theses.",
                Font = BooklatTheme.BodyFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(216, 106),
                Size = new Size(560, 64)
            };

            _pnlThesisQrCard.Controls.AddRange(new Control[]
            {
                lblQrHeader,
                _pbThesisQrMatrix,
                _lblThesisQrCodeValue,
                _lblThesisQrHint
            });

            if (!Controls.Contains(_pnlThesisQrCard))
            {
                Controls.Add(_pnlThesisQrCard);
            }

            _btnBackToBrowse.Click += (_, _) => BackToBrowseRequested?.Invoke(this, EventArgs.Empty);
            _btnPrimaryAction.Click += BtnPrimaryAction_Click;

            Resize += (_, _) => LayoutResponsive();
            Load += (_, _) => LayoutResponsive();
        }

        private static bool IsThesisItem(BookDisplayItem? book)
        {
            if (book == null) return false;
            string section = (book.SectionName ?? string.Empty).Trim();
            string isbn = (book.Isbn ?? string.Empty).Trim();
            return section.Contains("Thesis", StringComparison.OrdinalIgnoreCase) ||
                   isbn.StartsWith("THESIS-", StringComparison.OrdinalIgnoreCase) ||
                   isbn.StartsWith("BOOKLAT-THESIS-", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRestrictedSection(string? sectionName)
        {
            string s = (sectionName ?? string.Empty).Trim();
            return s.Contains("Reserved", StringComparison.OrdinalIgnoreCase) ||
                   s.Contains("Reference", StringComparison.OrdinalIgnoreCase);
        }

        private void OpenFloorMapDialog()
        {
            bool isThesis = IsThesisItem(_book);
            string title = _book?.Title ?? "Selected Book";
            string section = isThesis
                ? "Computer"
                : (string.IsNullOrWhiteSpace(_book?.SectionName) ? "Circulation" : _book.SectionName.Trim());
            string details = isThesis
                ? string.Empty
                : (_book?.ShelfOrRemarks ?? string.Empty);

            using var dlg = new frmFloorMap(title, section, details);
            dlg.ShowDialog(FindForm());
        }

        private void LayoutResponsive()
        {
            const int left = 28;
            const int right = 28;
            const int rightCol = 268;
            const int bottomTop = 456;
            const int bottomH = 442;

            int totalW = Math.Max(1050, ClientSize.Width);
            int rightW = Math.Max(640, totalW - rightCol - right);

            int titleBottom = _lblTitle.Bottom;
            int authorBottom = string.IsNullOrWhiteSpace(_lblAuthor.Text)
                ? titleBottom
                : _lblAuthor.Bottom;
            int actionTop = Math.Max(titleBottom, authorBottom) + 8;
            _btnPrimaryAction.Location = new Point(rightCol, actionTop);
            _btnPrimaryAction.Size = new Size(196, 36);

            _btnLocateOnMap.Location = new Point(
                Math.Max(_btnPrimaryAction.Right + 12, rightCol + rightW - _btnLocateOnMap.Width),
                actionTop);

            _pnlSynopsisCard.Location = new Point(rightCol, actionTop + 48);
            _pnlSynopsisCard.Size = new Size(rightW, 88);
            _lblSynopsisBody.Size = new Size(Math.Max(200, rightW - 32), 44);

            const int tileGap = 12;
            int tileW = Math.Max(180, (rightW - tileGap * 2) / 3);
            const int tileH = 124;

            _pnlDetailsCard.Location = new Point(rightCol, _pnlSynopsisCard.Bottom + 12);
            _pnlDetailsCard.Size = new Size(rightW, tileH);

            Panel[] tiles = { _pnlDetailSectionCard, _pnlDetailLimitCard, _pnlDetailPickupCard };
            Label[][] tileLabels =
            {
                new[] { _lblDetailSectionValue, _lblDetailSectionSub },
                new[] { _lblDetailLimitValue, _lblDetailLimitSub },
                new[] { _lblDetailPickupValue, _lblDetailPickupSub }
            };

            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].Location = new Point(i * (tileW + tileGap), 0);
                tiles[i].Size = new Size(tileW, tileH);

                int textW = Math.Max(120, tileW - 32);
                foreach (Label lbl in tiles[i].Controls.OfType<Label>())
                {
                    lbl.Width = textW;
                }
                tileLabels[i][0].Width = textW;
                tileLabels[i][1].Width = textW;
            }

            int qrTop = _pnlDetailsCard.Bottom + 16;
            int qrHeight = Math.Max(230, ClientSize.Height - qrTop - 24);
            _pnlThesisQrCard.Location = new Point(rightCol, qrTop);
            _pnlThesisQrCard.Size = new Size(rightW, qrHeight);
            _lblThesisQrHint.Size = new Size(Math.Max(220, rightW - 244), Math.Max(64, qrHeight - 120));

            int fullBottomW = Math.Max(640, totalW - left - right);
            _pnlQueueCard.Location = new Point(left, bottomTop);
            _pnlQueueCard.Size = new Size(fullBottomW, bottomH);
            _lblQueueCountBadge.Location = new Point(Math.Max(160, fullBottomW - _lblQueueCountBadge.Width - 18), 14);
            _pnlNextInLineBanner.Size = new Size(Math.Max(240, fullBottomW - 36), 84);
            _tblQueueRows.Size = new Size(Math.Max(240, fullBottomW - 36), 210);

            BorrowRulesBannerRenderer.LayoutBanner(
                _pnlQueueRulesBar,
                x: 18,
                y: bottomH - _pnlQueueRulesBar.Height - 12,
                width: Math.Max(240, fullBottomW - 36));
        }

        public void LoadBook(BookDisplayItem book)
        {
            SuspendLayout();
            _queueLoadVersion++;
            _book = book ?? throw new ArgumentNullException(nameof(book));
            bool isThesis = IsThesisItem(book);
            _queue = new List<BookQueueEntry>();
            _queueLoading = !isThesis;
            _queueLoadError = null;

            string section = string.IsNullOrWhiteSpace(book.SectionName) ? "Circulation" : book.SectionName.Trim();
            string author = (book.Author ?? string.Empty).Trim();
            bool hasRealAuthor = !isThesis &&
                                 !string.IsNullOrWhiteSpace(author) &&
                                 !author.Equals("STI Library Catalog", StringComparison.OrdinalIgnoreCase);

            _lblTitle.Text = book.Title;
            _lblAuthor.Text = hasRealAuthor ? author : string.Empty;
            _lblAuthor.Visible = hasRealAuthor;

            _lblCoverTitle.Text = book.Title;
            _lblCoverAuthor.Text = hasRealAuthor ? author : string.Empty;
            _lblCoverAuthor.Visible = hasRealAuthor;

            if (isThesis)
            {
                _lblSynopsisBody.Text = string.IsNullOrWhiteSpace(book.ShelfOrRemarks)
                    ? "Archived thesis entry — accessible via QR code only (not available for borrowing)."
                    : book.ShelfOrRemarks;
            }
            else
            {
                _lblSynopsisBody.Text = SampleUiData.GetSynopsis(book);
            }

            Image? cover = BookCoverService.TryLoadCachedCover(book.Isbn);
            _pnlCover.BackgroundImage = cover;
            _pnlCover.BackgroundImageLayout = ImageLayout.Stretch;
            _lblCoverTitle.Visible = cover == null;
            _lblCoverAuthor.Visible = cover == null && hasRealAuthor;

            _lblDetailSectionValue.Text = section;
            _lblDetailSectionSub.Text = isThesis ? "Archive section" : "Catalog section";

            _pnlMapCard.Visible = false;

            if (isThesis)
            {
                _lblDetailLimitValue.Text = "QR Only";
                _lblDetailLimitSub.Text = "No borrowing";
                _pnlQueueCard.Visible = false;

                _activeQrPayload = string.IsNullOrWhiteSpace(book.Isbn)
                    ? $"BOOKLAT-THESIS-{Math.Abs(book.Title.GetHashCode()) % 10000:D4}"
                    : book.Isbn.Trim();
                _lblThesisQrCodeValue.Text = _activeQrPayload;
                _pnlThesisQrCard.Visible = true;
                _pnlThesisQrCard.BringToFront();
                _pbThesisQrMatrix.Invalidate();
            }
            else
            {
                var (limitShort, limitSub) = GetSectionBorrowLimit(section);
                _lblDetailLimitValue.Text = limitShort;
                _lblDetailLimitSub.Text = limitSub;
                _pnlThesisQrCard.Visible = false;
                _pnlQueueCard.Visible = true;
                _pnlQueueCard.BringToFront();
            }

            UpdateActionButtonState(book);
            if (!isThesis)
            {
                _btnPrimaryAction.Visible = true;
                RenderQueueSection();
            }

            LayoutResponsive();
            if (!isThesis)
            {
                _btnPrimaryAction.BringToFront();
                _btnLocateOnMap.BringToFront();
            }
            AutoScrollPosition = new Point(0, 0);
            ResumeLayout(performLayout: true);
            BringToFront();

            if (!isThesis)
            {
                _ = RefreshQueueAsync(book);
            }
        }

        private async Task RefreshQueueAsync(BookDisplayItem book)
        {
            int requestVersion = ++_queueLoadVersion;
            _queueLoading = true;
            _queueLoadError = null;
            UpdateActionButtonState(book);
            RenderQueueSection();

            try
            {
                IReadOnlyList<BorrowQueueEntryDto> entries = await _borrowingService.GetQueueEntriesAsync(book.Isbn);
                ScannedBookDto? currentBook = await _borrowingService.LookupBookByScanCodeAsync(book.Isbn);
                if (currentBook is null)
                {
                    throw new InvalidOperationException("This title is no longer available in the active catalog.");
                }
                if (IsDisposed || requestVersion != _queueLoadVersion ||
                    !string.Equals(_book?.Isbn, book.Isbn, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                book = book with
                {
                    TotalCopies = currentBook.TotalCopies,
                    AvailableCopies = currentBook.AvailableCopies,
                    ReturnPendingCopies = currentBook.ReturnPendingCopies,
                    BorrowedCopies = currentBook.BorrowedCopies,
                    BorrowRequestPendingCopies = currentBook.BorrowRequestPendingCopies
                };
                _book = book;
                _queue = entries.Select(entry => new BookQueueEntry(
                    entry.Position,
                    QueueEntry.Mask(entry.BorrowerFirstName, entry.BorrowerLastName),
                    entry.QueuedAt.ToString("MMM d, h:mm tt"),
                    entry.IsNotified ? "Ready for pickup" : "Waiting",
                    entry.IsNotified,
                    entry.NotifiedAt?.AddHours(BOOKLAT.Models.BorrowQueue.PickupHoldHours).ToString("MMM d, h:mm tt"))).ToList();
            }
            catch (Exception ex)
            {
                if (IsDisposed || requestVersion != _queueLoadVersion) return;
                _queueLoadError = ex.Message;
            }
            finally
            {
                if (!IsDisposed && requestVersion == _queueLoadVersion)
                {
                    _queueLoading = false;
                    UpdateActionButtonState(book);
                    RenderQueueSection();
                }
            }
        }

        private void PbThesisQrMatrix_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            const int gridSize = 21;
            const int margin = 12;
            int drawArea = Math.Max(48, Math.Min(_pbThesisQrMatrix.Width, _pbThesisQrMatrix.Height) - margin * 2);
            float cell = (float)drawArea / gridSize;

            bool[,] matrix = BuildQrMatrix(_activeQrPayload, gridSize);

            using var darkBrush = new SolidBrush(BooklatTheme.Primary);
            for (int r = 0; r < gridSize; r++)
            {
                for (int c = 0; c < gridSize; c++)
                {
                    if (!matrix[r, c]) continue;
                    float x = margin + c * cell;
                    float y = margin + r * cell;
                    g.FillRectangle(darkBrush, x, y, (float)Math.Ceiling(cell), (float)Math.Ceiling(cell));
                }
            }
        }

        private static bool[,] BuildQrMatrix(string payload, int size)
        {
            var grid = new bool[size, size];
            var reserved = new bool[size, size];

            StampFinderPattern(grid, reserved, 0, 0, size);
            StampFinderPattern(grid, reserved, size - 7, 0, size);
            StampFinderPattern(grid, reserved, 0, size - 7, size);

            int seed = 17;
            foreach (char ch in payload)
            {
                seed = seed * 31 + ch;
            }
            var rng = new Random(seed);

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (reserved[r, c]) continue;
                    grid[r, c] = rng.Next(2) == 1;
                }
            }

            return grid;
        }

        private static void StampFinderPattern(bool[,] grid, bool[,] reserved, int topRow, int leftCol, int size)
        {
            for (int r = -1; r <= 7; r++)
            {
                for (int c = -1; c <= 7; c++)
                {
                    int rr = topRow + r;
                    int cc = leftCol + c;
                    if (rr < 0 || rr >= size || cc < 0 || cc >= size) continue;

                    reserved[rr, cc] = true;
                    bool inOuter = r == 0 || r == 6 || c == 0 || c == 6;
                    bool inInner = r >= 2 && r <= 4 && c >= 2 && c <= 4;
                    grid[rr, cc] = inOuter || inInner;
                }
            }
        }

        private void StyleLocateButton(bool highlight)
        {
            _btnLocateOnMap.Enabled = true;
            _btnLocateOnMap.Cursor = Cursors.Hand;

            if (highlight)
            {
                BooklatTheme.ApplyButtonStyle(_btnLocateOnMap, ButtonRole.Primary);
                _btnLocateOnMap.Font = BooklatTheme.BoldFont;
                _btnLocateOnMap.BackColor = BooklatTheme.AccentGold;
                _btnLocateOnMap.ForeColor = BooklatTheme.Primary;
                _btnLocateOnMap.FlatAppearance.BorderColor = BooklatTheme.Primary;
                _btnLocateOnMap.FlatAppearance.BorderSize = 2;
            }
            else
            {
                BooklatTheme.ApplyButtonStyle(_btnLocateOnMap, ButtonRole.Secondary);
                _btnLocateOnMap.Font = BooklatTheme.SmallBoldFont;
            }
        }

        private void UpdateActionButtonState(BookDisplayItem book)
        {
            if (IsThesisItem(book))
            {
                _btnPrimaryAction.Visible = false;
                _btnPrimaryAction.Enabled = false;

                // Hide the status badge and copy breakdown below the cover for theses
                _lblAvailabilityBadge.Visible = false;
                _lblCopiesBreakdown.Visible = false;

                _lblDetailPickupValue.Text = "Archive";
                _lblDetailPickupSub.Text = "Kiosk reference only";

                StyleLocateButton(highlight: false);
                return;
            }

            _btnPrimaryAction.Visible = true;
            _lblAvailabilityBadge.Visible = true;
            _lblCopiesBreakdown.Visible = true;

            string section = string.IsNullOrWhiteSpace(book.SectionName) ? "Circulation" : book.SectionName.Trim();
            int available = Math.Max(0, book.AvailableCopies);
            int total = Math.Max(available, book.TotalCopies);
            bool hasQueue = _queue.Count > 0;

            if (IsRestrictedSection(section))
            {
                _btnPrimaryAction.Enabled = false;
                _btnPrimaryAction.Cursor = Cursors.Default;
                _btnPrimaryAction.Text = "Unavailable";
                BooklatTheme.ApplyButtonStyle(_btnPrimaryAction, ButtonRole.Secondary);
                _btnPrimaryAction.Font = BooklatTheme.BoldFont;
                _btnPrimaryAction.BackColor = Color.FromArgb(215, 219, 226);
                _btnPrimaryAction.ForeColor = Color.FromArgb(125, 133, 145);
                _btnPrimaryAction.FlatAppearance.BorderColor = Color.FromArgb(185, 191, 200);
                _btnPrimaryAction.FlatAppearance.BorderSize = 1;

                _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 226, 226);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Danger;
                _lblAvailabilityBadge.Text = "Unavailable";

                _lblCopiesBreakdown.AutoSize = true;
                _lblCopiesBreakdown.MaximumSize = new Size(220, 0);
                _lblCopiesBreakdown.Text = $"{section} section\nNot available for borrowing or queue";

                _lblDetailPickupValue.Text = "Unavailable";
                _lblDetailPickupSub.Text = "Restricted section";

                StyleLocateButton(highlight: false);
                return;
            }

            if (_queueLoading || _queueLoadError != null)
            {
                _btnPrimaryAction.Enabled = false;
                _btnPrimaryAction.Cursor = Cursors.Default;
                _btnPrimaryAction.Text = _queueLoading ? "Loading queue..." : "Queue unavailable";
                BooklatTheme.ApplyButtonStyle(_btnPrimaryAction, ButtonRole.Secondary);
                _btnPrimaryAction.Font = BooklatTheme.SmallBoldFont;
                return;
            }

            if (available > 0 && !hasQueue)
            {
                _btnPrimaryAction.Enabled = true;
                _btnPrimaryAction.Cursor = Cursors.Hand;
                _btnPrimaryAction.Text = "Borrow request";
                BooklatTheme.ApplyButtonStyle(_btnPrimaryAction, ButtonRole.Primary);
                _btnPrimaryAction.Font = BooklatTheme.BoldFont;
                _btnPrimaryAction.BackColor = BooklatTheme.AccentGold;
                _btnPrimaryAction.ForeColor = BooklatTheme.Primary;
                _btnPrimaryAction.FlatAppearance.BorderColor = BooklatTheme.Primary;
                _btnPrimaryAction.FlatAppearance.BorderSize = 1;
                UpdateAvailabilityPresentation(book, hasQueue: false);

                _lblDetailPickupValue.Text = "Borrow request";
                _lblDetailPickupSub.Text = "Librarian approval required";

                StyleLocateButton(highlight: true);
                return;
            }

            _btnPrimaryAction.Enabled = true;
            _btnPrimaryAction.Cursor = Cursors.Hand;
            _btnPrimaryAction.Text = "Join queue";
            BooklatTheme.ApplyButtonStyle(_btnPrimaryAction, ButtonRole.Primary);
            _btnPrimaryAction.Font = BooklatTheme.BoldFont;
            _btnPrimaryAction.BackColor = BooklatTheme.AccentGold;
            _btnPrimaryAction.ForeColor = BooklatTheme.Primary;
            _btnPrimaryAction.FlatAppearance.BorderColor = BooklatTheme.Primary;
            _btnPrimaryAction.FlatAppearance.BorderSize = 1;

            UpdateAvailabilityPresentation(book, hasQueue: true);

            _lblDetailPickupValue.Text = _queue.Count == 0
                ? GetPendingCopyStatus(book)
                : _queue[0].IsReadyForPickup ? "Ready for pickup" : "FIFO order";
            _lblDetailPickupSub.Text = _queue.Count == 0
                ? "Join to reserve the next copy"
                : _queue[0].IsReadyForPickup ? "Pickup notification sent" : "Position is based on join time";

            StyleLocateButton(highlight: false);
        }

        private void UpdateAvailabilityPresentation(BookDisplayItem book, bool hasQueue)
        {
            int available = Math.Max(0, book.AvailableCopies);
            int borrowed = Math.Max(0, book.BorrowedCopies);
            int borrowPending = Math.Max(0, book.BorrowRequestPendingCopies);
            int returnPending = Math.Max(0, book.ReturnPendingCopies);

            if (available > 0)
            {
                _lblAvailabilityBadge.BackColor = Color.FromArgb(222, 245, 231);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Success;
                _lblAvailabilityBadge.Text = borrowPending > 0 || returnPending > 0
                    ? "Available · Requests pending"
                    : "Available — request to borrow";
            }
            else if (returnPending > 0)
            {
                _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 243, 199);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Primary;
                _lblAvailabilityBadge.Text = "Return request pending";
            }
            else if (borrowPending > 0)
            {
                _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 243, 199);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Primary;
                _lblAvailabilityBadge.Text = "Borrow request pending";
            }
            else if (borrowed > 0)
            {
                _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 243, 199);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Primary;
                _lblAvailabilityBadge.Text = "Currently borrowed";
            }
            else
            {
                _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 243, 199);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Primary;
                _lblAvailabilityBadge.Text = hasQueue ? "Queue active" : "Unavailable";
            }

            _lblCopiesBreakdown.Text =
                $"{available} of {Math.Max(0, book.TotalCopies)} copies available\n" +
                $"Borrowed {borrowed} · Borrow pending {borrowPending} · Return pending {returnPending}";
        }

        private static string GetPendingCopyStatus(BookDisplayItem book) =>
            book.ReturnPendingCopies > 0 ? "Return request pending" :
            book.BorrowRequestPendingCopies > 0 ? "Borrow request pending" :
            book.BorrowedCopies > 0 ? "Currently borrowed" :
            "Queue available";

        private async void BtnPrimaryAction_Click(object? sender, EventArgs e)
        {
            if (_book == null || _queueLoading || _queueLoadError != null || _requestOpening ||
                IsThesisItem(_book) || IsRestrictedSection(_book.SectionName))
            {
                return;
            }

            BookDisplayItem requestedBook = _book;
            _requestOpening = true;
            _btnPrimaryAction.Enabled = false;
            try
            {
                ScannedBookDto? scannedBook = await _borrowingService.LookupBookByScanCodeAsync(requestedBook.Isbn);
                if (scannedBook == null)
                {
                    MessageBox.Show(this, "This title could not be found in the active catalog.", "Book unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using BorrowingForm form = new(_borrowingService, scannedBook);
                if (form.ShowDialog(FindForm()) == DialogResult.OK &&
                    string.Equals(_book?.Isbn, requestedBook.Isbn, StringComparison.OrdinalIgnoreCase))
                {
                    await RefreshQueueAsync(requestedBook);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not submit the borrowing request: {ex.Message}", "Borrowing request unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _requestOpening = false;
                if (!IsDisposed && _book != null) UpdateActionButtonState(_book);
            }
        }

        private void RenderQueueSection()
        {
            _lblQueueCountBadge.Text = _queueLoading ? "Loading..." : $"{_queue.Count} waiting";
            _tblQueueRows.Controls.Clear();
            _tblQueueRows.RowStyles.Clear();

            BookQueueEntry? ready = _queue.FirstOrDefault();
            _lblNextBorrower.Text = ready != null ? $"{ready.BorrowerName} is next in line" : "Queue is currently empty";
            _lblPickupTimer.Text = _queueLoading
                ? "Loading live queue from the catalog..."
                : _queueLoadError != null
                    ? $"Could not load queue: {_queueLoadError}"
                    : ready?.IsReadyForPickup == true
                        ? $"Reserved copy pickup deadline: {ready.PickupDeadlineText ?? "within 12 hours"}. Bring your borrower ID to the library desk for checkout."
                        : ready != null
                            ? "Queue places are assigned in order. The pickup window starts when a copy is assigned."
                            : "No borrowers waiting — locate the book on the floor map and scan it to borrow.";

            _tblQueueRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            string[] headers = { "#", "BORROWER", "JOINED", "STATUS" };
            for (int c = 0; c < headers.Length; c++)
            {
                _tblQueueRows.Controls.Add(
                    new Label
                    {
                        Text = headers[c],
                        Font = BooklatTheme.CaptionFont,
                        ForeColor = BooklatTheme.TextSecondary,
                        AutoSize = true,
                        Margin = new Padding(0, 8, 0, 0)
                    },
                    c,
                    0);
            }

            if (_queue.Count == 0)
            {
                _tblQueueRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
                _tblQueueRows.Controls.Add(
                    new Label
                    {
                        Text = _queueLoading ? "Loading queue..." : _queueLoadError != null ? "Queue data could not be loaded." : "No active queue entries for this title.",
                        Font = BooklatTheme.BodyFont,
                        ForeColor = BooklatTheme.TextSecondary,
                        AutoSize = true,
                        Margin = new Padding(0, 10, 0, 0)
                    },
                    1,
                    1);
                return;
            }

            for (int i = 0; i < Math.Min(4, _queue.Count); i++)
            {
                BookQueueEntry entry = _queue[i];
                int row = i + 1;
                _tblQueueRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
                _tblQueueRows.Controls.Add(new Label { Text = entry.Position.ToString(), Font = BooklatTheme.BodyFont, ForeColor = BooklatTheme.TextSecondary, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, row);
                _tblQueueRows.Controls.Add(new Label { Text = entry.BorrowerName, Font = BooklatTheme.BoldFont, ForeColor = BooklatTheme.TextPrimary, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 1, row);
                _tblQueueRows.Controls.Add(new Label { Text = entry.JoinedText, Font = BooklatTheme.BodyFont, ForeColor = BooklatTheme.TextSecondary, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 2, row);
                _tblQueueRows.Controls.Add(
                    new Label
                    {
                        Text = entry.Status,
                        AutoSize = true,
                        Font = BooklatTheme.SmallBoldFont,
                        BackColor = entry.IsReadyForPickup ? BooklatTheme.AccentGold : BooklatTheme.SurfaceSubtle,
                        ForeColor = BooklatTheme.Primary,
                        Padding = new Padding(8, 3, 8, 3),
                        Margin = new Padding(0, 6, 0, 0)
                    },
                    3,
                    row);
            }
        }

        private static (string Value, string Sub) GetSectionBorrowLimit(string s) =>
            s.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase) ? ("3 days", "Filipiniana rule") :
            s.Contains("Reserved", StringComparison.OrdinalIgnoreCase) ? ("1 day", "Room-use / Reserved") :
            s.Contains("Reference", StringComparison.OrdinalIgnoreCase) ? ("In-library", "Reference only") :
            ("5 days", "Circulation rule");
    }
}
