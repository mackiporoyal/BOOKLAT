#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Helpers
{
    public sealed record BookDisplayItem(
        string Isbn,
        string Title,
        string Author,
        string SectionName,
        int TotalCopies,
        int AvailableCopies,
        int ReturnPendingCopies,
        string ShelfOrRemarks);

    public readonly record struct BookStatusPresentation(
        string Label,
        Color BadgeBackColor,
        Color BadgeForeColor,
        bool CanBorrowOrScan,
        bool CanJoinQueue);

    public static class BookDisplayRenderer
    {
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
            lblMeta.Text = $"{book.Author}  •  {book.SectionName}  •  ISBN: {book.Isbn}";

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