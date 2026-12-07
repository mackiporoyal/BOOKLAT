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

    public sealed record ButtonStyleSpec(
        Color BackColor,
        Color HoverBackColor,
        Color ForeColor,
        Color BorderColor,
        int BorderSize = 1);

    public static class BooklatTheme
    {
        public static readonly Color Canvas = Color.FromArgb(248, 250, 252);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceSubtle = Color.FromArgb(241, 245, 249);
        public static readonly Color Border = Color.FromArgb(203, 213, 225);

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);

        public static readonly Color Primary = Color.FromArgb(30, 64, 175);
        public static readonly Color PrimaryHover = Color.FromArgb(23, 50, 140);

        public static readonly Color Danger = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerHover = Color.FromArgb(153, 27, 27);

        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 12F, FontStyle.Bold);

        public static ButtonStyleSpec GetButtonStyle(ButtonRole role) => role switch
        {
            ButtonRole.Primary => new ButtonStyleSpec(
                BackColor: Primary,
                HoverBackColor: PrimaryHover,
                ForeColor: Color.White,
                BorderColor: Primary,
                BorderSize: 0),

            ButtonRole.Danger => new ButtonStyleSpec(
                BackColor: Danger,
                HoverBackColor: DangerHover,
                ForeColor: Color.White,
                BorderColor: Danger,
                BorderSize: 0),

            ButtonRole.Ghost => new ButtonStyleSpec(
                BackColor: Color.Transparent,
                HoverBackColor: SurfaceSubtle,
                ForeColor: TextSecondary,
                BorderColor: Color.Transparent,
                BorderSize: 0),

            _ => new ButtonStyleSpec(
                BackColor: Surface,
                HoverBackColor: SurfaceSubtle,
                ForeColor: TextPrimary,
                BorderColor: Border,
                BorderSize: 1)
        };

        public static void ApplyButtonStyle(Button button, ButtonRole role)
        {
            if (button == null) throw new ArgumentNullException(nameof(button));

            ButtonStyleSpec spec = GetButtonStyle(role);

            button.FlatStyle = FlatStyle.Flat;
            button.Font = BoldFont;
            button.BackColor = spec.BackColor;
            button.ForeColor = spec.ForeColor;
            button.FlatAppearance.BorderColor = spec.BorderColor;
            button.FlatAppearance.BorderSize = spec.BorderSize;
            button.FlatAppearance.MouseOverBackColor = spec.HoverBackColor;
            button.FlatAppearance.MouseDownBackColor = spec.HoverBackColor;
            button.Cursor = Cursors.Hand;

            button.MouseEnter -= OnButtonMouseEnter;
            button.MouseLeave -= OnButtonMouseLeave;
            button.Tag = spec;

            button.MouseEnter += OnButtonMouseEnter;
            button.MouseLeave += OnButtonMouseLeave;
        }

        private static void OnButtonMouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ButtonStyleSpec spec && btn.Enabled)
            {
                btn.BackColor = spec.HoverBackColor;
            }
        }

        private static void OnButtonMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ButtonStyleSpec spec)
            {
                btn.BackColor = spec.BackColor;
            }
        }
    }
}