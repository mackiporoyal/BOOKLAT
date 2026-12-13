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

        public static Panel CreateBanner(string? customRulesText = null)
        {
            Panel banner = new()
            {
                Height = 38,
                BackColor = BooklatTheme.Surface
            };
            BooklatTheme.ApplyCardBorder(banner);

            Panel leftAccent = new()
            {
                Name = "pnlLeftAccent",
                Location = new Point(0, 0),
                Size = new Size(4, 38),
                BackColor = BooklatTheme.AccentGold
            };

            Label badge = new()
            {
                Name = "lblBorrowRulesBadge",
                Text = "BORROW RULES",
                Font = BooklatTheme.CaptionFont,
                BackColor = BooklatTheme.AccentGold,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(14, 7)
            };

            Label text = new()
            {
                Name = "lblBorrowRulesText",
                Text = string.IsNullOrWhiteSpace(customRulesText) ? DefaultRulesText : customRulesText.Trim(),
                Font = BooklatTheme.SmallBoldFont,
                ForeColor = BooklatTheme.Primary,
                AutoSize = true,
                Location = new Point(130, 10)
            };

            banner.Controls.AddRange(new Control[] { leftAccent, badge, text });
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

            if (width.HasValue)
            {
                banner.Size = new Size(Math.Max(220, width.Value), 38);
            }

            Panel? leftAccent = banner.Controls["pnlLeftAccent"] as Panel;
            Label? badge = banner.Controls["lblBorrowRulesBadge"] as Label;
            Label? text = banner.Controls["lblBorrowRulesText"] as Label;

            if (leftAccent != null)
            {
                leftAccent.Location = new Point(0, 0);
                leftAccent.Size = new Size(4, banner.Height);
            }

            if (badge != null)
            {
                badge.Location = new Point(14, Math.Max(4, (banner.Height - badge.Height) / 2));
            }

            if (text != null)
            {
                int leftOffset = (badge?.Right ?? 118) + 12;
                int topOffset = Math.Max(4, (banner.Height - text.Height) / 2);
                text.Location = new Point(leftOffset, topOffset);
                text.MaximumSize = new Size(Math.Max(120, banner.Width - leftOffset - 12), banner.Height - 8);
            }
        }
    }
}