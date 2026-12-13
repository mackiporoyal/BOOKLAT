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
        Ghost
    }

    public static class BooklatTheme
    {
        // Global font multiplier — adjust this single value (e.g., 1.15f, 1.25f, 1.35f) to scale fonts app-wide
        public static float FontScale { get; set; } = 1.20f;

        private static float S(float basePt) => (float)Math.Round(basePt * FontScale, 1);

        // Core Palette (STI Navy, Warm Canvas, Gold Accent)
        public static Color Primary => Color.FromArgb(15, 33, 71);
        public static Color AccentGold => Color.FromArgb(242, 183, 5);
        public static Color Canvas => Color.FromArgb(248, 246, 241);
        public static Color Surface => Color.White;
        public static Color SurfaceSubtle => Color.FromArgb(238, 242, 248);
        public static Color TextPrimary => Color.FromArgb(24, 32, 48);
        public static Color TextSecondary => Color.FromArgb(95, 105, 122);
        public static Color BorderWarm => Color.FromArgb(224, 219, 209);
        public static Color Success => Color.FromArgb(22, 128, 68);
        public static Color Danger => Color.FromArgb(185, 28, 28);

        // Centralized Typography Tokens
        public static Font HeroTitleFont => new("Georgia", S(20f), FontStyle.Bold);
        public static Font PageTitleFont => new("Georgia", S(16f), FontStyle.Bold);
        public static Font HeadingFont => new("Segoe UI", S(13f), FontStyle.Bold);
        public static Font SubHeadingFont => new("Segoe UI", S(11f), FontStyle.Bold);
        public static Font BodyFont => new("Segoe UI", S(10f), FontStyle.Regular);
        public static Font BoldFont => new("Segoe UI", S(10f), FontStyle.Bold);
        public static Font SmallFont => new("Segoe UI", S(9f), FontStyle.Regular);
        public static Font SmallBoldFont => new("Segoe UI", S(9f), FontStyle.Bold);
        public static Font CaptionFont => new("Segoe UI", S(8.5f), FontStyle.Bold);
        public static Font CoverTitleFont => new("Georgia", S(13.5f), FontStyle.Bold);
        public static Font CoverAuthorFont => new("Segoe UI", S(9.5f), FontStyle.Regular);
        public static Font MapZoneFont => new("Segoe UI", S(9f), FontStyle.Bold);

        // Surface & Container Helpers
        public static void ApplyViewCanvas(Control control)
        {
            control.BackColor = Canvas;
            control.ForeColor = TextPrimary;
            control.Font = BodyFont;
        }

        public static void ApplyCanvas(Control control)
        {
            control.BackColor = Canvas;
            control.ForeColor = TextPrimary;
        }

        public static void ApplySurface(Control control)
        {
            control.BackColor = Surface;
            control.ForeColor = TextPrimary;
        }

        public static void ApplyCardBorder(Panel panel)
        {
            panel.BackColor = Surface;
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void StyleMutedLabel(Label label)
        {
            label.Font = SmallFont;
            label.ForeColor = TextSecondary;
        }

        public static void ApplyButtonStyle(Button button, ButtonRole role)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;

            switch (role)
            {
                case ButtonRole.Primary:
                    button.BackColor = Primary;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.BorderColor = Primary;
                    button.FlatAppearance.BorderSize = 1;
                    break;

                case ButtonRole.Secondary:
                    button.BackColor = Surface;
                    button.ForeColor = Primary;
                    button.FlatAppearance.BorderColor = Primary;
                    button.FlatAppearance.BorderSize = 1;
                    break;

                case ButtonRole.Ghost:
                    button.BackColor = Color.Transparent;
                    button.ForeColor = Primary;
                    button.FlatAppearance.BorderSize = 0;
                    break;
            }
        }
    }
}