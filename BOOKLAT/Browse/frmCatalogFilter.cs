#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Browse
{
    public sealed class CatalogFilterSelection
    {
        public HashSet<string> SelectedLccLabels { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> SelectedSections { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public string AvailabilityStatus { get; init; } = "All Status";

        public int ActiveCount =>
            SelectedLccLabels.Count +
            SelectedSections.Count +
            (string.Equals(AvailabilityStatus, "All Status", StringComparison.OrdinalIgnoreCase) ? 0 : 1);

        public CatalogFilterSelection Clone() => new()
        {
            SelectedLccLabels = new HashSet<string>(SelectedLccLabels, StringComparer.OrdinalIgnoreCase),
            SelectedSections = new HashSet<string>(SelectedSections, StringComparer.OrdinalIgnoreCase),
            AvailabilityStatus = AvailabilityStatus
        };
    }

    public partial class frmCatalogFilter : Form
    {
        private readonly List<CheckBox> _lccChecks = new();
        private readonly List<CheckBox> _sectionChecks = new();
        private readonly RadioButton _rbAll;
        private readonly RadioButton _rbAvailable;
        private readonly RadioButton _rbUnavailable;

        public CatalogFilterSelection ResultSelection { get; private set; }

        public frmCatalogFilter(
            IReadOnlyList<(string Code, string Label, string[] Keywords)> lccCategories,
            IReadOnlyList<string> sections,
            CatalogFilterSelection currentSelection)
        {
            ResultSelection = currentSelection.Clone();

            Text = "Filter Catalog";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(560, 620);
            BooklatTheme.ApplyCanvas(this);

            // Top Header
            Label lblTitle = new()
            {
                Text = "Filter Settings",
                Font = BooklatTheme.HeadingFont,
                ForeColor = BooklatTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(24, 20)
            };

            LinkLabel lnkClearAll = new()
            {
                Text = "Clear all",
                Font = BooklatTheme.BoldFont,
                LinkColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(475, 25)
            };
            lnkClearAll.LinkClicked += (_, _) => ClearSelections();

            Controls.Add(lblTitle);
            Controls.Add(lnkClearAll);

            // LCC Category Card (universal 168, 178, 198 feature border)
            Panel pnlLccCard = new()
            {
                Location = new Point(24, 60),
                Size = new Size(512, 275)
            };
            BooklatTheme.ApplyCardBorder(pnlLccCard);

            Label lblLccHeading = new()
            {
                Text = "LCC CATEGORY",
                Font = BooklatTheme.CaptionFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(16, 14)
            };

            FlowLayoutPanel lccFlow = new()
            {
                Location = new Point(14, 38),
                Size = new Size(484, 222),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };
            BooklatTheme.ApplySurface(lccFlow);

            foreach (var cat in lccCategories)
            {
                CheckBox chk = new()
                {
                    Text = cat.Label,
                    Tag = cat.Label,
                    Font = BooklatTheme.SmallFont,
                    ForeColor = BooklatTheme.TextPrimary,
                    UseMnemonic = false,
                    Size = new Size(452, 26),
                    Margin = new Padding(2, 1, 6, 1),
                    Checked = ResultSelection.SelectedLccLabels.Contains(cat.Label)
                };
                _lccChecks.Add(chk);
                lccFlow.Controls.Add(chk);
            }

            pnlLccCard.Controls.Add(lblLccHeading);
            pnlLccCard.Controls.Add(lccFlow);
            Controls.Add(pnlLccCard);

            // Section Card
            Panel pnlSectionCard = new()
            {
                Location = new Point(24, 349),
                Size = new Size(512, 110)
            };
            BooklatTheme.ApplyCardBorder(pnlSectionCard);

            Label lblSectionHeading = new()
            {
                Text = "SECTION",
                Font = BooklatTheme.CaptionFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(16, 14)
            };

            FlowLayoutPanel sectionFlow = new()
            {
                Location = new Point(14, 38),
                Size = new Size(484, 58),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            BooklatTheme.ApplySurface(sectionFlow);

            foreach (string section in sections)
            {
                CheckBox chkSec = new()
                {
                    Text = section,
                    Tag = section,
                    Font = BooklatTheme.BodyFont,
                    ForeColor = BooklatTheme.TextPrimary,
                    AutoSize = true,
                    Margin = new Padding(4, 6, 18, 6),
                    Checked = ResultSelection.SelectedSections.Contains(section)
                };
                _sectionChecks.Add(chkSec);
                sectionFlow.Controls.Add(chkSec);
            }

            pnlSectionCard.Controls.Add(lblSectionHeading);
            pnlSectionCard.Controls.Add(sectionFlow);
            Controls.Add(pnlSectionCard);

            // Availability Card
            Panel pnlStatusCard = new()
            {
                Location = new Point(24, 473),
                Size = new Size(512, 76)
            };
            BooklatTheme.ApplyCardBorder(pnlStatusCard);

            Label lblStatusHeading = new()
            {
                Text = "AVAILABILITY",
                Font = BooklatTheme.CaptionFont,
                ForeColor = BooklatTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(16, 12)
            };

            _rbAll = CreateStatusRadio("All Status", 18, string.Equals(ResultSelection.AvailabilityStatus, "All Status", StringComparison.OrdinalIgnoreCase));
            _rbAvailable = CreateStatusRadio("Available", 145, string.Equals(ResultSelection.AvailabilityStatus, "Available", StringComparison.OrdinalIgnoreCase));
            _rbUnavailable = CreateStatusRadio("Unavailable", 270, string.Equals(ResultSelection.AvailabilityStatus, "Unavailable", StringComparison.OrdinalIgnoreCase));

            pnlStatusCard.Controls.Add(lblStatusHeading);
            pnlStatusCard.Controls.Add(_rbAll);
            pnlStatusCard.Controls.Add(_rbAvailable);
            pnlStatusCard.Controls.Add(_rbUnavailable);
            Controls.Add(pnlStatusCard);

            // Footer Action Buttons: Cancel & Apply changes
            Button btnCancel = new()
            {
                Text = "Cancel",
                Size = new Size(116, 38),
                Location = new Point(286, 564),
                DialogResult = DialogResult.Cancel
            };
            BooklatTheme.ApplyButtonStyle(btnCancel, ButtonRole.Secondary);

            Button btnApply = new()
            {
                Text = "Apply changes",
                Size = new Size(134, 38),
                Location = new Point(402, 564)
            };
            BooklatTheme.ApplyButtonStyle(btnApply, ButtonRole.Primary);
            btnApply.Click += (_, _) =>
            {
                ResultSelection = BuildSelectionFromControls();
                DialogResult = DialogResult.OK;
                Close();
            };

            CancelButton = btnCancel;
            AcceptButton = btnApply;

            Controls.Add(btnCancel);
            Controls.Add(btnApply);
        }

        private RadioButton CreateStatusRadio(string text, int left, bool isChecked) => new()
        {
            Text = text,
            Font = BooklatTheme.BodyFont,
            ForeColor = BooklatTheme.TextPrimary,
            AutoSize = true,
            Location = new Point(left, 36),
            Checked = isChecked
        };

        private void ClearSelections()
        {
            foreach (CheckBox chk in _lccChecks) chk.Checked = false;
            foreach (CheckBox chk in _sectionChecks) chk.Checked = false;
            _rbAll.Checked = true;
        }

        private CatalogFilterSelection BuildSelectionFromControls()
        {
            string status = _rbAvailable.Checked
                ? "Available"
                : _rbUnavailable.Checked
                    ? "Unavailable"
                    : "All Status";

            return new CatalogFilterSelection
            {
                SelectedLccLabels = _lccChecks
                    .Where(c => c.Checked && c.Tag is string)
                    .Select(c => (string)c.Tag!)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase),
                SelectedSections = _sectionChecks
                    .Where(c => c.Checked && c.Tag is string)
                    .Select(c => (string)c.Tag!)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase),
                AvailabilityStatus = status
            };
        }
    }
}