#nullable enable
using System;
using System.Drawing;
using System.Diagnostics;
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
        private readonly Label _lblAccessHint;
        private readonly Button _btnDownload;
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
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(20, 54)
            };
            _lblQrValue = new Label
            {
                AutoSize = true,
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.Primary,
                Location = new Point(240, 76)
            };
            _lblAccessHint = new Label
            {
                Text = "Scan this code with a phone camera to download the thesis PDF.",
                Font = BooklatTheme.BodyFont,
                ForeColor = BooklatTheme.TextSecondary,
                Location = new Point(240, 118),
                Size = new Size(700, 64)
            };
            _btnDownload = new Button
            {
                Text = "Download thesis PDF",
                Size = new Size(220, 38),
                Location = new Point(240, 190),
                Font = BooklatTheme.SmallBoldFont,
                Enabled = false
            };
            BooklatTheme.ApplyButtonStyle(_btnDownload, ButtonRole.Primary);
            _btnDownload.Click += DownloadThesisPdf;
            _pnlQrCard.Controls.AddRange(new Control[] { _pbQr, _lblQrValue, _lblAccessHint, _btnDownload });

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
            try
            {
                _qrPayload = ThesisPdfHosting.GetDownloadUrl(thesis.FileLink);
                _lblAccessHint.Text = string.IsNullOrEmpty(_qrPayload)
                    ? "A PDF has not been uploaded for this thesis yet."
                    : $"Scan this code with a phone camera to download the thesis PDF. Link: {_qrPayload}";
            }
            catch (InvalidOperationException ex)
            {
                _qrPayload = string.Empty;
                _lblAccessHint.Text = ex.Message;
            }
            _lblQrValue.Text = string.IsNullOrEmpty(_qrPayload) ?
                ThesisPdfHosting.IsStoredPdf(thesis.FileLink) ? "PDF host unavailable" : "No PDF uploaded" :
                "Scan to download PDF";
            _btnDownload.Enabled = !string.IsNullOrEmpty(_qrPayload);
            Image? previousQr = _pbQr.Image;
            _pbQr.Image = string.IsNullOrEmpty(_qrPayload) ? null : ThesisPdfHosting.CreateQrCode(_qrPayload);
            previousQr?.Dispose();

            LayoutContent();
            AutoScrollPosition = new Point(0, 0);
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
                if (control is Label label && label.Location.X == 240 && ReferenceEquals(label, _lblAccessHint))
                {
                    label.Size = new Size(hintWidth, 64);
                }
            }
            _btnDownload.Location = new Point(240, 190);
        }

        private void OpenFloorMapDialog()
        {
            using var dialog = new frmFloorMap(_lblTitle.Text, "Computer");
            dialog.ShowDialog(FindForm());
        }

        private void DownloadThesisPdf(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_qrPayload)) return;
            try
            {
                Process.Start(new ProcessStartInfo(_qrPayload) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to open the thesis download link: {ex.Message}",
                    "Thesis download", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

    }
}
