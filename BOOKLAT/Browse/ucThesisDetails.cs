#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Browse
{
    public sealed class ucThesisDetails : UserControl
    {
        private readonly Button _btnBack;
        private readonly Button _btnLocateOnMap;
        private readonly Label _lblTitle;
        private readonly Label _lblAuthor;
        private readonly Label _lblSynopsis;
        private readonly Label _lblQrValue;
        private readonly PictureBox _pbQr;
        private readonly Panel _pnlSynopsis;
        private readonly Panel _pnlMetadata;
        private readonly Panel _pnlQrCard;
        private string _qrPayload = string.Empty;

        public event EventHandler? BackToBrowseRequested;

        public ucThesisDetails()
        {
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = BooklatTheme.Canvas;
            BooklatTheme.ApplyViewCanvas(this);

            _btnBack = new Button
            {
                Text = "← Back to Browse",
                Size = new Size(164, 34),
                Font = BooklatTheme.SmallBoldFont,
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyButtonStyle(_btnBack, ButtonRole.Secondary);
            _btnBack.Click += (_, _) => BackToBrowseRequested?.Invoke(this, EventArgs.Empty);

            _lblTitle = new Label
            {
                AutoSize = true,
                Font = BooklatTheme.HeroTitleFont,
                ForeColor = BooklatTheme.TextPrimary
            };
            _lblAuthor = new Label
            {
                AutoSize = true,
                Font = BooklatTheme.PageTitleFont,
                ForeColor = BooklatTheme.TextSecondary
            };

            _btnLocateOnMap = new Button
            {
                Text = "Locate on floor map",
                Size = new Size(192, 36),
                Font = BooklatTheme.SmallBoldFont,
                Cursor = Cursors.Hand
            };
            BooklatTheme.ApplyButtonStyle(_btnLocateOnMap, ButtonRole.Secondary);
            _btnLocateOnMap.Click += (_, _) => OpenFloorMapDialog();

            _pnlSynopsis = CreateCard();
            _pnlSynopsis.Controls.Add(CreateSectionHeading("THESIS ABSTRACT", new Point(18, 14)));
            _lblSynopsis = new Label
            {
                Font = BooklatTheme.BodyFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(18, 43),
                AutoEllipsis = true
            };
            _pnlSynopsis.Controls.Add(_lblSynopsis);

            _pnlMetadata = CreateCard();
            AddMetadataTile(_pnlMetadata, "COLLECTION", "Thesis Archive", 18);
            AddMetadataTile(_pnlMetadata, "ACCESS", "QR code only", 300);
            AddMetadataTile(_pnlMetadata, "BORROWING", "Not available", 582);

            _pnlQrCard = CreateCard();
            _pnlQrCard.Controls.Add(CreateSectionHeading("THESIS ARCHIVE ACCESS", new Point(18, 14)));
            _pbQr = new PictureBox
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(196, 196),
                Location = new Point(20, 54)
            };
            _pbQr.Paint += PaintQr;
            _lblQrValue = new Label
            {
                AutoSize = true,
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.Primary,
                Location = new Point(240, 76)
            };
            Label accessHint = new()
            {
                Text = "Scan this code at the archive kiosk to access the digital thesis record.\nPhysical borrowing is not available for theses.",
                Font = BooklatTheme.BodyFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(240, 118),
                Size = new Size(700, 64)
            };
            _pnlQrCard.Controls.AddRange(new Control[] { _pbQr, _lblQrValue, accessHint });

            Controls.AddRange(new Control[]
            {
                _btnBack, _lblTitle, _lblAuthor, _btnLocateOnMap,
                _pnlSynopsis, _pnlMetadata, _pnlQrCard
            });

            Resize += (_, _) => LayoutContent();
            Load += (_, _) => LayoutContent();
        }

        public void LoadThesis(BookDisplayItem thesis)
        {
            ArgumentNullException.ThrowIfNull(thesis);
            _lblTitle.Text = thesis.Title;
            _lblAuthor.Text = string.IsNullOrWhiteSpace(thesis.Author) ||
                              thesis.Author.Equals("Thesis Archive", StringComparison.OrdinalIgnoreCase)
                ? "Thesis Archive"
                : thesis.Author.Trim();
            _lblSynopsis.Text = string.IsNullOrWhiteSpace(thesis.ShelfOrRemarks)
                ? "Archived thesis entry — accessible via QR code only."
                : thesis.ShelfOrRemarks.Trim();
            _qrPayload = string.IsNullOrWhiteSpace(thesis.Isbn)
                ? $"BOOKLAT-THESIS-{Math.Abs(thesis.Title.GetHashCode()) % 10000:D4}"
                : thesis.Isbn.Trim();
            _lblQrValue.Text = _qrPayload;

            LayoutContent();
            AutoScrollPosition = new Point(0, 0);
            _pbQr.Invalidate();
        }

        private void LayoutContent()
        {
            int width = Math.Max(720, ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            int left = 28;
            int contentWidth = Math.Max(400, width - left * 2);

            _btnBack.Location = new Point(left, 14);
            _lblTitle.Location = new Point(left, 62);
            _lblAuthor.Location = new Point(left, 104);
            _btnLocateOnMap.Location = new Point(Math.Max(left, width - left - _btnLocateOnMap.Width), 62);

            int synopsisTop = 148;
            _pnlSynopsis.Location = new Point(left, synopsisTop);
            _pnlSynopsis.Size = new Size(contentWidth, 116);
            _lblSynopsis.Size = new Size(contentWidth - 36, 58);

            int metadataTop = _pnlSynopsis.Bottom + 12;
            _pnlMetadata.Location = new Point(left, metadataTop);
            _pnlMetadata.Size = new Size(contentWidth, 110);

            int qrTop = _pnlMetadata.Bottom + 12;
            int qrHeight = Math.Max(280, ClientSize.Height - qrTop - 24);
            _pnlQrCard.Location = new Point(left, qrTop);
            _pnlQrCard.Size = new Size(contentWidth, qrHeight);
            int hintWidth = Math.Max(220, contentWidth - 260);
            foreach (Control control in _pnlQrCard.Controls)
            {
                if (control is Label label && label.Location.X == 240)
                {
                    label.Size = new Size(hintWidth, 64);
                }
            }
        }

        private void OpenFloorMapDialog()
        {
            using var dialog = new frmFloorMap(_lblTitle.Text, "Computer");
            dialog.ShowDialog(FindForm());
        }

        private static Panel CreateCard()
        {
            Panel panel = new() { BackColor = Color.White };
            BooklatTheme.ApplyCardBorder(panel);
            return panel;
        }

        private static Label CreateSectionHeading(string text, Point location) => new()
        {
            Text = text,
            AutoSize = true,
            Font = BooklatTheme.SubHeadingFont,
            ForeColor = BooklatTheme.Primary,
            Location = location
        };

        private static void AddMetadataTile(Panel parent, string heading, string value, int x)
        {
            Panel tile = new()
            {
                BackColor = BooklatTheme.Canvas,
                Location = new Point(x, 16),
                Size = new Size(260, 78)
            };
            tile.Controls.Add(new Label
            {
                Text = heading,
                AutoSize = true,
                Font = BooklatTheme.SmallBoldFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(12, 10)
            });
            tile.Controls.Add(new Label
            {
                Text = value,
                AutoSize = true,
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.Primary,
                Location = new Point(12, 34)
            });
            parent.Controls.Add(tile);
        }

        private void PaintQr(object? sender, PaintEventArgs e)
        {
            const int gridSize = 21;
            const int margin = 12;
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.None;
            float cell = (float)(Math.Min(_pbQr.Width, _pbQr.Height) - margin * 2) / gridSize;
            bool[,] matrix = BuildQrMatrix(_qrPayload, gridSize);
            using SolidBrush brush = new(BooklatTheme.Primary);
            for (int row = 0; row < gridSize; row++)
            {
                for (int column = 0; column < gridSize; column++)
                {
                    if (matrix[row, column])
                    {
                        g.FillRectangle(brush, margin + column * cell, margin + row * cell,
                            (float)Math.Ceiling(cell), (float)Math.Ceiling(cell));
                    }
                }
            }
        }

        private static bool[,] BuildQrMatrix(string payload, int size)
        {
            bool[,] matrix = new bool[size, size];
            bool[,] reserved = new bool[size, size];
            StampFinderPattern(matrix, reserved, 0, 0, size);
            StampFinderPattern(matrix, reserved, size - 7, 0, size);
            StampFinderPattern(matrix, reserved, 0, size - 7, size);

            int seed = 17;
            foreach (char character in payload)
            {
                seed = seed * 31 + character;
            }
            Random random = new(seed);
            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    if (!reserved[row, column]) matrix[row, column] = random.Next(2) == 1;
                }
            }
            return matrix;
        }

        private static void StampFinderPattern(bool[,] matrix, bool[,] reserved, int top, int left, int size)
        {
            for (int row = -1; row <= 7; row++)
            {
                for (int column = -1; column <= 7; column++)
                {
                    int targetRow = top + row;
                    int targetColumn = left + column;
                    if (targetRow < 0 || targetRow >= size || targetColumn < 0 || targetColumn >= size) continue;
                    reserved[targetRow, targetColumn] = true;
                    bool outer = row == 0 || row == 6 || column == 0 || column == 6;
                    bool inner = row >= 2 && row <= 4 && column >= 2 && column <= 4;
                    matrix[targetRow, targetColumn] = outer || inner;
                }
            }
        }
    }
}
