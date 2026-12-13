#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Common
{
    public static class BorrowRulesBannerRenderer
    {
        public const string DefaultRulesText =
            "Circulation = 5-day limit  •  Filipiniana = 3-day limit  •  " +
            "Teacher accounts = No time limit  •  1 copy left queues (12-hr pickup)";

        public const string QueueRulesText =
            "1 copy left or 0 copies on shelf enters the queue  •  " +
            "Requests require admin approval  •  12-hr pickup window once notified";

        public static Panel CreateBanner(string? customRulesText = null, string badgeText = "BORROW RULES")
        {
            Panel banner = new()
            {
                Height = 46,
                BackColor = BooklatTheme.Surface
            };
            BooklatTheme.ApplyCardBorder(banner);

            Panel leftAccent = new()
            {
                Name = "pnlLeftAccent",
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = BooklatTheme.AccentGold
            };

            Label badge = new()
            {
                Name = "lblBorrowRulesBadge",
                Text = string.IsNullOrWhiteSpace(badgeText) ? "BORROW RULES" : badgeText.Trim(),
                Font = BooklatTheme.CaptionFont,
                BackColor = BooklatTheme.AccentGold,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(16, 10)
            };

            Label text = new()
            {
                Name = "lblBorrowRulesText",
                Text = string.IsNullOrWhiteSpace(customRulesText) ? DefaultRulesText : customRulesText.Trim(),
                Font = BooklatTheme.SmallBoldFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(138, 0),
                Size = new Size(840, 46)
            };

            banner.Controls.AddRange(new Control[] { text, badge, leftAccent });
            leftAccent.BringToFront();
            banner.Resize += (_, _) => LayoutBanner(banner);
            LayoutBanner(banner);
            return banner;
        }

        public static void LayoutBanner(Panel banner, int? x = null, int? y = null, int? width = null)
        {
            if (x.HasValue && y.HasValue)
            {
                banner.Location = new Point(x.Value, y.Value);
            }

            int h = banner.Height > 0 ? banner.Height : 46;
            if (width.HasValue)
            {
                banner.Size = new Size(Math.Max(220, width.Value), h);
            }

            Panel? leftAccent = banner.Controls["pnlLeftAccent"] as Panel;
            Label? badge = banner.Controls["lblBorrowRulesBadge"] as Label;
            Label? text = banner.Controls["lblBorrowRulesText"] as Label;

            if (leftAccent != null)
            {
                leftAccent.Dock = DockStyle.Left;
                leftAccent.Width = 5;
                leftAccent.BringToFront();
            }

            if (badge != null)
            {
                badge.Location = new Point(16, Math.Max(4, (banner.Height - badge.Height) / 2));
            }

            if (text != null)
            {
                int leftOffset = (badge?.Right ?? 126) + 12;
                text.TextAlign = ContentAlignment.MiddleLeft;
                text.Location = new Point(leftOffset, 0);
                text.Size = new Size(Math.Max(140, banner.Width - leftOffset - 16), banner.Height);
            }
        }
    }
}