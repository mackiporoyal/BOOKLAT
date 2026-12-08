#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.UI.Styling;

namespace BOOKLAT.UI.Navigation
{
    public enum NavDestination
    {
        Dashboard,
        Browse,
        Scan,
        Return,
        Manage
    }

    public sealed class SideNavController
    {
        private static readonly Color ActiveFillColor = Color.FromArgb(248, 246, 240);
        private static readonly Color InactiveTextColor = Color.FromArgb(232, 236, 244);
        private static readonly Color HoverNavyColor = Color.FromArgb(28, 52, 92);

        private readonly Panel _contentHost;
        private readonly Dictionary<NavDestination, Button> _navButtons = new();
        private readonly Dictionary<NavDestination, Func<UserControl>> _factories = new();
        private readonly Dictionary<NavDestination, UserControl> _cachedViews = new();

        public NavDestination? CurrentDestination { get; private set; }

        public SideNavController(Panel contentHost)
        {
            _contentHost = contentHost ?? throw new ArgumentNullException(nameof(contentHost));
        }

        public void Register(NavDestination destination, Button navButton, Func<UserControl> viewFactory)
        {
            _navButtons[destination] = navButton ?? throw new ArgumentNullException(nameof(navButton));
            _factories[destination] = viewFactory ?? throw new ArgumentNullException(nameof(viewFactory));
            PrepareButton(navButton);
            StyleInactive(navButton);
        }

        public void NavigateTo(NavDestination destination)
        {
            if (!_factories.TryGetValue(destination, out Func<UserControl>? factory))
            {
                return;
            }

            if (!_cachedViews.TryGetValue(destination, out UserControl? view))
            {
                view = factory();
                view.Dock = DockStyle.Fill;
                _cachedViews[destination] = view;
            }

            _contentHost.SuspendLayout();
            foreach (Control existing in _contentHost.Controls)
            {
                if (!ReferenceEquals(existing, view))
                {
                    existing.Visible = false;
                }
            }

            if (!view.Visible)
            {
                view.Visible = true;
            }

            if (!_contentHost.Controls.Contains(view))
            {
                _contentHost.Controls.Add(view);
            }

            view.BringToFront();
            _contentHost.ResumeLayout(true);

            CurrentDestination = destination;
            UpdateButtonStates(destination);
        }

        private void UpdateButtonStates(NavDestination activeDestination)
        {
            foreach (var kvp in _navButtons)
            {
                if (kvp.Key == activeDestination)
                {
                    StyleActive(kvp.Value);
                }
                else
                {
                    StyleInactive(kvp.Value);
                }
            }
        }

        private static void PrepareButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(18, 0, 12, 0);
        }

        private static void StyleActive(Button button)
        {
            button.BackColor = ActiveFillColor;
            button.ForeColor = BooklatTheme.Primary;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ActiveFillColor;
            button.FlatAppearance.MouseDownBackColor = ActiveFillColor;
        }

        private static void StyleInactive(Button button)
        {
            button.BackColor = BooklatTheme.Primary;
            button.ForeColor = InactiveTextColor;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = HoverNavyColor;
            button.FlatAppearance.MouseDownBackColor = HoverNavyColor;
        }
    }
}