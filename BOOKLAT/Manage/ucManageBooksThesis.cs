#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Manage
{
    public partial class ucManageBooksThesis : UserControl
    {
        private static readonly Color CardBorder = Color.FromArgb(168, 178, 198);

        public ucManageBooksThesis()
        {
            InitializeComponent();

            AttachBorder(pnlAddBookCard);
            AttachBorder(pnlDeleteBookCard);
            AttachBorder(pnlThesisCard);
            AttachBorder(pnlActivityCard);
            AttachBorder(pnlAssistantsCard);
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