#nullable enable
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Common
{
    internal static class DataGridViewStyler
    {
        public static void ApplyStandardStyle(
            DataGridView grid,
            int headerHeight,
            Padding? cellPadding = null,
            bool fixedHeaderHeight = false)
        {
            grid.BackgroundColor = BooklatTheme.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BooklatTheme.BorderWarm;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = headerHeight;

            if (fixedHeaderHeight)
            {
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            }

            grid.ColumnHeadersDefaultCellStyle.BackColor = BooklatTheme.SurfaceSubtle;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = BooklatTheme.TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font = BooklatTheme.CaptionFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = BooklatTheme.SurfaceSubtle;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = BooklatTheme.TextSecondary;

            grid.DefaultCellStyle.BackColor = BooklatTheme.Surface;
            grid.DefaultCellStyle.ForeColor = BooklatTheme.TextPrimary;
            grid.DefaultCellStyle.Font = BooklatTheme.SmallFont;
            grid.DefaultCellStyle.SelectionBackColor = BooklatTheme.Surface;
            grid.DefaultCellStyle.SelectionForeColor = BooklatTheme.TextPrimary;

            if (cellPadding.HasValue)
            {
                Padding padding = cellPadding.Value;
                grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(padding.Left, 0, padding.Right, 0);
                grid.DefaultCellStyle.Padding = padding;
            }
        }
    }
}
