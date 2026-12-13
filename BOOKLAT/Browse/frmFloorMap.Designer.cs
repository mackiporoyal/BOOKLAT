#nullable enable
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Common
{
    partial class frmFloorMap
    {
        private Panel _pnlHeader = null!;
        private Panel _pnlMapFrame = null!;
        private Panel _pnlMapSurface = null!;
        private Panel _pnlFooter = null!;
        private Label _lblKicker = null!;
        private Label _lblBookTitle = null!;
        private Label _lblSectionBadge = null!;
        private Label _lblSubtitle = null!;
        private Label _lblFooterNote = null!;
        private Button _btnClose = null!;

        private void InitializeComponent()
        {
            _pnlHeader = new Panel
            {
                BackColor = Color.White,
                Location = new Point(0, 0),
                Size = new Size(1080, 104)
            };

            _lblKicker = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(20, 12),
                Text = "STI COLLEGE BALAGTAS • LIBRARY FLOOR PLAN"
            };

            _lblBookTitle = new Label
            {
                AutoSize = true,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = BooklatTheme.TextPrimary,
                Location = new Point(20, 32),
                MaximumSize = new Size(580, 36)
            };

            _lblSectionBadge = new Label
            {
                AutoSize = true,
                BackColor = BooklatTheme.AccentGold,
                ForeColor = BooklatTheme.Primary,
                Font = BooklatTheme.SmallBoldFont,
                Padding = new Padding(12, 6, 12, 6),
                Location = new Point(900, 34)
            };

            _lblSubtitle = new Label
            {
                AutoEllipsis = true,
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(20, 74),
                Size = new Size(1040, 22)
            };

            _pnlHeader.Controls.AddRange(new Control[]
            {
                _lblKicker,
                _lblBookTitle,
                _lblSectionBadge,
                _lblSubtitle
            });

            _pnlMapFrame = new Panel
            {
                BackColor = Color.White,
                Location = new Point(16, 112),
                Size = new Size(1048, 730)
            };
            BooklatTheme.ApplyCardBorder(_pnlMapFrame);

            _pnlMapSurface = new Panel
            {
                Location = new Point(12, 12),
                Size = new Size(1024, 706),
                BackColor = Color.FromArgb(14, 34, 72)
            };
            _pnlMapFrame.Controls.Add(_pnlMapSurface);

            _pnlFooter = new Panel
            {
                BackColor = Color.White,
                Location = new Point(0, 858),
                Size = new Size(1080, 62)
            };

            _lblFooterNote = new Label
            {
                AutoEllipsis = true,
                Font = BooklatTheme.SmallFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(20, 20),
                Size = new Size(640, 24)
            };

            _btnClose = new Button
            {
                Text = "Close",
                Size = new Size(126, 36),
                Location = new Point(934, 13),
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyButtonStyle(_btnClose, ButtonRole.Primary);

            _pnlFooter.Controls.AddRange(new Control[]
            {
                _lblFooterNote,
                _btnClose
            });

            Controls.AddRange(new Control[]
            {
                _pnlHeader,
                _pnlMapFrame,
                _pnlFooter
            });
        }
    }
}