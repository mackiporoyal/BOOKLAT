#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BOOKLAT.UI.Styling
{
    public enum ButtonRole
    {
        Primary,
        Secondary,
        Ghost,
        Danger
    }

    public readonly record struct ButtonStyleSpec(
        Color BackColor,
        Color ForeColor,
        Color HoverBackColor,
        Color BorderColor,
        int BorderSize);

    public static class BooklatTheme
    {
        // Core palette aligned with BOOKLAT navy, cream canvas, and warm surface styling
        public static readonly Color Canvas = Color.FromArgb(250, 246, 238);
        public static readonly Color Surface = Color.FromArgb(255, 253, 249);
        public static readonly Color SurfaceSubtle = Color.FromArgb(232, 237, 246);
        public static readonly Color Primary = Color.FromArgb(16, 35, 72);
        public static readonly Color PrimaryHover = Color.FromArgb(30, 54, 102);
        public static readonly Color AccentGold = Color.FromArgb(245, 184, 0);
        public static readonly Color BorderWarm = Color.FromArgb(224, 219, 208);
        public static readonly Color TextSecondary = Color.FromArgb(95, 108, 128);
        public static readonly Color Danger = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerHover = Color.FromArgb(153, 27, 27);

        // Shared typography
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font HeadingFont = new Font("Georgia", 14F, FontStyle.Bold);

        public static ButtonStyleSpec GetButtonStyle(ButtonRole role) => role switch
        {
            ButtonRole.Primary => new ButtonStyleSpec(
                BackColor: Primary,
                ForeColor: Color.White,
                HoverBackColor: PrimaryHover,
                BorderColor: Primary,
                BorderSize: 0),

            ButtonRole.Secondary => new ButtonStyleSpec(
                BackColor: Surface,
                ForeColor: Primary,
                HoverBackColor: SurfaceSubtle,
                BorderColor: BorderWarm,
                BorderSize: 1),

            ButtonRole.Ghost => new ButtonStyleSpec(
                BackColor: PrimaryHover,
                ForeColor: Color.White,
                HoverBackColor: Primary,
                BorderColor: BorderWarm,
                BorderSize: 1),

            ButtonRole.Danger => new ButtonStyleSpec(
                BackColor: Danger,
                ForeColor: Color.White,
                HoverBackColor: DangerHover,
                BorderColor: Danger,
                BorderSize: 0),

            _ => new ButtonStyleSpec(
                BackColor: Primary,
                ForeColor: Color.White,
                HoverBackColor: PrimaryHover,
                BorderColor: Primary,
                BorderSize: 0)
        };

        public static void ApplyButtonStyle(Button? button, ButtonRole role)
        {
            if (button == null) throw new ArgumentNullException(nameof(button));

            ButtonStyleSpec spec = GetButtonStyle(role);
            int borderSize = Math.Max(0, spec.BorderSize);

            // ButtonBase rejects Color.Transparent on FlatAppearance.BorderColor
            Color effectiveBorderColor = (borderSize <= 0 || spec.BorderColor == Color.Transparent || spec.BorderColor.A == 0)
                ? spec.BackColor
                : spec.BorderColor;

            button.FlatStyle = FlatStyle.Flat;
            button.Font = BoldFont;
            button.BackColor = spec.BackColor;
            button.ForeColor = spec.ForeColor;
            button.FlatAppearance.BorderColor = effectiveBorderColor;
            button.FlatAppearance.BorderSize = borderSize;
            button.FlatAppearance.MouseOverBackColor = spec.HoverBackColor;
            button.FlatAppearance.MouseDownBackColor = spec.HoverBackColor;
        }

        public static void ApplyCanvas(Control? control)
        {
            if (control == null) throw new ArgumentNullException(nameof(control));

            control.BackColor = Canvas;
            control.ForeColor = Primary;
        }

        public static void ApplySurface(Control? control, bool subtle = false)
        {
            if (control == null) throw new ArgumentNullException(nameof(control));

            control.BackColor = subtle ? SurfaceSubtle : Surface;
            control.ForeColor = Primary;
        }

        public static void StyleSectionHeader(Label? label, float? fontSize = null)
        {
            if (label == null) throw new ArgumentNullException(nameof(label));

            label.Font = fontSize.HasValue
                ? new Font(HeadingFont.FontFamily, fontSize.Value, HeadingFont.Style)
                : HeadingFont;
            label.ForeColor = Primary;
        }

        public static void StyleMutedLabel(Label? label, bool bold = false)
        {
            if (label == null) throw new ArgumentNullException(nameof(label));

            label.Font = bold ? BoldFont : BodyFont;
            label.ForeColor = TextSecondary;
        }

        public static void ApplyWarmBorder(Panel? panel, float thickness = 1F)
        {
            if (panel == null) throw new ArgumentNullException(nameof(panel));

            panel.BackColor = Surface;
            panel.Tag = thickness;
            panel.Paint -= WarmBorderPaintHandler;
            panel.Paint += WarmBorderPaintHandler;
            panel.Invalidate();
        }

        private static void WarmBorderPaintHandler(object? sender, PaintEventArgs e)
        {
            if (sender is not Control c) return;

            float width = c.Tag is float f ? f : 1F;
            using Pen pen = new Pen(BorderWarm, width);
            e.Graphics.DrawRectangle(pen, 0.5F, 0.5F, Math.Max(1F, c.Width - 1F), Math.Max(1F, c.Height - 1F));
        }
    }
}