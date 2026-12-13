#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Common;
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
        bool IsReadyForPickup);

    public partial class ucBookDetails : UserControl
    {
        private BookDisplayItem? _book;
        private List<BookQueueEntry> _queue = new();
        private readonly Button _btnLocateOnMap;
        private readonly Panel _pnlBorrowRulesBar;

        public event EventHandler? BackToBrowseRequested;
        public event EventHandler<BookDisplayItem>? BorrowRequested;
        public event EventHandler<BookDisplayItem>? QueueRequested;

        public ucBookDetails()
        {
            InitializeComponent();
            AutoScaleMode = AutoScaleMode.None;
            BooklatTheme.ApplyViewCanvas(this);

            _btnLocateOnMap = new Button
            {
                Name = "_btnLocateOnMap",
                Text = "Locate on floor map",
                Size = new Size(176, 36),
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

            _lblHowItWorks.Visible = false;
            _pnlBorrowRulesBar = BorrowRulesBannerRenderer.CreateBanner();
            if (!_pnlQueueCard.Controls.Contains(_pnlBorrowRulesBar))
            {
                _pnlQueueCard.Controls.Add(_pnlBorrowRulesBar);
            }

            _btnBackToBrowse.Click += (_, _) => BackToBrowseRequested?.Invoke(this, EventArgs.Empty);
            _btnPrimaryAction.Click += BtnPrimaryAction_Click;

            Resize += (_, _) => LayoutResponsive();
            Load += (_, _) => LayoutResponsive();
        }

        private void OpenFloorMapDialog()
        {
            using var dlg = new frmFloorMap(
                _book?.Title ?? "Selected Book",
                _book?.SectionName ?? "Circulation",
                _book?.ShelfOrRemarks ?? string.Empty);
            dlg.ShowDialog(FindForm());
        }

        private void LayoutResponsive()
        {
            const int left = 28;
            const int right = 28;
            const int rightCol = 268;
            const int bottomTop = 456;
            const int bottomH = 430;

            int totalW = Math.Max(1050, ClientSize.Width);
            int rightW = Math.Max(640, totalW - rightCol - right);

            int actionTop = _lblAuthor.Visible ? 138 : 102;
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

            int fullBottomW = Math.Max(640, totalW - left - right);
            _pnlQueueCard.Location = new Point(left, bottomTop);
            _pnlQueueCard.Size = new Size(fullBottomW, bottomH);
            _lblQueueCountBadge.Location = new Point(Math.Max(160, fullBottomW - _lblQueueCountBadge.Width - 18), 14);
            _pnlNextInLineBanner.Size = new Size(Math.Max(240, fullBottomW - 36), 84);
            _tblQueueRows.Size = new Size(Math.Max(240, fullBottomW - 36), 220);

            BorrowRulesBannerRenderer.LayoutBanner(
                _pnlBorrowRulesBar,
                x: 18,
                y: bottomH - 52,
                width: Math.Max(240, fullBottomW - 36));
        }

        public void LoadBook(BookDisplayItem book, IEnumerable<BookQueueEntry>? queueEntries = null)
        {
            _book = book ?? throw new ArgumentNullException(nameof(book));
            _queue = queueEntries?.ToList() ?? GetDefaultPreviewQueue();

            string section = string.IsNullOrWhiteSpace(book.SectionName) ? "Circulation" : book.SectionName.Trim();
            string author = (book.Author ?? string.Empty).Trim();
            bool hasRealAuthor = !string.IsNullOrWhiteSpace(author) &&
                                 !author.Equals("STI Library Catalog", StringComparison.OrdinalIgnoreCase);

            _lblTitle.Text = book.Title;
            _lblAuthor.Text = author;
            _lblAuthor.Visible = hasRealAuthor;
            _lblCoverTitle.Text = book.Title;
            _lblCoverAuthor.Text = author;
            _lblSynopsisBody.Text = SampleUiData.GetSynopsis(book);

            Image? cover = BookCoverService.TryLoadCachedCover(book.Isbn);
            _pnlCover.BackgroundImage = cover;
            _pnlCover.BackgroundImageLayout = ImageLayout.Stretch;
            _lblCoverTitle.Visible = cover == null;
            _lblCoverAuthor.Visible = cover == null && hasRealAuthor;

            var (limitShort, limitSub) = GetSectionBorrowLimit(section);
            _lblDetailSectionValue.Text = section;
            _lblDetailSectionSub.Text = "Catalog section";

            _lblDetailLimitValue.Text = limitShort;
            _lblDetailLimitSub.Text = limitSub;

            _lblDetailPickupValue.Text = "Pending admin";
            _lblDetailPickupSub.Text = "12-hr hold once approved";

            UpdateActionButtonState(book);
            RenderQueueSection();
            LayoutResponsive();
        }

        private void UpdateActionButtonState(BookDisplayItem book)
        {
            int available = book.AvailableCopies;
            int total = Math.Max(available, book.TotalCopies);

            if (available > 0)
            {
                _btnPrimaryAction.Enabled = true;
                _btnPrimaryAction.Cursor = Cursors.Hand;
                _btnPrimaryAction.Text = "Join queue / Request";
                BooklatTheme.ApplyButtonStyle(_btnPrimaryAction, ButtonRole.Primary);
                _btnPrimaryAction.Font = BooklatTheme.BoldFont;
                _btnPrimaryAction.BackColor = BooklatTheme.AccentGold;
                _btnPrimaryAction.ForeColor = BooklatTheme.Primary;
                _btnPrimaryAction.FlatAppearance.BorderColor = BooklatTheme.Primary;
                _btnPrimaryAction.FlatAppearance.BorderSize = 1;

                if (available > 1)
                {
                    _lblAvailabilityBadge.BackColor = Color.FromArgb(222, 245, 231);
                    _lblAvailabilityBadge.ForeColor = BooklatTheme.Success;
                    _lblAvailabilityBadge.Text = "Available";
                    _lblCopiesBreakdown.Text = $"{available} of {total} copies on the shelf\nJoin queue / request requires admin approval";
                }
                else
                {
                    _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 243, 199);
                    _lblAvailabilityBadge.ForeColor = BooklatTheme.Primary;
                    _lblAvailabilityBadge.Text = "Last copy available";
                    _lblCopiesBreakdown.Text = $"1 of {total} copies left\nQueue required for final copy";
                }
            }
            else
            {
                _btnPrimaryAction.Enabled = false;
                _btnPrimaryAction.Cursor = Cursors.Default;
                _btnPrimaryAction.Text = "Join queue / Request";
                BooklatTheme.ApplyButtonStyle(_btnPrimaryAction, ButtonRole.Secondary);
                _btnPrimaryAction.Font = BooklatTheme.BoldFont;
                _btnPrimaryAction.BackColor = Color.FromArgb(215, 219, 226);
                _btnPrimaryAction.ForeColor = Color.FromArgb(125, 133, 145);
                _btnPrimaryAction.FlatAppearance.BorderColor = Color.FromArgb(185, 191, 200);
                _btnPrimaryAction.FlatAppearance.BorderSize = 1;

                _lblAvailabilityBadge.BackColor = Color.FromArgb(254, 226, 226);
                _lblAvailabilityBadge.ForeColor = BooklatTheme.Danger;
                _lblAvailabilityBadge.Text = "Unavailable";
                _lblCopiesBreakdown.Text = $"0 of {total} copies on the shelf\nNo copies available";
            }
        }

        private void BtnPrimaryAction_Click(object? sender, EventArgs e)
        {
            if (_book == null || _book.AvailableCopies <= 0)
            {
                return;
            }

            if (_book.AvailableCopies > 1)
            {
                BorrowRequested?.Invoke(this, _book);
            }
            else
            {
                QueueRequested?.Invoke(this, _book);
            }

            _queue.Add(new BookQueueEntry(
                _queue.Count + 1,
                "You (Current Borrower)",
                "Just now",
                "Pending admin approval",
                false));

            _lblDetailPickupValue.Text = "Pending admin";
            RenderQueueSection();

            MessageBox.Show(
                this,
                $"Queue/borrow request submitted at position #{_queue.Count} for \"{_book.Title}\".\n\nStatus: Pending admin approval — a librarian must approve it before pickup/checkout (12-hour pickup window once notified).",
                "Request Submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RenderQueueSection()
        {
            _lblQueueCountBadge.Text = $"{_queue.Count} waiting";
            _tblQueueRows.Controls.Clear();
            _tblQueueRows.RowStyles.Clear();

            BookQueueEntry? ready = _queue.FirstOrDefault(q => q.IsReadyForPickup) ?? _queue.FirstOrDefault();
            _lblNextBorrower.Text = ready != null ? $"{ready.BorrowerName} is next in line" : "Queue is currently empty";
            _pnlPickupProgressFill.Visible = ready != null;
            _lblPickupTimer.Text = ready != null
                ? "Pickup window: 7h 20m left of 12h once approved. Requests require librarian approval."
                : "No borrowers waiting for this title.";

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

        private static List<BookQueueEntry> GetDefaultPreviewQueue() => new()
        {
            new BookQueueEntry(1, "Maria L.", "Dec 6, 2:10 PM", "Ready for pickup", true),
            new BookQueueEntry(2, "Ana C.", "Dec 6, 3:10 PM", "Waiting", false),
            new BookQueueEntry(3, "J. Reyes", "Dec 7, 8:45 AM", "Waiting", false)
        };
    }
}