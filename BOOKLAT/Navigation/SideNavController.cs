#nullable enable
using System;
using System.Collections.Generic;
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
        private readonly Panel _contentHost;
        private readonly Dictionary<NavDestination, Button> _navButtons = new();
        private readonly Dictionary<NavDestination, Func<Control>> _viewFactories = new();
        private readonly Dictionary<NavDestination, Control> _cachedViews = new();

        public NavDestination? CurrentDestination { get; private set; }

        public SideNavController(Panel contentHost)
        {
            _contentHost = contentHost ?? throw new ArgumentNullException(nameof(contentHost));
        }

        public void Register(NavDestination destination, Button navButton, Func<Control> viewFactory)
        {
            if (navButton == null) throw new ArgumentNullException(nameof(navButton));
            if (viewFactory == null) throw new ArgumentNullException(nameof(viewFactory));

            _navButtons[destination] = navButton;
            _viewFactories[destination] = viewFactory;

            BooklatTheme.ApplyButtonStyle(navButton, ButtonRole.Ghost);
            navButton.Tag = destination;
            navButton.Click -= OnNavButtonClick;
            navButton.Click += OnNavButtonClick;
        }

        public void NavigateTo(NavDestination destination)
        {
            if (!_viewFactories.TryGetValue(destination, out Func<Control>? factory))
                return;

            if (!_cachedViews.TryGetValue(destination, out Control? view))
            {
                view = factory();
                view.Dock = DockStyle.Fill;
                _cachedViews[destination] = view;
            }

            _contentHost.SuspendLayout();
            _contentHost.Controls.Clear();
            _contentHost.Controls.Add(view);
            _contentHost.ResumeLayout(performLayout: true);

            CurrentDestination = destination;
            HighlightActiveButton(destination);
        }

        private void OnNavButtonClick(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is NavDestination destination)
            {
                NavigateTo(destination);
            }
        }

        private void HighlightActiveButton(NavDestination activeDestination)
        {
            foreach (var pair in _navButtons)
            {
                bool isActive = pair.Key == activeDestination;
                BooklatTheme.ApplyButtonStyle(
                    pair.Value,
                    isActive ? ButtonRole.Primary : ButtonRole.Ghost);
            }
        }
    }
}