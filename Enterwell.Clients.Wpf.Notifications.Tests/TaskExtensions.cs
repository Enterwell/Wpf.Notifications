using System;
using System.Threading.Tasks;

namespace Enterwell.Clients.Wpf.Notifications.Tests
{
    internal static class TaskExtensions
    {
        /// <summary>
        /// Awaits the task, failing instead of hanging when it doesn't complete.
        /// </summary>
        public static async Task<T> OrTimeout<T>(this Task<T> task)
        {
            if (await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(10))) != task)
                throw new TimeoutException("The expected event did not happen within 10 seconds.");

            return await task;
        }
    }
}
