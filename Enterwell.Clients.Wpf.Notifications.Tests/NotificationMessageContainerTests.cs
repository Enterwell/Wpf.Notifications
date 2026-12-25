using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using Enterwell.Clients.Wpf.Notifications.Controls;
using Xunit;

namespace Enterwell.Clients.Wpf.Notifications.Tests
{
    /// <summary>
    /// Tests what <see cref="NotificationMessageContainer"/> shows, and what it exposes to UI Automation.
    /// </summary>
    public class NotificationMessageContainerTests
    {
        private readonly NotificationMessageManager manager = new NotificationMessageManager();

        [WpfFact]
        public void QueuedMessages_AreShownInOrder()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };

            var first = this.manager.CreateMessage().HasMessage("First").Queue();
            var second = this.manager.CreateMessage().HasMessage("Second").Queue();

            Assert.Equal(new object[] { first, second }, container.Items.Cast<object>());
        }

        [WpfFact]
        public void DismissedMessage_IsRemoved()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };
            var first = this.manager.CreateMessage().HasMessage("First").Queue();
            var second = this.manager.CreateMessage().HasMessage("Second").Queue();

            this.manager.Dismiss(first);

            Assert.Same(second, Assert.Single(container.Items.Cast<object>()));
        }

        [WpfFact]
        public void ReplacingManager_StopsShowingMessagesFromTheOldOne()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };
            var newManager = new NotificationMessageManager();
            container.Manager = newManager;

            this.manager.CreateMessage().HasMessage("Old").Queue();
            var message = newManager.CreateMessage().HasMessage("New").Queue();

            Assert.Same(message, Assert.Single(container.Items.Cast<object>()));
        }

        [WpfFact]
        public async Task AnimatedMessage_StaysUntilItsFadeOutCompletes()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };
            using (TestWindow.Show(container))
            {
                var message = this.manager.CreateMessage()
                    .Animates(true)
                    .AnimationInDuration(0.05)
                    .AnimationOutDuration(0.2)
                    .HasMessage("Animated")
                    .Queue();
                var dismissed = new TaskCompletionSource<INotificationMessage>();
                this.manager.OnMessageDismissed += (sender, args) => dismissed.SetResult(args.Message);

                this.manager.Dismiss(message);
                Assert.Same(message, Assert.Single(container.Items.Cast<object>()));

                Assert.Same(message, await dismissed.Task.OrTimeout());
                Assert.Empty(container.Items);
            }
        }

        [WpfFact]
        public void Buttons_AreExposedToUIAutomationAsButtons()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };
            using (TestWindow.Show(container))
            {
                this.manager.CreateMessage()
                    .HasMessage("Update available")
                    .WithButton("Update now", button => { })
                    .Dismiss().WithButton("Later", button => { })
                    .Queue();
                container.UpdateLayout();

                var buttons = GetPeers(container)
                    .Where(peer => peer.GetAutomationControlType() == AutomationControlType.Button)
                    .Select(peer => peer.GetName());

                Assert.Equal(new[] { "Update now", "Later" }, buttons);
            }
        }

        [WpfFact]
        public void MessageText_IsExposedToUIAutomation()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };
            using (TestWindow.Show(container))
            {
                this.manager.CreateMessage().HasBadge("Info").HasHeader("Header").HasMessage("Update available").Queue();
                container.UpdateLayout();

                var texts = GetPeers(container)
                    .Where(peer => peer.GetAutomationControlType() == AutomationControlType.Text)
                    .Select(peer => peer.GetName());

                Assert.Equal(new[] { "Info", "Header", "Update available" }, texts);
            }
        }

        [WpfFact]
        public async Task Button_CanBeInvokedThroughUIAutomation()
        {
            var container = new NotificationMessageContainer { Manager = this.manager };
            using (TestWindow.Show(container))
            {
                var clicked = new TaskCompletionSource<bool>();
                this.manager.CreateMessage()
                    .HasMessage("Update available")
                    .Dismiss().WithButton("Later", button => clicked.SetResult(true))
                    .Queue();
                container.UpdateLayout();

                var later = GetPeers(container).First(peer => peer.GetName() == "Later");
                var invoke = Assert.IsAssignableFrom<IInvokeProvider>(later.GetPattern(PatternInterface.Invoke));
                invoke.Invoke();

                Assert.True(await clicked.Task.OrTimeout());
                Assert.Empty(container.Items);
            }
        }

        /// <summary>
        /// Gets every automation peer below the container, in tree order.
        /// </summary>
        private static IEnumerable<AutomationPeer> GetPeers(NotificationMessageContainer container)
        {
            return Descendants(UIElementAutomationPeer.CreatePeerForElement(container));
        }

        private static IEnumerable<AutomationPeer> Descendants(AutomationPeer parent)
        {
            foreach (var child in parent.GetChildren() ?? new List<AutomationPeer>())
            {
                yield return child;

                foreach (var descendant in Descendants(child))
                    yield return descendant;
            }
        }
    }
}
