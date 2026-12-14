#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;
using Control = System.Windows.Forms.Control;
using Label = System.Windows.Forms.Label;
using Panel = System.Windows.Forms.Panel;

namespace BOOKLAT.UI.Common
{
    public sealed record BookDisplayItem(
        string Isbn,
        string Title,
        string Author,
        string SectionName,
        int TotalCopies,
        int AvailableCopies,
        int ReturnPendingCopies,
        string ShelfOrRemarks,
        int Pages = 0,
        string Publisher = "",
        int YearPublished = 0,
        string FileLink = "",
        int BorrowedCopies = 0,
        int BorrowRequestPendingCopies = 0);

    public readonly record struct BookStatusPresentation(
        string Label,
        Color BadgeBackColor,
        Color BadgeForeColor,
        bool CanBorrowOrScan,
        bool CanJoinQueue);

    public static class BookDisplayRenderer
    {
        public static readonly Color[] DefaultCoverPalette =
        {
            Color.FromArgb(36, 72, 152),
            Color.FromArgb(14, 92, 108),
            Color.FromArgb(16, 35, 72),
            Color.FromArgb(20, 104, 62),
            Color.FromArgb(128, 48, 28),
            Color.FromArgb(88, 36, 96),
            Color.FromArgb(34, 42, 54)
        };

        private static readonly Color BadgeAvailableBg = Color.FromArgb(220, 252, 231);
        private static readonly Color BadgeAvailableFg = Color.FromArgb(22, 101, 52);

        private static readonly Color BadgePendingBg = Color.FromArgb(254, 249, 195);
        private static readonly Color BadgePendingFg = Color.FromArgb(133, 77, 14);

        private static readonly Color BadgeUnavailableBg = Color.FromArgb(254, 226, 226);
        private static readonly Color BadgeUnavailableFg = Color.FromArgb(153, 27, 27);

        public static BookStatusPresentation GetStatusPresentation(BookDisplayItem book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));

            if (book.AvailableCopies > 0)
            {
                return new BookStatusPresentation(
                    Label: $"Available ({book.AvailableCopies} of {book.TotalCopies})",
                    BadgeBackColor: BadgeAvailableBg,
                    BadgeForeColor: BadgeAvailableFg,
                    CanBorrowOrScan: true,
                    CanJoinQueue: false);
            }

            if (book.ReturnPendingCopies > 0)
            {
                return new BookStatusPresentation(
                    Label: "Return pending",
                    BadgeBackColor: BadgePendingBg,
                    BadgeForeColor: BadgePendingFg,
                    CanBorrowOrScan: false,
                    CanJoinQueue: true);
            }

