#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Common;
using BOOKLAT.UI.Scan;

namespace BOOKLAT.UI.Manage
{
    public sealed record BookFormData(
        string Title,
        string Author,
        string Isbn,
        string CategoryCode,
        string SectionName,
        string AcquisitionSource,
        string AccessionNumber,
        int AvailableCopies,
        int CopiesCount,
        int QueueCount,
        string Publisher,
        int YearPublished,
        int Pages,
        decimal Cost,
        string Synopsis,
        string Remarks,
        string Status,
        DateTime? DateReceived = null,
        string CallNumber = "",
        string Edition = "",
        int Volumes = 0);

    public sealed record ThesisFormData(
        string Title,
        string ArchiveCode,
        int Year,
        string AbstractText,
        string? FileLink,
        string Status);

    public sealed record DeleteLookupData(
        string Title,
        string CodeOrIsbn);

    internal static class BooklatPopupTheme
    {
        public static readonly Color CreamBg = Color.FromArgb(250, 246, 238);
        public static readonly Color Navy = Color.FromArgb(16, 35, 72);
        public static readonly Color Muted = Color.FromArgb(95, 108, 128);
        public static readonly Color Danger = Color.FromArgb(182, 54, 42);

        public static Label Caption(string text, int x, int y) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 7.25F, FontStyle.Bold),
            ForeColor = Muted,
            AutoSize = true,
            Location = new Point(x, y)
        };

        public static TextBox Input(int x, int y, int width, int height = 26, bool multiline = false, string? placeholder = null)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = Navy,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = multiline
            };
            if (!string.IsNullOrEmpty(placeholder))
                tb.PlaceholderText = placeholder;
            return tb;
        }

        public static Button PrimaryButton(string text, int x, int y, int width, int height = 38)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Button DangerButton(string text, int x, int y, int width, int height = 38)
        {
            var btn = PrimaryButton(text, x, y, width, height);
            btn.BackColor = Danger;
            return btn;
        }

        public static Button OutlineButton(string text, int x, int y, int width, int height = 34)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White,
                ForeColor = Navy,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderColor = Navy;
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }
    }

    public sealed class frmIsbnScanDialog : Form
    {
        private readonly BarcodeWebcamScanner _scanner = new();
        private readonly PictureBox _preview;
        private readonly Label _status;
        private readonly Button _cameraButton;
        private readonly TextBox _manualInput;

        public string Isbn { get; private set; } = string.Empty;

        public frmIsbnScanDialog()
        {
            Text = "Scan ISBN";
            ClientSize = new Size(420, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = BooklatPopupTheme.CreamBg;

            var card = new Panel
            {
                Location = new Point(16, 16),
                Size = new Size(388, 298),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(BooklatPopupTheme.Caption("SCAN THE BOOK'S ISBN BARCODE", 16, 14));
            _preview = new PictureBox
            {
                Location = new Point(16, 38),
                Size = new Size(354, 150),
                BackColor = Color.FromArgb(10, 18, 40),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            card.Controls.Add(_preview);

            _status = new Label
            {
                Text = "Starting camera...",
                Location = new Point(16, 194),
                Size = new Size(354, 28),
                ForeColor = BooklatPopupTheme.Muted,
                Font = new Font("Segoe UI", 8.5F),
                AutoEllipsis = true
            };
            card.Controls.Add(_status);

            _cameraButton = BooklatPopupTheme.OutlineButton("Turn off camera", 16, 224, 132);
            _cameraButton.Click += (_, _) => ToggleCamera();
            card.Controls.Add(_cameraButton);

            _manualInput = BooklatPopupTheme.Input(16, 266, 220, placeholder: "Or scan/type ISBN-10 or ISBN-13");
            _manualInput.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AcceptIsbn(_manualInput.Text);
                }
            };
            card.Controls.Add(_manualInput);
            var useButton = BooklatPopupTheme.PrimaryButton("Use ISBN", 244, 263, 126, 32);
            useButton.Click += (_, _) => AcceptIsbn(_manualInput.Text);
            card.Controls.Add(useButton);
            Controls.Add(card);

            _scanner.FrameCaptured += Scanner_FrameCaptured;
            _scanner.CodeDetected += Scanner_CodeDetected;
            _scanner.StatusChanged += Scanner_StatusChanged;
            Shown += (_, _) =>
            {
                _manualInput.Focus();
                _scanner.Start();
            };
            FormClosed += (_, _) => DisposeScanner();
        }

        private void ToggleCamera()
        {
            if (_scanner.IsRunning)
            {
                _scanner.Stop();
                _cameraButton.Text = "Turn on camera";
                return;
            }

            _scanner.ResetLastCode();
            _scanner.Start();
            _cameraButton.Text = "Turn off camera";
        }

        private void Scanner_FrameCaptured(object? sender, Bitmap frame)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                frame.Dispose();
                return;
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke((Action)(() => SetPreview(frame)));
                }
                catch (InvalidOperationException)
                {
                    frame.Dispose();
                }
                return;
            }
            SetPreview(frame);
        }

        private void SetPreview(Bitmap frame)
        {
            if (IsDisposed)
            {
                frame.Dispose();
                return;
            }

            Image? previous = _preview.Image;
            _preview.Image = frame;
            previous?.Dispose();
        }

        private void Scanner_CodeDetected(object? sender, string code) => RunOnUiThread(() => AcceptIsbn(code));

        private void Scanner_StatusChanged(object? sender, (string Status, string Message, bool IsError) info) =>
            RunOnUiThread(() =>
            {
                _status.Text = info.Message;
                _status.ForeColor = info.IsError ? BooklatPopupTheme.Danger : BooklatPopupTheme.Muted;
                _cameraButton.Text = _scanner.IsRunning ? "Turn off camera" : "Turn on camera";
            });

        private void RunOnUiThread(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (InvalidOperationException)
                {
                    // The form is closing while a camera event is being delivered.
                }
                return;
            }
            action();
        }

        private void AcceptIsbn(string rawValue)
        {
            ScanInputResult parsed = ScanParser.Parse(rawValue);
            if (!parsed.IsValid || (parsed.ScanKind != "ISBN-10" && parsed.ScanKind != "ISBN-13"))
            {
                _status.Text = "Scan or enter a valid ISBN-10 or ISBN-13 barcode with a correct check digit.";
                _status.ForeColor = BooklatPopupTheme.Danger;
                return;
            }

            Isbn = parsed.NormalizedCode;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void DisposeScanner()
        {
            _scanner.FrameCaptured -= Scanner_FrameCaptured;
            _scanner.CodeDetected -= Scanner_CodeDetected;
            _scanner.StatusChanged -= Scanner_StatusChanged;
            _scanner.Dispose();
            Image? image = _preview.Image;
            _preview.Image = null;
            image?.Dispose();
        }
    }

    public sealed class frmAddBookDialog : Form
    {
        private readonly TextBox _txtTitle;
        private readonly TextBox _txtAuthor;
        private readonly TextBox _txtIsbn;
        private readonly TextBox _txtCategoryCode;
        private readonly ComboBox _cmbSection;
        private readonly ComboBox _cmbSource;
        private readonly TextBox _txtAccession;
        private readonly NumericUpDown _numAvailableCopies;
        private readonly NumericUpDown _numTotalCopies;
        private readonly NumericUpDown _numQueueCount;
        private readonly TextBox _txtPublisher;
        private readonly NumericUpDown _numYear;
        private readonly NumericUpDown _numPages;
        private readonly NumericUpDown _numCost;
        private readonly DateTimePicker _dtpDateReceived;
        private readonly TextBox _txtCallNumber;
        private readonly TextBox _txtEdition;
        private readonly NumericUpDown _numVolumes;
        private readonly TextBox _txtSynopsis;
        private readonly TextBox _txtRemarks;
        private readonly ComboBox _cmbStatus;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BookFormData? ResultData { get; private set; }

        public frmAddBookDialog(CatalogItemRecord? existing = null, bool isEdit = false)
        {
            Text = isEdit ? "Edit book" : "Add book";
            ClientSize = new Size(528, 538);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = BooklatPopupTheme.CreamBg;

            var card = new Panel
            {
                Location = new Point(18, 16),
                Size = new Size(492, 506),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblHeader = new Label
            {
                Text = isEdit ? "Edit book (BookMaster & BookCopy)" : "Add book (BookMaster & BookCopy)",
                Font = new Font("Georgia", 12.5F, FontStyle.Bold),
                ForeColor = BooklatPopupTheme.Navy,
                AutoSize = true,
                Location = new Point(20, 14),
                UseMnemonic = false
            };
            card.Controls.Add(lblHeader);

            card.Controls.Add(BooklatPopupTheme.Caption("TITLE", 20, 46));
            _txtTitle = BooklatPopupTheme.Input(20, 62, 220);
            _txtTitle.Text = existing?.Title ?? string.Empty;
            card.Controls.Add(_txtTitle);

            card.Controls.Add(BooklatPopupTheme.Caption("AUTHOR", 252, 46));
            _txtAuthor = BooklatPopupTheme.Input(252, 62, 220);
            _txtAuthor.Text = existing?.AuthorOrResearchers ?? string.Empty;
            card.Controls.Add(_txtAuthor);

            card.Controls.Add(BooklatPopupTheme.Caption("ISBN", 20, 96));
            _txtIsbn = BooklatPopupTheme.Input(20, 112, 128, placeholder: "ISBN-10/13");
            _txtIsbn.Text = BOOKLAT.Models.IsbnFormatter.FormatForDisplay(existing?.Identifier);
            _txtIsbn.ReadOnly = isEdit;
            _txtIsbn.Validated += (_, _) => _txtIsbn.Text = BOOKLAT.Models.IsbnFormatter.FormatForDisplay(_txtIsbn.Text);
            card.Controls.Add(_txtIsbn);
            var btnScanIsbn = BooklatPopupTheme.OutlineButton("Scan", 152, 108, 60, 32);
            btnScanIsbn.Enabled = !isEdit;
            btnScanIsbn.Click += (_, _) =>
            {
                using var scanDialog = new frmIsbnScanDialog();
                if (scanDialog.ShowDialog(this) == DialogResult.OK)
                    _txtIsbn.Text = BOOKLAT.Models.IsbnFormatter.FormatForDisplay(scanDialog.Isbn);
            };
            card.Controls.Add(btnScanIsbn);

            card.Controls.Add(BooklatPopupTheme.Caption("CATEGORY CODE (LC)", 216, 96));
            _txtCategoryCode = BooklatPopupTheme.Input(216, 112, 100, placeholder: "e.g. QA76");
            _txtCategoryCode.Text = existing?.CategoryCode ?? "QA76";
            card.Controls.Add(_txtCategoryCode);

            card.Controls.Add(BooklatPopupTheme.Caption("SECTION", 326, 96));
            _cmbSection = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                ForeColor = BooklatPopupTheme.Navy,
                Location = new Point(326, 112),
                Size = new Size(146, 26)
            };
            _cmbSection.Items.AddRange(new object[] { "Circulation", "Filipiniana", "Reference", "Reserved" });
            _cmbSection.SelectedItem = existing?.SectionOrDept ?? "Circulation";
            if (_cmbSection.SelectedIndex < 0) _cmbSection.SelectedIndex = 0;
            card.Controls.Add(_cmbSection);

            card.Controls.Add(BooklatPopupTheme.Caption("SYNOPSIS", 20, 146));
            _txtSynopsis = BooklatPopupTheme.Input(20, 162, 452, 42, multiline: true);
            _txtSynopsis.Text = existing?.Synopsis ?? string.Empty;
            card.Controls.Add(_txtSynopsis);

            card.Controls.Add(BooklatPopupTheme.Caption("ACCESSION NO.", 20, 212));
            _txtAccession = BooklatPopupTheme.Input(20, 228, 120, placeholder: "ACC-001");
            _txtAccession.Text = existing?.AccessionNumber ?? string.Empty;
            card.Controls.Add(_txtAccession);

            int initTotal = Math.Clamp(existing?.CopiesCount ?? 1, 1, 999);
            int initAvail = Math.Clamp(existing?.AvailableCopies ?? initTotal, 0, initTotal);

            card.Controls.Add(BooklatPopupTheme.Caption("AVAILABLE", 148, 212));
            _numAvailableCopies = new NumericUpDown
            {
                Location = new Point(148, 228),
                Size = new Size(68, 26),
                Minimum = 0,
                Maximum = 999,
                Value = initAvail,
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            card.Controls.Add(_numAvailableCopies);

            card.Controls.Add(BooklatPopupTheme.Caption("TOTAL COPIES", 224, 212));
            _numTotalCopies = new NumericUpDown
            {
                Location = new Point(224, 228),
                Size = new Size(76, 26),
                Minimum = 1,
                Maximum = 999,
                Value = initTotal,
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            _numTotalCopies.ValueChanged += (_, _) =>
            {
                if (_numAvailableCopies.Value > _numTotalCopies.Value)
                    _numAvailableCopies.Value = _numTotalCopies.Value;
            };
            card.Controls.Add(_numTotalCopies);

            card.Controls.Add(BooklatPopupTheme.Caption("IN QUEUE", 308, 212));
            _numQueueCount = new NumericUpDown
            {
                Location = new Point(308, 228),
                Size = new Size(62, 26),
                Minimum = 0,
                Maximum = 999,
                Value = Math.Clamp(existing?.QueueCount ?? 0, 0, 999),
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            card.Controls.Add(_numQueueCount);

            card.Controls.Add(BooklatPopupTheme.Caption("SOURCE", 378, 212));
            _cmbSource = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                ForeColor = BooklatPopupTheme.Navy,
                Location = new Point(378, 228),
                Size = new Size(94, 26)
            };
            _cmbSource.Items.AddRange(new object[] { "Purchase", "Donation" });
            _cmbSource.SelectedItem = existing?.AcquisitionSource ?? "Purchase";
            if (_cmbSource.SelectedIndex < 0) _cmbSource.SelectedIndex = 0;
            card.Controls.Add(_cmbSource);

            card.Controls.Add(BooklatPopupTheme.Caption("PUBLISHER", 20, 264));
            _txtPublisher = BooklatPopupTheme.Input(20, 280, 180);
            _txtPublisher.Text = existing?.Publisher ?? string.Empty;
            card.Controls.Add(_txtPublisher);

            card.Controls.Add(BooklatPopupTheme.Caption("YEAR PUBLISHED", 210, 264));
            _numYear = new NumericUpDown
            {
                Location = new Point(210, 280),
                Size = new Size(84, 26),
                Minimum = 1900,
                Maximum = 2100,
                Value = Math.Clamp(existing?.CopiesOrYear ?? DateTime.Today.Year, 1900, 2100),
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            card.Controls.Add(_numYear);

            card.Controls.Add(BooklatPopupTheme.Caption("PAGES", 304, 264));
            _numPages = new NumericUpDown
            {
                Location = new Point(304, 280),
                Size = new Size(80, 26),
                Minimum = 1,
                Maximum = 9999,
                Value = Math.Clamp(existing?.Pages ?? 100, 1, 9999),
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            card.Controls.Add(_numPages);

            card.Controls.Add(BooklatPopupTheme.Caption("COST", 392, 264));
            _numCost = new NumericUpDown
            {
                Location = new Point(392, 280),
                Size = new Size(80, 26),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 999999,
                Value = existing?.Cost ?? 0m,
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            card.Controls.Add(_numCost);

            card.Controls.Add(BooklatPopupTheme.Caption("DATE RECEIVED", 20, 316));
            _dtpDateReceived = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(20, 332),
                Size = new Size(120, 26),
                Value = (existing?.DateReceived ?? DateTime.Today).Date,
                Font = new Font("Segoe UI", 9.25F)
            };
            card.Controls.Add(_dtpDateReceived);

            card.Controls.Add(BooklatPopupTheme.Caption("CALL NUMBER", 148, 316));
            _txtCallNumber = BooklatPopupTheme.Input(148, 332, 130);
            _txtCallNumber.Text = existing?.CallNumber ?? string.Empty;
            card.Controls.Add(_txtCallNumber);

            card.Controls.Add(BooklatPopupTheme.Caption("EDITION", 286, 316));
            _txtEdition = BooklatPopupTheme.Input(286, 332, 108);
            _txtEdition.Text = existing?.Edition ?? string.Empty;
            card.Controls.Add(_txtEdition);

            card.Controls.Add(BooklatPopupTheme.Caption("VOLUMES", 402, 316));
            _numVolumes = new NumericUpDown
            {
                Location = new Point(402, 332),
                Size = new Size(70, 26),
                Minimum = 0,
                Maximum = 999,
                Value = Math.Clamp(existing?.Volumes ?? 1, 0, 999),
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };
            card.Controls.Add(_numVolumes);

            card.Controls.Add(BooklatPopupTheme.Caption("REMARKS", 20, 366));
            _txtRemarks = BooklatPopupTheme.Input(20, 382, 310);
            _txtRemarks.Text = existing?.Remarks ?? string.Empty;
            card.Controls.Add(_txtRemarks);

            card.Controls.Add(BooklatPopupTheme.Caption("BASE STATUS", 340, 366));
            _cmbStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                ForeColor = BooklatPopupTheme.Navy,
                Location = new Point(340, 382),
                Size = new Size(132, 26)
            };
            _cmbStatus.Items.AddRange(new object[] { "Available", "Unavailable", "Borrowed", "Damaged", "Lost", "Archived" });
            _cmbStatus.SelectedItem = existing?.Status ?? "Available";
            if (_cmbStatus.SelectedIndex < 0) _cmbStatus.SelectedIndex = 0;
            card.Controls.Add(_cmbStatus);

            var lblQueueNote = new Label
            {
                Text = "Note: Status automatically shows Unavailable if Available = 0 or In Queue > 0.",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = BooklatPopupTheme.Muted,
                AutoSize = true,
                Location = new Point(20, 416)
            };
            card.Controls.Add(lblQueueNote);

            var btnConfirm = BooklatPopupTheme.PrimaryButton(isEdit ? "Save changes" : "Confirm details", 20, 446, 160, 38);
            btnConfirm.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(_txtTitle.Text) || string.IsNullOrWhiteSpace(_txtAuthor.Text) || string.IsNullOrWhiteSpace(_txtIsbn.Text))
                {
                    MessageBox.Show(this, "Title, Author, and ISBN are required.",
                        "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!BOOKLAT.Models.IsbnFormatter.IsValidStandardIsbn(_txtIsbn.Text))
                {
                    MessageBox.Show(this, "Enter a valid ISBN-10 or ISBN-13 with the correct check digit. ISBN-10 may end with X.",
                        "Invalid ISBN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtIsbn.Focus();
                    return;
                }

                int total = (int)_numTotalCopies.Value;
                int avail = Math.Min((int)_numAvailableCopies.Value, total);
                int queue = (int)_numQueueCount.Value;
                string formattedIsbn = BOOKLAT.Models.IsbnFormatter.NormalizeForStorage(_txtIsbn.Text);
                _txtIsbn.Text = formattedIsbn;

                ResultData = new BookFormData(
                    _txtTitle.Text.Trim(),
                    _txtAuthor.Text.Trim(),
                    formattedIsbn,
                    string.IsNullOrWhiteSpace(_txtCategoryCode.Text) ? "GEN" : _txtCategoryCode.Text.Trim(),
                    _cmbSection.SelectedItem?.ToString() ?? "Circulation",
                    _cmbSource.SelectedItem?.ToString() ?? "Purchase",
                    string.IsNullOrWhiteSpace(_txtAccession.Text) ? $"ACC-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}" : _txtAccession.Text.Trim(),
                    avail,
                    total,
                    queue,
                    string.IsNullOrWhiteSpace(_txtPublisher.Text) ? "Unlisted" : _txtPublisher.Text.Trim(),
                    (int)_numYear.Value,
                    (int)_numPages.Value,
                    _numCost.Value,
                    _txtSynopsis.Text.Trim(),
                    _txtRemarks.Text.Trim(),
                    _cmbStatus.SelectedItem?.ToString() ?? "Available",
                    _dtpDateReceived.Value.Date,
                    _txtCallNumber.Text.Trim(),
                    _txtEdition.Text.Trim(),
                    (int)_numVolumes.Value);

                DialogResult = DialogResult.OK;
                Close();
            };
            card.Controls.Add(btnConfirm);

            var btnCancel = BooklatPopupTheme.OutlineButton("Cancel", 190, 448, 100, 36);
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            card.Controls.Add(btnCancel);

            Controls.Add(card);
        }
    }

    public sealed class frmDeleteBookDialog : Form
    {
        private readonly TextBox _txtTitle;
        private readonly TextBox _txtIsbn;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DeleteLookupData? ResultData { get; private set; }

        public frmDeleteBookDialog(string? prefillTitle = null, string? prefillIsbn = null)
        {
            Text = "Delete book";
            Size = new Size(392, 336);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = BooklatPopupTheme.CreamBg;

            var card = new Panel
            {
                Location = new Point(18, 16),
                Size = new Size(340, 266),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblHeader = new Label
            {
                Text = "Delete book",
                Font = new Font("Georgia", 13F, FontStyle.Bold),
                ForeColor = BooklatPopupTheme.Navy,
                AutoSize = true,
                Location = new Point(20, 18)
            };

            var lblSub = new Label
            {
                Text = "Archives BookMaster & removes available BookCopy records by title or ISBN.",
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = BooklatPopupTheme.Muted,
                AutoSize = true,
                Location = new Point(20, 44),
                MaximumSize = new Size(300, 0),
                UseMnemonic = false
            };

            _txtTitle = BooklatPopupTheme.Input(20, 98, 300);
            _txtTitle.Text = prefillTitle ?? string.Empty;

            _txtIsbn = BooklatPopupTheme.Input(20, 152, 300);
            _txtIsbn.Text = prefillIsbn ?? string.Empty;

            var btnConfirm = BooklatPopupTheme.DangerButton("Confirm deletion", 20, 198, 148, 38);
            btnConfirm.Click += (_, _) =>
            {
                string title = _txtTitle.Text.Trim();
                string isbn = _txtIsbn.Text.Trim();
                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(isbn))
                {
                    MessageBox.Show(this, "Enter a Title or ISBN to locate the book.",
                        "Missing input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string label = string.IsNullOrWhiteSpace(title) ? isbn : title;
                DialogResult confirm = MessageBox.Show(
                    this,
                    $"Are you sure you want to delete this book?\n\nBook: {label}",
                    "Confirm Book Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes) return;

                ResultData = new DeleteLookupData(title, isbn);
                DialogResult = DialogResult.OK;
                Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblHeader,
                lblSub,
                BooklatPopupTheme.Caption("TITLE", 20, 80),
                _txtTitle,
                BooklatPopupTheme.Caption("ISBN", 20, 134),
                _txtIsbn,
                btnConfirm
            });

            Controls.Add(card);
        }
    }

    public sealed class frmAddThesisDialog : Form
    {
        private readonly TextBox _txtTitle;
        private readonly TextBox _txtCode;
        private readonly NumericUpDown _numYear;
        private readonly TextBox _txtAbstract;
        private readonly Label _lblFileStatus;
        private readonly ComboBox _cmbStatus;
        private string? _selectedFile;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ThesisFormData? ResultData { get; private set; }

        public frmAddThesisDialog(CatalogItemRecord? existing = null, bool isEdit = false)
        {
            Text = isEdit ? "Edit thesis" : "Add thesis";
            Size = new Size(540, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = BooklatPopupTheme.CreamBg;

            var card = new Panel
            {
                Location = new Point(18, 16),
                Size = new Size(492, 368),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblHeader = new Label
            {
                Text = isEdit ? "Edit thesis (Thesis)" : "Add thesis (Thesis)",
                Font = new Font("Georgia", 13F, FontStyle.Bold),
                ForeColor = BooklatPopupTheme.Navy,
                AutoSize = true,
                Location = new Point(20, 16)
            };

            _txtTitle = BooklatPopupTheme.Input(20, 68, 452);
            _txtTitle.Text = existing?.Title ?? string.Empty;

            _txtCode = BooklatPopupTheme.Input(20, 122, 180, placeholder: "THS-0001");
            _txtCode.Text = existing?.Identifier ?? string.Empty;

            _numYear = new NumericUpDown
            {
                Location = new Point(212, 122),
                Size = new Size(108, 26),
                Minimum = 1900,
                Maximum = 2100,
                Value = Math.Clamp(existing?.CopiesOrYear ?? DateTime.Today.Year, 1900, 2100),
                Font = new Font("Segoe UI", 9.25F),
                ForeColor = BooklatPopupTheme.Navy
            };

            _cmbStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                ForeColor = BooklatPopupTheme.Navy,
                Location = new Point(332, 122),
                Size = new Size(140, 26)
            };
            _cmbStatus.Items.AddRange(new object[] { "Available", "Archived" });
            _cmbStatus.SelectedItem = existing?.Status ?? "Available";
            if (_cmbStatus.SelectedIndex < 0) _cmbStatus.SelectedIndex = 0;

            _txtAbstract = BooklatPopupTheme.Input(20, 122, 452, 74, multiline: true);
            _txtAbstract.Text = existing?.Synopsis ?? string.Empty;

            _selectedFile = existing?.FileLink;
            var btnUpload = BooklatPopupTheme.OutlineButton("Upload PDF", 20, 210, 150, 34);
            _lblFileStatus = new Label
            {
                Text = string.IsNullOrWhiteSpace(_selectedFile) ? "No PDF attached." :
                    ThesisPdfHosting.IsStoredPdf(_selectedFile) ? "PDF attached and ready to share." : System.IO.Path.GetFileName(_selectedFile),
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = string.IsNullOrWhiteSpace(_selectedFile) ? BooklatPopupTheme.Muted : Color.FromArgb(22, 128, 61),
                AutoSize = true,
                MaximumSize = new Size(290, 0),
                Location = new Point(180, 218)
            };

            btnUpload.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Title = "Select Thesis PDF",
                    Filter = "PDF document (*.pdf)|*.pdf",
                    CheckFileExists = true,
                    Multiselect = false
                };
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    _selectedFile = ofd.FileName;
                    _lblFileStatus.Text = System.IO.Path.GetFileName(ofd.FileName);
                    _lblFileStatus.ForeColor = Color.FromArgb(22, 128, 61);
                }
            };

            var btnSave = BooklatPopupTheme.PrimaryButton(isEdit ? "Save changes" : "Save thesis", 20, 264, 148, 38);
            btnSave.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(_txtTitle.Text))
                {
                    MessageBox.Show(this, "Please enter the thesis Title.",
                        "Missing title", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ResultData = new ThesisFormData(
                    _txtTitle.Text.Trim(),
                    string.IsNullOrWhiteSpace(_txtCode.Text) ? $"THS-{_numYear.Value}-{Guid.NewGuid().ToString("N")[..3].ToUpperInvariant()}" : _txtCode.Text.Trim(),
                    (int)_numYear.Value,
                    _txtAbstract.Text.Trim(),
                    _selectedFile,
                    _cmbStatus.SelectedItem?.ToString() ?? "Available");

                DialogResult = DialogResult.OK;
                Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblHeader,
                BooklatPopupTheme.Caption("TITLE", 20, 50),
                _txtTitle,
                BooklatPopupTheme.Caption("ABSTRACT", 20, 104),
                _txtAbstract,
                btnUpload,
                _lblFileStatus,
                btnSave
            });

            Controls.Add(card);
        }
    }

    public sealed class frmDeleteThesisDialog : Form
    {
        private readonly TextBox _txtTitle;
        private readonly TextBox _txtCode;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DeleteLookupData? ResultData { get; private set; }

        public frmDeleteThesisDialog(string? prefillTitle = null, string? prefillCode = null)
        {
            Text = "Delete thesis";
            Size = new Size(392, 340);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = BooklatPopupTheme.CreamBg;

            var card = new Panel
            {
                Location = new Point(18, 16),
                Size = new Size(340, 270),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblHeader = new Label
            {
                Text = "Delete thesis",
                Font = new Font("Georgia", 13F, FontStyle.Bold),
                ForeColor = BooklatPopupTheme.Navy,
                AutoSize = true,
                Location = new Point(20, 18)
            };

            var lblSub = new Label
            {
                Text = "Archive or remove a thesis record by title or code.",
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = BooklatPopupTheme.Muted,
                AutoSize = true,
                Location = new Point(20, 44),
                MaximumSize = new Size(300, 0)
            };

            _txtTitle = BooklatPopupTheme.Input(20, 100, 300);
            _txtTitle.Text = prefillTitle ?? string.Empty;

            _txtCode = BooklatPopupTheme.Input(20, 154, 300);
            _txtCode.Text = prefillCode ?? string.Empty;

            var btnRemove = BooklatPopupTheme.DangerButton("Delete thesis", 20, 200, 148, 38);
            btnRemove.Click += (_, _) =>
            {
                string title = _txtTitle.Text.Trim();
                string code = _txtCode.Text.Trim();
                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(code))
                {
                    MessageBox.Show(this, "Enter a Thesis Title or Archive Code.",
                        "Missing input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string label = string.IsNullOrWhiteSpace(title) ? code : title;
                DialogResult confirm = MessageBox.Show(
                    this,
                    $"Are you sure you want to delete this thesis?\n\nThesis: {label}",
                    "Confirm Thesis Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes) return;

                ResultData = new DeleteLookupData(title, code);
                DialogResult = DialogResult.OK;
                Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblHeader,
                lblSub,
                BooklatPopupTheme.Caption("THESIS TITLE", 20, 82),
                _txtTitle,
                BooklatPopupTheme.Caption("ARCHIVE CODE (OPTIONAL)", 20, 136),
                _txtCode,
                btnRemove
            });

            Controls.Add(card);
        }
    }
}