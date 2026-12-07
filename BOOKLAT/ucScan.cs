#nullable enable
using System;
using System.Windows.Forms;
using BOOKLAT.UI.Helpers;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Controls
{
    public partial class ucScan : UserControl
    {
        public ucScan()
        {
            InitializeComponent();
            ApplyTheme();
            WireEvents();
            ResetView();
        }

        private void ApplyTheme()
        {
            BackColor = BooklatTheme.Canvas;
            Font = BooklatTheme.BodyFont;

            // Match these control names to your existing ucScan.Designer.cs
            BooklatTheme.ApplyButtonStyle(btnScanSubmit, ButtonRole.Primary);
            BooklatTheme.ApplyButtonStyle(btnClearScan, ButtonRole.Secondary);
        }

        private void WireEvents()
        {
            btnScanSubmit.Click -= OnScanSubmitClick;
            btnScanSubmit.Click += OnScanSubmitClick;

            btnClearScan.Click -= OnClearScanClick;
            btnClearScan.Click += OnClearScanClick;

            txtScanInput.KeyDown -= OnScanInputKeyDown;
            txtScanInput.KeyDown += OnScanInputKeyDown;
        }

        private void OnScanInputKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteScan();
            }
        }

        private void OnScanSubmitClick(object? sender, EventArgs e)
        {
            ExecuteScan();
        }

        private void OnClearScanClick(object? sender, EventArgs e)
        {
            ResetView();
        }

        private void ExecuteScan()
        {
            ScanInputResult result = ScanParser.Parse(txtScanInput.Text);

            lblScanStatus.Text = result.Message;
            lblScanStatus.ForeColor = result.IsValid
                ? BooklatTheme.Primary
                : BooklatTheme.Danger;

            if (result.IsValid)
            {
                txtScanInput.Text = result.NormalizedCode;
                txtScanInput.SelectAll();
            }

            txtScanInput.Focus();
        }

        private void ResetView()
        {
            txtScanInput.Clear();
            lblScanStatus.Text = "Ready to scan ISBN-10, ISBN-13, or ACC-* accession code.";
            lblScanStatus.ForeColor = BooklatTheme.TextSecondary;
            txtScanInput.Focus();
        }
    }
}