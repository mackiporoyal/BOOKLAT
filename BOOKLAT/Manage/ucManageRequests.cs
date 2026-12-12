#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManageRequests : UserControl
    {
        private static readonly Color Navy = Color.FromArgb(16, 35, 72);
        private static readonly Color CardBorder = Color.FromArgb(168, 178, 198);
        private static readonly Color SelectedRowBg = Color.FromArgb(236, 241, 249);

        public ucManageRequests()
        {
            InitializeComponent();

            AttachCardBorder(pnlMainCard);
            AttachCardBorder(pnlReportsCard);
            AttachCardBorder(pnlFinesCard);

            btnFilterAll.Click += (_, _) => SetFilter(btnFilterAll);
            btnFilterBorrow.Click += (_, _) => SetFilter(btnFilterBorrow);
            btnFilterReturn.Click += (_, _) => SetFilter(btnFilterReturn);

            WireRowClick(pnlRow1, "0413", "Juan Dela Cruz", "2026-00123 · Credit 92", "Organic Chemistry", "ACC-2026-0118 · Due Dec 15", "On time");
            WireRowClick(pnlRow2, "0414", "Maria Lopez", "2026-00148 · Credit 98", "Web Development", "ACC-2026-0129 · Due Dec 16", "On time");
            WireRowClick(pnlRow3, "0416", "Juan Dela Cruz", "2026-00123 · Credit 92", "Physics for Scientists", "ACC-2026-0142 · Due Dec 5", "2 days overdue");
            WireRowClick(pnlRow4, "0417", "Ana Cruz", "2026-00161 · Credit 85", "Astronomy", "ACC-2026-0104 · Due Dec 8", "4 days overdue");

            rdoGoodCondition.CheckedChanged += (_, _) => UpdateConditionPreview();
            rdoDamaged.CheckedChanged += (_, _) => UpdateConditionPreview();
            rdoLost.CheckedChanged += (_, _) => UpdateConditionPreview();
        }

        private static void AttachCardBorder(Panel card)
        {
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
        }

        private void SetFilter(Button active)
        {
            foreach (Button btn in new[] { btnFilterAll, btnFilterBorrow, btnFilterReturn })
            {
                bool isActive = ReferenceEquals(btn, active);
                btn.BackColor = isActive ? Navy : Color.White;
                btn.ForeColor = isActive ? Color.White : Navy;
                btn.FlatAppearance.BorderSize = isActive ? 0 : 1;
            }
        }

        private void WireRowClick(
            Panel row,
            string requestId,
            string student,
            string studentMeta,
            string book,
            string bookMeta,
            string overdueText)
        {
            void SelectRow(object? sender, EventArgs e)
            {
                foreach (Panel r in new[] { pnlRow1, pnlRow2, pnlRow3, pnlRow4 })
                {
                    r.BackColor = ReferenceEquals(r, row) ? SelectedRowBg : Color.White;
                }

                lblSelectedHeading.Text = $"RETURN REQUEST #{requestId}";
                lblSelectedStudent.Text = student;
                lblSelectedStudentMeta.Text = studentMeta;
                lblSelectedBook.Text = book;
                lblSelectedBookMeta.Text = bookMeta;
                lblSelectedOverdue.Text = overdueText;
                lblSelectedOverdue.ForeColor = overdueText.Contains("overdue", StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(185, 38, 38)
                    : Color.FromArgb(24, 128, 68);

                UpdateConditionPreview();
            }

            row.Click += SelectRow;
            foreach (Control child in row.Controls)
            {
                child.Click += SelectRow;
            }
        }

        private void UpdateConditionPreview()
        {
            if (rdoDamaged.Checked)
            {
                lblFineCaption.Text = "Overdue + damage fine";
                lblFineValue.Text = "₱170.00";
                lblCreditValue.Text = "92 → 82 (-10 pts)";
            }
            else if (rdoLost.Checked)
            {
                lblFineCaption.Text = "Overdue + replacement fine";
                lblFineValue.Text = "₱520.00";
                lblCreditValue.Text = "92 → 77 (-15 pts)";
            }
            else
            {
                lblFineCaption.Text = "Overdue fine (2 days)";
                lblFineValue.Text = "₱20.00";
                lblCreditValue.Text = "92 → 87 (-5 pts)";
            }
        }
    }
}