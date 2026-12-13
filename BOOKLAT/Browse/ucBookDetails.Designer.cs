#nullable enable
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;
using Button = System.Windows.Forms.Button;
using Control = System.Windows.Forms.Control;
using Label = System.Windows.Forms.Label;
using Panel = System.Windows.Forms.Panel;

namespace BOOKLAT.UI.Browse
{
    partial class ucBookDetails
    {
        private Button _btnBackToBrowse = null!;
        private Button _btnPrimaryAction = null!;
        private Panel _pnlCover = null!;
        private Panel _pnlSynopsisCard = null!;
        private Panel _pnlDetailsCard = null!;
        private Panel _pnlDetailSectionCard = null!;
        private Panel _pnlDetailLimitCard = null!;
        private Panel _pnlDetailPickupCard = null!;
        private Panel _pnlQueueCard = null!;
        private Panel _pnlNextInLineBanner = null!;
        private Panel _pnlPickupProgressFill = null!;
        private Panel _pnlMapCard = null!;
        private Panel _pnlMapCanvas = null!;
        private Label _lblCoverTitle = null!;
        private Label _lblCoverAuthor = null!;
        private Label _lblAvailabilityBadge = null!;
        private Label _lblCopiesBreakdown = null!;
        private Label _lblTitle = null!;
        private Label _lblAuthor = null!;
        private Label _lblSynopsisBody = null!;
        private Label _lblDetailSectionValue = null!;
        private Label _lblDetailSectionSub = null!;
        private Label _lblDetailLimitValue = null!;
        private Label _lblDetailLimitSub = null!;
        private Label _lblDetailPickupValue = null!;
        private Label _lblDetailPickupSub = null!;
        private Label _lblQueueCountBadge = null!;
        private Label _lblNextBorrower = null!;
        private Label _lblPickupTimer = null!;
        private Label _lblHowItWorks = null!;
        private Label _lblMapShelfBadge = null!;
        private Label _lblMapFooter = null!;
        private TableLayoutPanel _tblQueueRows = null!;

