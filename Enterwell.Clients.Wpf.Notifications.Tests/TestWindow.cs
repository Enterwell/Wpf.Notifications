using System;
using System.Windows;

namespace Enterwell.Clients.Wpf.Notifications.Tests
{
    /// <summary>
    /// Hosts a control in a window that is off screen and never takes focus, so that templates and animations run.
    /// </summary>
    internal sealed class TestWindow : IDisposable
    {
        private readonly Window window;

        private TestWindow(UIElement content)
        {
            this.window = new Window
            {
                Content = content,
                Width = 600,
                Height = 400,
                Left = -10000,
                Top = -10000,
                WindowStartupLocation = WindowStartupLocation.Manual,
                ShowActivated = false,
                ShowInTaskbar = false
            };
            this.window.Show();
        }

        public static TestWindow Show(UIElement content)
        {
            return new TestWindow(content);
        }

        public void Dispose()
        {
            this.window.Close();
        }
    }
}
