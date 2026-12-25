using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Enterwell.Clients.Wpf.Notifications.Controls;
using Xunit;

namespace Enterwell.Clients.Wpf.Notifications.Tests
{
    /// <summary>
    /// Tests queueing and dismissing through <see cref="NotificationMessageManager"/> and the message builder.
    /// </summary>
    public class NotificationMessageManagerTests
    {
        private readonly NotificationMessageManager manager = new NotificationMessageManager();
        private readonly List<INotificationMessage> queued = new List<INotificationMessage>();
        private readonly List<INotificationMessage> dismissed = new List<INotificationMessage>();

        public NotificationMessageManagerTests()
        {
            this.manager.OnMessageQueued += (sender, args) => this.queued.Add(args.Message);
            this.manager.OnMessageDismissed += (sender, args) => this.dismissed.Add(args.Message);
        }

        [WpfFact]
        public void Queue_RaisesQueuedOncePerMessage()
        {
            var message = new NotificationMessage();

            this.manager.Queue(message);
            this.manager.Queue(message);

            Assert.Same(message, Assert.Single(this.queued));
        }

        [WpfFact]
        public void Null_IsIgnored()
        {
            this.manager.Queue(null);
            this.manager.Dismiss(null);

            Assert.Empty(this.queued);
            Assert.Empty(this.dismissed);
        }

        [WpfFact]
        public void Dismiss_RaisesDismissedOnce()
        {
            var message = new NotificationMessage();
            this.manager.Queue(message);

            this.manager.Dismiss(message);
            this.manager.Dismiss(message);

            Assert.Same(message, Assert.Single(this.dismissed));
        }

        [WpfFact]
        public void Dismiss_IgnoresMessageThatWasNotQueued()
        {
            this.manager.Dismiss(new NotificationMessage());

            Assert.Empty(this.dismissed);
        }

        [WpfFact]
        public void DismissWithButton_DismissesBeforeInvokingCallback()
        {
            var dismissedBeforeCallback = false;
            var message = this.manager.CreateMessage()
                .Dismiss().WithButton("Later", button => dismissedBeforeCallback = this.dismissed.Count == 1)
                .Queue();

            var later = Assert.IsType<NotificationMessageButton>(Assert.Single(message.Buttons));
            later.Callback(later);

            Assert.True(dismissedBeforeCallback);
            Assert.Same(message, Assert.Single(this.dismissed));
        }

        [WpfFact]
        public void WithButton_DoesNotDismiss()
        {
            var clicked = false;
            var message = this.manager.CreateMessage()
                .WithButton("Try again", button => clicked = true)
                .Queue();

            var tryAgain = Assert.IsType<NotificationMessageButton>(Assert.Single(message.Buttons));
            tryAgain.Callback(tryAgain);

            Assert.True(clicked);
            Assert.Empty(this.dismissed);
        }

        [WpfFact]
        public async Task DismissWithDelay_DismissesAfterTheDelay()
        {
            var completed = new TaskCompletionSource<INotificationMessage>();
            var message = this.manager.CreateMessage()
                .Dismiss().WithDelay(TimeSpan.FromMilliseconds(100), completed.SetResult)
                .Queue();

            Assert.Empty(this.dismissed);

            Assert.Same(message, await completed.Task.OrTimeout());
            Assert.Same(message, Assert.Single(this.dismissed));
        }
    }
}