        private void InitializeComponent()
        {
            AutoScroll = true;
            Size = new Size(1400, 920);
            BooklatTheme.ApplyViewCanvas(this);

            _btnBackToBrowse = MakeButton("← Back to Browse", new Point(28, 14), new Size(164, 34), ButtonRole.Secondary);
            _btnBackToBrowse.Font = BooklatTheme.SmallBoldFont;

            _pnlCover = new Panel { Location = new Point(28, 60), Size = new Size(216, 286), BackColor = Color.FromArgb(36, 72, 152) };
            _pnlCover.Controls.Add(new Panel { Location = new Point(0, 0), Size = new Size(11, 286), BackColor = Color.FromArgb(30, 0, 0, 0) });
            _pnlCover.Controls.Add(new Panel { Location = new Point(24, 20), Size = new Size(30, 4), BackColor = BooklatTheme.AccentGold });
            _lblCoverTitle = new Label { Font = BooklatTheme.CoverTitleFont, ForeColor = Color.White, Location = new Point(24, 34), Size = new Size(174, 165), BackColor = Color.Transparent };
            _lblCoverAuthor = new Label { Font = BooklatTheme.CoverAuthorFont, ForeColor = Color.FromArgb(235, 255, 255, 255), Location = new Point(24, 248), Size = new Size(174, 26), AutoEllipsis = true, BackColor = Color.Transparent };
            _pnlCover.Controls.AddRange(new Control[] { _lblCoverTitle, _lblCoverAuthor });

            _lblAvailabilityBadge = new Label { Location = new Point(28, 356), Size = new Size(216, 38), Font = BooklatTheme.BoldFont, TextAlign = ContentAlignment.MiddleCenter };
            _lblCopiesBreakdown = new Label { Location = new Point(28, 400), Size = new Size(216, 44), Font = BooklatTheme.SmallFont, ForeColor = BooklatTheme.TextSecondary, TextAlign = ContentAlignment.TopCenter };

            _lblTitle = new Label { Font = BooklatTheme.HeroTitleFont, ForeColor = BooklatTheme.TextPrimary, AutoSize = true, Location = new Point(264, 52) };
            _lblAuthor = new Label { Font = BooklatTheme.PageTitleFont, ForeColor = BooklatTheme.TextSecondary, AutoSize = true, Location = new Point(268, 98) };
            _btnPrimaryAction = MakeButton("Borrow book", new Point(268, 138), new Size(175, 40), ButtonRole.Primary);
            _btnPrimaryAction.Font = BooklatTheme.BoldFont;

            _pnlSynopsisCard = MakeCard(new Point(268, 190), new Size(920, 88));
            _pnlSynopsisCard.Controls.Add(MakeSectionLabel("Synopsis", new Point(16, 10), BooklatTheme.SubHeadingFont, BooklatTheme.TextPrimary));
            _lblSynopsisBody = new Label { Font = BooklatTheme.BodyFont, ForeColor = BooklatTheme.TextSecondary, Location = new Point(16, 36), Size = new Size(886, 44) };
            _pnlSynopsisCard.Controls.Add(_lblSynopsisBody);

            // Dashboard-style stat tiles inside Book details
            _pnlDetailsCard = new Panel { Location = new Point(268, 288), Size = new Size(920, 124) };
            BooklatTheme.ApplyCanvas(_pnlDetailsCard);

            (_pnlDetailSectionCard, _lblDetailSectionValue, _lblDetailSectionSub) =
                MakeStatTile("Section", BooklatTheme.Primary);
            (_pnlDetailLimitCard, _lblDetailLimitValue, _lblDetailLimitSub) =
                MakeStatTile("Borrow limit", BooklatTheme.AccentGold);
            (_pnlDetailPickupCard, _lblDetailPickupValue, _lblDetailPickupSub) =
                MakeStatTile("Pickup window", Color.FromArgb(14, 116, 144));

            _pnlDetailsCard.Controls.AddRange(new Control[]
            {
                _pnlDetailSectionCard,
                _pnlDetailLimitCard,
                _pnlDetailPickupCard
            });

            _pnlQueueCard = MakeCard(new Point(28, 456), new Size(620, 430));
            _lblQueueCountBadge = new Label { BackColor = BooklatTheme.AccentGold, ForeColor = BooklatTheme.Primary, Font = BooklatTheme.SmallBoldFont, AutoSize = true, Padding = new Padding(10, 4, 10, 4), Location = new Point(512, 14) };
            _pnlNextInLineBanner = new Panel { Location = new Point(18, 50), Size = new Size(584, 84), BackColor = BooklatTheme.Canvas };
            _lblNextBorrower = MakeSectionLabel("", new Point(12, 8), BooklatTheme.BoldFont, BooklatTheme.TextPrimary);
            Panel track = new() { Location = new Point(12, 34), Size = new Size(560, 5), BackColor = BooklatTheme.BorderWarm };
            _pnlPickupProgressFill = new Panel { Location = new Point(0, 0), Size = new Size(340, 5), BackColor = BooklatTheme.AccentGold };
            track.Controls.Add(_pnlPickupProgressFill);
            _lblPickupTimer = new Label { Font = BooklatTheme.SmallFont, ForeColor = BooklatTheme.TextSecondary, Location = new Point(12, 45), Size = new Size(560, 32) };
            _pnlNextInLineBanner.Controls.AddRange(new Control[] { _lblNextBorrower, track, _lblPickupTimer });

            _tblQueueRows = new TableLayoutPanel { Location = new Point(18, 142), Size = new Size(584, 220), ColumnCount = 4, RowCount = 5 };
            _tblQueueRows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            _tblQueueRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            _tblQueueRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            _tblQueueRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            _lblHowItWorks = new Label { Text = "HOW IT WORKS:  > 1 copy available: borrow now  •  1 copy left: join queue  •  12-hr pickup window.", Font = BooklatTheme.SmallFont, ForeColor = BooklatTheme.TextSecondary, Location = new Point(18, 378), Size = new Size(584, 40) };
            _pnlQueueCard.Controls.AddRange(new Control[] { MakeSectionLabel("Queue for this book", new Point(18, 14), BooklatTheme.SubHeadingFont, BooklatTheme.TextPrimary), _lblQueueCountBadge, _pnlNextInLineBanner, _tblQueueRows, _lblHowItWorks });

            _pnlMapCard = MakeCard(new Point(664, 456), new Size(524, 430));
            _lblMapShelfBadge = new Label { BackColor = BooklatTheme.SurfaceSubtle, ForeColor = BooklatTheme.Primary, Font = BooklatTheme.SmallBoldFont, AutoSize = true, Padding = new Padding(10, 4, 10, 4), Location = new Point(350, 14) };
            _pnlMapCanvas = new Panel { Location = new Point(18, 50), Size = new Size(488, 324), BackColor = BooklatTheme.Canvas, Cursor = Cursors.Hand };
            _lblMapFooter = new Label { Text = "Highlighted zone shows this book's section. Click map to enlarge.", Font = BooklatTheme.SmallFont, ForeColor = BooklatTheme.TextSecondary, Location = new Point(18, 384), Size = new Size(488, 34) };
            _pnlMapCard.Controls.AddRange(new Control[] { MakeSectionLabel("Library floor map", new Point(18, 14), BooklatTheme.SubHeadingFont, BooklatTheme.TextPrimary), _lblMapShelfBadge, _pnlMapCanvas, _lblMapFooter });

            Controls.AddRange(new Control[] { _btnBackToBrowse, _pnlCover, _lblAvailabilityBadge, _lblCopiesBreakdown, _lblTitle, _lblAuthor, _btnPrimaryAction, _pnlSynopsisCard, _pnlDetailsCard, _pnlQueueCard, _pnlMapCard });
        }

