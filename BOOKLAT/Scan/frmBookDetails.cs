#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Browse
{
    /// <summary>
    /// Borrower-facing book info that is not on BookDisplayItem yet.
    /// Fill these from your database; anything left unset shows "—".
    /// Do NOT add accession number, cost, acquisition source, date received or remarks here.
    /// </summary>
    public sealed record BookExtraInfo(
        string Year = "—",
        string Pages = "—",
        string Publisher = "—",
        string CallNumber = "—",
        string Edition = "—");

    public enum QueueStatus
    {
        Waiting,
        ReadyForPickup
    }

    public sealed record QueueEntry(
        int Position,
        string BorrowerDisplay,          // already masked, e.g. "Maria L."
        DateTime JoinedAt,
        QueueStatus Status,
        DateTime? PickupDeadline = null)
    {
        /// <summary>"Maria" + "Lopez" → "Maria L." so other students' full names are never shown.</summary>
        public static string Mask(string firstName, string lastName)
        {
            string first = (firstName ?? string.Empty).Trim();
            string last = (lastName ?? string.Empty).Trim();
            return last.Length == 0 ? first : $"{first} {char.ToUpperInvariant(last[0])}.";
        }
    }

    public partial class frmBookDetails : Form
    {
        private const int PickupWindowHours = 12;

        private readonly BookDisplayItem _book;
        private readonly BookExtraInfo _extra;
        private readonly IReadOnlyList<QueueEntry> _queue;

        public frmBookDetails(
            BookDisplayItem book,
            BookExtraInfo? extra = null,
            IReadOnlyList<QueueEntry>? queue = null)
        {
            _book = book ?? throw new ArgumentNullException(nameof(book));
            _extra = extra ?? new BookExtraInfo();
            _queue = (queue ?? Array.Empty<QueueEntry>()).OrderBy(q => q.Position).ToList();

            InitializeComponent();
            ApplyTheme();
            PopulateDetails();
            PopulateQueue();
        }

        // ───────────────────────── Theme ─────────────────────────

        private void ApplyTheme()
        {
            BooklatTheme.ApplyViewCanvas(this);

            BooklatTheme.ApplyCardBorder(pnlFactsCard);
            BooklatTheme.ApplyCardBorder(pnlSynopsisCard);
            BooklatTheme.ApplyCardBorder(pnlRulesCard);
            BooklatTheme.ApplyCardBorder(pnlQueueCard);

            lblSectionTag.Font = BooklatTheme.CaptionFont;
            lblSectionTag.ForeColor = BooklatTheme.TextSecondary;
            lblBookTitle.Font = BooklatTheme.HeroTitleFont;
            lblBookTitle.ForeColor = BooklatTheme.Primary;
            lblBookAuthor.Font = new Font("Georgia", BooklatTheme.SubHeadingFont.Size, FontStyle.Regular);
            lblBookAuthor.ForeColor = BooklatTheme.TextSecondary;

            foreach (Label cap in new[] { lblYearCap, lblPagesCap, lblPublisherCap, lblIsbnCap, lblCallNoCap, lblEditionCap })
            {
                cap.Font = BooklatTheme.SmallFont;
                cap.ForeColor = BooklatTheme.TextSecondary;
            }
            foreach (Label val in new[] { lblYear, lblPages, lblPublisher, lblIsbn, lblCallNo, lblEdition })
            {
                val.Font = BooklatTheme.SmallBoldFont;
                val.ForeColor = BooklatTheme.Primary;
            }

            foreach (Label heading in new[] { lblSynopsisHeading, lblRulesHeading, lblQueueHeading })
            {
                heading.Font = BooklatTheme.SubHeadingFont;
                heading.ForeColor = BooklatTheme.Primary;
            }
            lblSynopsisBody.Font = BooklatTheme.SmallFont;
            lblSynopsisBody.ForeColor = BooklatTheme.TextSecondary;
            lblRulesBody.Font = BooklatTheme.SmallFont;
            lblRulesBody.ForeColor = BooklatTheme.TextSecondary;
            lblQueueNote.Font = BooklatTheme.SmallFont;
            lblQueueNote.ForeColor = BooklatTheme.TextSecondary;
            lblQueueBadge.Font = BooklatTheme.CaptionFont;
            lblQueueBadge.ForeColor = BooklatTheme.Primary;

            lblAvailabilityBanner.Font = BooklatTheme.SmallBoldFont;
            lblCopiesHint.Font = BooklatTheme.SmallFont;
            lblCopiesHint.ForeColor = BooklatTheme.TextSecondary;

            BooklatTheme.ApplyButtonStyle(btnLocateBook, ButtonRole.Secondary);
            BooklatTheme.ApplyButtonStyle(btnClose, ButtonRole.Primary);

            StyleQueueGrid();
        }

        private void StyleQueueGrid()
        {
            dgvQueue.BackgroundColor = BooklatTheme.Surface;
            dgvQueue.BorderStyle = BorderStyle.None;
            dgvQueue.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvQueue.GridColor = BooklatTheme.BorderWarm;
            dgvQueue.EnableHeadersVisualStyles = false;
            dgvQueue.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvQueue.ColumnHeadersHeight = 32;
            dgvQueue.RowTemplate.Height = 32;

            dgvQueue.ColumnHeadersDefaultCellStyle.BackColor = BooklatTheme.SurfaceSubtle;
            dgvQueue.ColumnHeadersDefaultCellStyle.ForeColor = BooklatTheme.TextSecondary;
            dgvQueue.ColumnHeadersDefaultCellStyle.Font = BooklatTheme.CaptionFont;
            dgvQueue.ColumnHeadersDefaultCellStyle.SelectionBackColor = BooklatTheme.SurfaceSubtle;
            dgvQueue.ColumnHeadersDefaultCellStyle.SelectionForeColor = BooklatTheme.TextSecondary;

            dgvQueue.DefaultCellStyle.BackColor = BooklatTheme.Surface;
            dgvQueue.DefaultCellStyle.ForeColor = BooklatTheme.TextPrimary;
            dgvQueue.DefaultCellStyle.Font = BooklatTheme.SmallFont;
            dgvQueue.DefaultCellStyle.SelectionBackColor = BooklatTheme.Surface;   // no blue selection bar
            dgvQueue.DefaultCellStyle.SelectionForeColor = BooklatTheme.TextPrimary;
        }

        // ───────────────────────── Content ─────────────────────────

        private void PopulateDetails()
        {
            string section = string.IsNullOrWhiteSpace(_book.SectionName) ? "Circulation" : _book.SectionName.Trim();

            Text = $"Book details · {_book.Title}";
            lblSectionTag.Text = section.ToUpperInvariant();
            lblBookTitle.Text = _book.Title;
            lblBookAuthor.Text = _book.Author;

            lblYear.Text = _extra.Year;
            lblPages.Text = _extra.Pages;
            lblPublisher.Text = _extra.Publisher;
            lblIsbn.Text = string.IsNullOrWhiteSpace(_book.Isbn) ? "—" : _book.Isbn;
            lblCallNo.Text = _extra.CallNumber;
            lblEdition.Text = _extra.Edition;

            lblSynopsisBody.Text = SampleUiData.GetSynopsis(_book);

            bool isFilipiniana = section.Contains("Filipiniana", StringComparison.OrdinalIgnoreCase);
            string limit = isFilipiniana ? "Filipiniana books are lent for 3 days." : "Circulation books are lent for 5 days.";
            lblRulesBody.Text =
                $"{limit} Teacher accounts have no time limit. " +
                $"A borrow request is approved by a librarian. When a queued book is ready, it is held for you for {PickupWindowHours} hours.";

            // Cover
            Image? cached = BookCoverService.TryLoadCachedCover(_book.Isbn);
            pbBookCover.Image = cached;

            // Availability: a copy held for the next person in the queue is not open to others.
            int available = Math.Max(0, _book.AvailableCopies);
            int total = Math.Max(available, _book.TotalCopies);
            int held = _queue.Count(q => q.Status == QueueStatus.ReadyForPickup);
            int openNow = Math.Max(0, available - held);

            if (openNow > 0)
            {
                lblAvailabilityBanner.Text = "Available";
                lblAvailabilityBanner.BackColor = Color.FromArgb(222, 245, 231);
                lblAvailabilityBanner.ForeColor = BooklatTheme.Success;
                lblCopiesHint.Text = held > 0
                    ? $"{available} of {total} on the shelf\n{held} held for the queue · {openNow} open now"
                    : $"{available} of {total} copies on the shelf";
            }
            else
            {
                lblAvailabilityBanner.Text = "Unavailable";
                lblAvailabilityBanner.BackColor = Color.FromArgb(254, 226, 226);
                lblAvailabilityBanner.ForeColor = BooklatTheme.Danger;
                lblCopiesHint.Text = available > 0
                    ? $"{available} of {total} on the shelf\nheld for the queue"
                    : $"0 of {total} copies on the shelf";
            }

            StyleLocateButton();
        }

        private void PopulateQueue()
        {
            dgvQueue.Rows.Clear();

            int waiting = _queue.Count;
            lblQueueBadge.Text = waiting == 1 ? "1 waiting" : $"{waiting} waiting";
            lblQueueBadge.BackColor = waiting > 0 ? BooklatTheme.AccentGold : BooklatTheme.SurfaceSubtle;

            if (waiting == 0)
            {
                lblQueueNote.Text = "No one is in the queue for this book.";
                return;
            }

            QueueEntry? ready = _queue.FirstOrDefault(q => q.Status == QueueStatus.ReadyForPickup);
            lblQueueNote.Text = ready?.PickupDeadline is DateTime deadline
                ? $"{ready.BorrowerDisplay} is next and has until {deadline:h:mm tt} to pick up the copy. " +
                  "If it is not claimed, it passes to the next person or returns to the shelf."
                : "Copies are offered in order. A ready copy is held for 12 hours before it passes on.";

            foreach (QueueEntry entry in _queue)
            {
                int row = dgvQueue.Rows.Add(
                    entry.Position,
                    entry.BorrowerDisplay,
                    entry.JoinedAt.ToString("MMM d, h:mm tt"),
                    entry.Status == QueueStatus.ReadyForPickup ? "Ready for pickup" : "Waiting");

                if (entry.Status == QueueStatus.ReadyForPickup)
                {
                    DataGridViewCellStyle highlight = dgvQueue.Rows[row].DefaultCellStyle;
                    highlight.BackColor = Color.FromArgb(254, 243, 199);
                    highlight.SelectionBackColor = Color.FromArgb(254, 243, 199);
                    highlight.Font = BooklatTheme.SmallBoldFont;
                }
            }
        }

        // ───────────────────────── Cover / buttons ─────────────────────────

        private void PbBookCover_Paint(object? sender, PaintEventArgs e)
        {
            if (pbBookCover.Image != null) return;

            Graphics g = e.Graphics;
            using var gold = new SolidBrush(BooklatTheme.AccentGold);
            using var white = new SolidBrush(Color.White);
            using var titleFont = BooklatTheme.CoverTitleFont;
            using var authorFont = BooklatTheme.CoverAuthorFont;

            g.FillRectangle(gold, 18, 20, 40, 4);

            var titleBox = new RectangleF(18, 34, pbBookCover.Width - 36, pbBookCover.Height - 100);
            g.DrawString(_book.Title, titleFont, white, titleBox);

            using var authorFormat = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            var authorBox = new RectangleF(18, pbBookCover.Height - 44, pbBookCover.Width - 36, 28);
            g.DrawString(_book.Author, authorFont, white, authorBox, authorFormat);
        }

        private void StyleLocateButton()
        {
            btnLocateBook.BackColor = BooklatTheme.Surface;
            btnLocateBook.ForeColor = BooklatTheme.Primary;
            btnLocateBook.FlatAppearance.BorderColor = BooklatTheme.Primary;
            btnLocateBook.Font = BooklatTheme.SmallBoldFont;
        }

        private void btnLocateBook_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmFloorMap(
                _book.Title,
                string.IsNullOrWhiteSpace(_book.SectionName) ? "Circulation" : _book.SectionName,
                _book.ShelfOrRemarks ?? string.Empty);
            dlg.ShowDialog(this);
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}