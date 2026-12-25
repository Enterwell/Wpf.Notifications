using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace Enterwell.Clients.Wpf.Notifications.Controls
{
    /// <summary>
    /// Hosts the buttons of a notification message.
    /// </summary>
    /// <remarks>
    /// The default <see cref="ItemsControl"/> automation peer on .NET and recent .NET Framework versions wraps each button in a data item
    /// that can't be invoked. This control exposes the buttons themselves to UI Automation.
    /// </remarks>
    internal class NotificationMessageButtonsControl : ItemsControl
    {
        /// <inheritdoc />
        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new FrameworkElementAutomationPeer(this);
        }
    }
}