            return new BookStatusPresentation(
                Label: "Unavailable",
                BadgeBackColor: BadgeUnavailableBg,
                BadgeForeColor: BadgeUnavailableFg,
                CanBorrowOrScan: false,
                CanJoinQueue: true);
        }

        public static Panel CreateBrowseShelfCard(
            BookDisplayItem book,
            Color coverColor,
            bool isSelected,
            Action<BookDisplayItem>? onBookClick = null)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));

            const int cardWidth = 158;
            const int coverHeight = 204;

            Panel card = new()
            {
                Size = new Size(cardWidth, 274),
                Margin = new Padding(0, 0, 14, 0),
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyCanvas(card);

            Panel cover = new()
            {
                Location = new Point(0, 0),
                Size = new Size(cardWidth, coverHeight),
                BackColor = coverColor,
                Cursor = Cursors.Hand
            };

            if (isSelected)
            {
                cover.Paint += (_, e) =>
                {
                    using Pen pen = new(BooklatTheme.AccentGold, 3F);
                    e.Graphics.DrawRectangle(pen, 1.5F, 1.5F, cover.Width - 3F, cover.Height - 3F);
                };
            }

            Image? cachedCover = BookCoverService.TryLoadCachedCover(book.Isbn);
            if (cachedCover != null)
            {
                cover.BackgroundImage = cachedCover;
                cover.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                cover.Controls.Add(new Panel
                {
                    Location = new Point(0, 0),
                    Size = new Size(10, coverHeight),
                    BackColor = Color.FromArgb(30, 0, 0, 0)
                });
                cover.Controls.Add(new Panel
                {
                    Location = new Point(22, 18),
                    Size = new Size(22, 3),
                    BackColor = BooklatTheme.AccentGold
                });
                cover.Controls.Add(new Label
                {
                    Text = book.Title,
                    Font = BooklatTheme.SubHeadingFont,
                    ForeColor = Color.White,
                    Location = new Point(22, 28),
                    Size = new Size(cardWidth - 32, 100),
                    BackColor = Color.Transparent,
                    UseMnemonic = false,
                    Cursor = Cursors.Hand
                });
                cover.Controls.Add(new Label
                {
                    Text = book.Author,
                    Font = BooklatTheme.SmallFont,
                    ForeColor = Color.FromArgb(225, 255, 255, 255),
                    Location = new Point(22, coverHeight - 28),
                    Size = new Size(cardWidth - 32, 20),
                    BackColor = Color.Transparent,
                    AutoEllipsis = true,
                    UseMnemonic = false,
                    Cursor = Cursors.Hand
                });
            }

            bool available = book.AvailableCopies > 0;
            card.Controls.Add(cover);
            card.Controls.Add(new Label
            {
                Text = book.Title,
                Font = BooklatTheme.SmallBoldFont,
                ForeColor = BooklatTheme.Primary,
                Location = new Point(0, coverHeight + 4),
                Size = new Size(cardWidth, 24),
                AutoEllipsis = true,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            });
            card.Controls.Add(new Label
            {
                Text = available ? "• Available" : "• Unavailable",
                Font = BooklatTheme.CaptionFont,
                ForeColor = available ? BooklatTheme.Success : BooklatTheme.Danger,
                Location = new Point(0, coverHeight + 30),
                Size = new Size(cardWidth, 20),
                Cursor = Cursors.Hand
            });

            if (onBookClick != null)
            {
                AttachClickRecursive(card, () => onBookClick(book));
            }

            return card;
        }

        private static void AttachClickRecursive(Control root, Action action)
        {
            root.Click += (_, _) => action();
            foreach (Control child in root.Controls)
            {
                AttachClickRecursive(child, action);
            }
        }

        public static void RenderBookSummary(
            BookDisplayItem? book,
            Label lblTitle,
            Label lblMeta,
            Label lblStatusBadge,
            Label? lblNotes = null)
        {
            if (lblTitle == null) throw new ArgumentNullException(nameof(lblTitle));
            if (lblMeta == null) throw new ArgumentNullException(nameof(lblMeta));
            if (lblStatusBadge == null) throw new ArgumentNullException(nameof(lblStatusBadge));

            if (book == null)
            {
                lblTitle.Text = "No book selected";
                lblMeta.Text = "Scan an ISBN/accession code or choose a title.";
                lblStatusBadge.Text = "Idle";
                lblStatusBadge.BackColor = BooklatTheme.SurfaceSubtle;
                lblStatusBadge.ForeColor = BooklatTheme.TextSecondary;
                if (lblNotes != null) lblNotes.Text = string.Empty;
                return;
            }

            BookStatusPresentation status = GetStatusPresentation(book);

            lblTitle.Text = book.Title;
            lblMeta.Text = $"{book.Author}  •  {book.SectionName}  •  ISBN: {BOOKLAT.Models.IsbnFormatter.FormatForDisplay(book.Isbn)}";

            lblStatusBadge.Text = status.Label;
            lblStatusBadge.BackColor = status.BadgeBackColor;
            lblStatusBadge.ForeColor = status.BadgeForeColor;

            if (lblNotes != null)
            {
                lblNotes.Text = string.IsNullOrWhiteSpace(book.ShelfOrRemarks)
                    ? string.Empty
                    : $"Location / Note: {book.ShelfOrRemarks}";
            }
        }

        public static void RenderBookGrid(DataGridView grid, IEnumerable<BookDisplayItem> books)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            if (books == null) throw new ArgumentNullException(nameof(books));

            grid.Rows.Clear();

            foreach (BookDisplayItem book in books)
            {
                BookStatusPresentation status = GetStatusPresentation(book);
                int rowIndex = grid.Rows.Add(
                    book.Isbn,
                    book.Title,
                    book.Author,
                    book.SectionName,
                    status.Label,
                    book.ShelfOrRemarks);

                if (grid.Columns.Contains("colStatus"))
                {
                    DataGridViewCell statusCell = grid.Rows[rowIndex].Cells["colStatus"];
                    statusCell.Style.BackColor = status.BadgeBackColor;
                    statusCell.Style.ForeColor = status.BadgeForeColor;
                    statusCell.Style.SelectionBackColor = status.BadgeBackColor;
                    statusCell.Style.SelectionForeColor = status.BadgeForeColor;
                }
            }
        }
    }
}