#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Return
{
    public partial class ucReturn : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color CardBorder = Color.FromArgb(224, 218, 205);

        public ucReturn()
        {
            InitializeComponent();
            LayoutRowRightBadges();

            AttachBorder(pnlFindLoansCard, CardBorder, 1);
            AttachBorder(pnlChooseBooksCard, CardBorder, 1);
            AttachBorder(pnlRequestStatusCard, CardBorder, 1);
            AttachBorder(pnlWhatNextCard, Navy, 1);
            AttachBorder(pnlMyRequestsCard, CardBorder, 1);

            chkBook1.CheckedChanged += (_, _) => UpdateSubmitCount();
            chkBook2.CheckedChanged += (_, _) => UpdateSubmitCount();
            chkBook3.CheckedChanged += (_, _) => UpdateSubmitCount();

            txtFilterQuery.TextChanged += (_, _) => ApplyFilter();
            btnLookup.Click += (_, _) => ApplyFilter();

            UpdateSubmitCount();
        }

        private void LayoutRowRightBadges()
        {
            LayoutRow(pnlBookRow1, lblBook1Due, lblBook1Status);
            LayoutRow(pnlBookRow2, lblBook2Due, lblBook2Status);
            LayoutRow(pnlBookRow3, lblBook3Due, lblBook3Status);
        }

        private static void LayoutRow(Panel row, Label dueLabel, Label statusLabel)
        {
            const int rightMargin = 4;
            const int gap = 10;

            statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            statusLabel.Location = new Point(
                row.Width - statusLabel.Width - rightMargin,
                10);

            dueLabel.Location = new Point(
                statusLabel.Left - dueLabel.Width - gap,
                12);
        }

        private static void AttachBorder(Panel panel, Color borderColor, int thickness)
        {
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(borderColor, thickness);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
        }

        private void UpdateSubmitCount()
        {
            int count = (chkBook1.Checked ? 1 : 0)
                      + (chkBook2.Checked ? 1 : 0)
                      + (chkBook3.Checked && chkBook3.Enabled ? 1 : 0);

            btnSubmitReturn.Text = count == 1
                ? "Submit return request (1 book)"
                : $"Submit return request ({count} books)";
            btnSubmitReturn.Enabled = count > 0;
        }

        private void ApplyFilter()
        {
            string q = txtFilterQuery.Text.Trim();

            bool MatchRow(string title, string meta) =>
                string.IsNullOrEmpty(q)
                || title.Contains(q, StringComparison.OrdinalIgnoreCase)
                || meta.Contains(q, StringComparison.OrdinalIgnoreCase);

            pnlBookRow1.Visible = MatchRow(lblBook1Title.Text, lblBook1Meta.Text);
            pnlBookRow2.Visible = MatchRow(lblBook2Title.Text, lblBook2Meta.Text);
            pnlBookRow3.Visible = MatchRow(lblBook3Title.Text, lblBook3Meta.Text);

            int nextTop = 52;
            foreach (Panel row in new[] { pnlBookRow1, pnlBookRow2, pnlBookRow3 })
            {
                if (row.Visible)
                {
                    row.Location = new Point(22, nextTop);
                    nextTop += row.Height + 2;
                }
            }

            LayoutRowRightBadges();
        }
    }
}