        private static (Panel Card, Label ValueLabel, Label SubLabel) MakeStatTile(string headerText, Color topAccent)
        {
            Panel card = new() { Size = new Size(296, 124) };
            BooklatTheme.ApplyCardBorder(card);

            Panel topBar = new()
            {
                Dock = DockStyle.Top,
                Height = 3,
                BackColor = topAccent
            };

            Label lblHeader = new()
            {
                Text = headerText,
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(16, 14),
                Size = new Size(264, 20),
                AutoEllipsis = true
            };

            Label lblValue = new()
            {
                Text = "—",
                Font = BooklatTheme.PageTitleFont,
                ForeColor = BooklatTheme.TextPrimary,
                Location = new Point(16, 38),
                Size = new Size(264, 38),
                AutoEllipsis = true
            };

            Label lblSub = new()
            {
                Text = string.Empty,
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(16, 84),
                Size = new Size(264, 22),
                AutoEllipsis = true
            };

            card.Controls.AddRange(new Control[] { lblHeader, lblValue, lblSub, topBar });
            topBar.BringToFront();
            return (card, lblValue, lblSub);
        }

        private static Button MakeButton(string text, Point loc, Size size, ButtonRole role)
        {
            Button btn = new() { Text = text, Location = loc, Size = size, Cursor = Cursors.Hand };
            BooklatTheme.ApplyButtonStyle(btn, role);
            return btn;
        }

        private static Panel MakeCard(Point loc, Size size)
        {
            Panel p = new() { Location = loc, Size = size };
            BooklatTheme.ApplyCardBorder(p);
            return p;
        }

        private static Label MakeSectionLabel(string text, Point loc, Font font, Color color) =>
            new() { Text = text, Location = loc, Font = font, ForeColor = color, AutoSize = true };
    }
}