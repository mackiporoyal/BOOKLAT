#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Browse
{
    public sealed partial class frmFloorMap : Form
    {
        private readonly string _bookTitle;
        private readonly string _sectionName;
        private readonly string _shelfOrRemarks;

        private Panel _pnlHeader = null!;
        private Label _lblTitle = null!;
        private Label _lblSectionBadge = null!;
        private Label _lblRemarks = null!;
        private Panel _pnlMapCard = null!;
        private PictureBox _pbMapCanvas = null!;
        private Panel _pnlFooter = null!;
        private Label _lblLegendHint = null!;
        private Button _btnClose = null!;

        public frmFloorMap(string bookTitle, string sectionName, string shelfOrRemarks = "")
        {
            _bookTitle = string.IsNullOrWhiteSpace(bookTitle) ? "Selected Book" : bookTitle.Trim();
            _sectionName = string.IsNullOrWhiteSpace(sectionName) ? "Circulation" : sectionName.Trim();
            _shelfOrRemarks = (shelfOrRemarks ?? string.Empty).Trim();

            InitializeDialog();
            BuildLayout();
        }

        private void InitializeDialog()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "BOOKLAT — Library Floor Map";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(640, 820);
            MinimumSize = new Size(540, 680);
            BackColor = BooklatTheme.Canvas;
            ForeColor = BooklatTheme.Primary;
            KeyPreview = true;
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    Close();
                }
            };
        }

        private void BuildLayout()
        {
            Controls.Clear();

            // Top Header
            _pnlHeader = new Panel
            {
                Location = new Point(20, 16),
                Size = new Size(ClientSize.Width - 40, 74),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = BooklatTheme.Canvas
            };

            Label lblKicker = new()
            {
                Text = "STI COLLEGE BALAGTAS • LIBRARY FLOOR PLAN",
                Font = BooklatTheme.CaptionFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            _lblTitle = new Label
            {
                Text = _bookTitle,
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(0, 20)
            };

            _lblSectionBadge = new Label
            {
                Text = _sectionName,
                Font = BooklatTheme.SmallBoldFont,
                BackColor = BooklatTheme.AccentGold,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Padding = new Padding(10, 4, 10, 4),
                Location = new Point(Math.Max(140, _pnlHeader.Width - 120), 18)
            };

            _lblRemarks = new Label
            {
                Text = string.IsNullOrWhiteSpace(_shelfOrRemarks)
                    ? $"Highlighted zone: {_sectionName}"
                    : $"Highlighted zone: {_sectionName}  •  {_shelfOrRemarks}",
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(0, 50)
            };

            _pnlHeader.Controls.AddRange(new Control[]
            {
                lblKicker,
                _lblTitle,
                _lblSectionBadge,
                _lblRemarks
            });

            // Portrait Floor Map Card
            _pnlMapCard = new Panel
            {
                Location = new Point(20, 98),
                Size = new Size(ClientSize.Width - 40, ClientSize.Height - 166),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = BooklatTheme.Surface
            };
            BooklatTheme.ApplyCardBorder(_pnlMapCard);

            _pbMapCanvas = new PictureBox
            {
                Location = new Point(12, 12),
                Size = new Size(_pnlMapCard.Width - 24, _pnlMapCard.Height - 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = BooklatTheme.Surface
            };
            _pbMapCanvas.Paint += (_, e) =>
            {
                LibraryFloorMapRenderer.Draw(e.Graphics, _pbMapCanvas.ClientRectangle, _sectionName);
            };
            _pbMapCanvas.Resize += (_, _) => _pbMapCanvas.Invalidate();

            _pnlMapCard.Controls.Add(_pbMapCanvas);

            // Bottom Footer Bar
            _pnlFooter = new Panel
            {
                Location = new Point(20, ClientSize.Height - 54),
                Size = new Size(ClientSize.Width - 40, 40),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = BooklatTheme.Canvas
            };

            _lblLegendHint = new Label
            {
                Text = "Gold highlight marks the section where this book is shelved.",
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            _btnClose = new Button
            {
                Text = "Close",
                Size = new Size(110, 34),
                Location = new Point(_pnlFooter.Width - 110, 3),
                Font = BooklatTheme.SmallBoldFont,
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyButtonStyle(_btnClose, ButtonRole.Primary);
            _btnClose.Click += (_, _) => Close();

            _pnlFooter.Controls.AddRange(new Control[] { _lblLegendHint, _btnClose });

            Controls.AddRange(new Control[]
            {
                _pnlHeader,
                _pnlMapCard,
                _pnlFooter
            });

            Resize += (_, _) => LayoutHeaderAndFooter();
            Load += (_, _) => LayoutHeaderAndFooter();
        }

        private void LayoutHeaderAndFooter()
        {
            _lblSectionBadge.Location = new Point(
                Math.Max(140, _pnlHeader.Width - _lblSectionBadge.Width),
                18);

            _btnClose.Location = new Point(
                Math.Max(140, _pnlFooter.Width - _btnClose.Width),
                3);

            _pbMapCanvas.Invalidate();
        }
    }
}