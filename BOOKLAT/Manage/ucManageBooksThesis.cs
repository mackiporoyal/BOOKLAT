#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManageBooksThesis : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color GoldAccent = Color.FromArgb(245, 184, 0);
        private static readonly Color DangerRed = Color.FromArgb(182, 54, 42);
        private static readonly Color CardBorder = Color.FromArgb(168, 178, 198);

        private string? _selectedThesisFilePath;

        public ucManageBooksThesis()
        {
            InitializeComponent();

            AttachCardStyle(pnlAddBookCard, Navy);
            AttachCardStyle(pnlAddThesisCard, Navy);
            AttachCardStyle(pnlDeleteBookCard, DangerRed);
            AttachCardStyle(pnlRemoveThesisCard, DangerRed);
            AttachCardStyle(pnlAssistantsCard, GoldAccent);
            AttachCardStyle(pnlGuidelinesCard, Navy);

            WireEvents();
        }

        private static void AttachCardStyle(Panel card, Color accentColor)
        {
            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(Control).GetProperty("DoubleBuffered", flags)?.SetValue(card, true, null);
            typeof(Control).GetProperty("ResizeRedraw", flags)?.SetValue(card, true, null);

            card.Paint += (_, e) =>
            {
                using var borderPen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);

                using var accentBrush = new SolidBrush(accentColor);
                e.Graphics.FillRectangle(accentBrush, 0, 0, card.Width, 3);
            };
        }

        private void WireEvents()
        {
            btnScanWithCamera.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtIsbn.Text))
                {
                    txtIsbn.Text = "978-0-13-468599-1";
                }

                MessageBox.Show(
                    this,
                    $"ISBN captured: {txtIsbn.Text.Trim()}\nReview and complete the catalog fields before confirming.",
                    "ISBN Scanner",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnConfirmBook.Click += (_, _) =>
            {
                string title = txtTitle.Text.Trim();
                string author = txtAuthor.Text.Trim();

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                {
                    MessageBox.Show(
                        this,
                        "Please enter both a book Title and Author before confirming.",
                        "Missing Required Fields",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Book staged: \"{title}\" by {author} ({cmbAcquisitionSource.SelectedItem}).",
                    "Book Details Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnConfirmDeletion.Click += (_, _) =>
            {
                string title = txtDeleteTitle.Text.Trim();
                string isbn = txtDeleteIsbn.Text.Trim();

                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(isbn))
                {
                    MessageBox.Show(
                        this,
                        "Record not found: enter a Title or ISBN to locate an obsolete book.",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Deletion request prepared for {(string.IsNullOrWhiteSpace(title) ? isbn : title)}.",
                    "Delete Book",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnUploadThesisFile.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Title = "Select Thesis Document",
                    Filter = "PDF & Document Files (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|All Files (*.*)|*.*"
                };

                if (ofd.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    _selectedThesisFilePath = ofd.FileName;
                    lblThesisFileStatus.Text = $"Attached: {Path.GetFileName(ofd.FileName)}";
                }
            };

            btnSaveThesis.Click += (_, _) =>
            {
                string title = txtThesisTitle.Text.Trim();
                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show(
                        this,
                        "Please enter a Thesis Title before saving.",
                        "Missing Thesis Title",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string fileNote = _selectedThesisFilePath != null
                    ? Path.GetFileName(_selectedThesisFilePath)
                    : "No file selected";

                MessageBox.Show(
                    this,
                    $"Thesis \"{title}\" saved ({fileNote}).",
                    "Save Thesis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnConfirmRemoveThesis.Click += (_, _) =>
            {
                string title = txtRemoveThesisTitle.Text.Trim();
                string code = txtRemoveThesisCode.Text.Trim();

                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(code))
                {
                    MessageBox.Show(
                        this,
                        "Record not found: enter a Thesis Title or Archive Code to locate the thesis.",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Removal request prepared for thesis \"{(string.IsNullOrWhiteSpace(title) ? code : title)}\".",
                    "Remove Thesis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };
        }
    }
}