#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManageUsers : UserControl
    {
        private static readonly Color CardBorder = Color.FromArgb(168, 178, 198);

        public ucManageUsers()
        {
            InitializeComponent();

            AttachBorder(pnlSearchUserCard);
            AttachBorder(pnlBorrowingCard);
            AttachBorder(pnlAddUserCard);
            AttachBorder(pnlDeactivateCard);
        }

        private static void AttachBorder(Panel panel)
        {
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
        }
    }
}