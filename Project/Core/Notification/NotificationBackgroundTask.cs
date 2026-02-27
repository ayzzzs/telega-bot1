using System;
using System.Threading;
using System.Threading.Tasks;
using bbbbb.Project.Core.Services;
using Telegram.Bot;

namespace bbbbb.Project.BackgroundTasks
{
    public class NotificationBackgroundTask : BackgroundTask
    {
        private readonly INotificationService _notificationService;
        private readonly ITelegramBotClient _bot;

        public NotificationBackgroundTask(
            INotificationService notificationService,
            ITelegramBotClient bot)
            : base(TimeSpan.FromMinutes(1), nameof(NotificationBackgroundTask))
        {
            _notificationService = notificationService;
            _bot = bot;
        }

        protected override async Task Execute(CancellationToken ct)
        {
            var notifications = await _notificationService.GetScheduledNotification(DateTime.UtcNow, ct);

            Console.WriteLine($"[NotificationBackgroundTask] Found {notifications.Count} notifications to send");

            foreach (var notification in notifications)
            {
                try
                {
                    await _bot.SendMessage(
                        notification.User.TelegramUserId,
                        notification.Text,
                        cancellationToken: ct
                    );

                    await _notificationService.MarkNotified(notification.Id, ct);

                    Console.WriteLine($"[NotificationBackgroundTask] Sent notification {notification.Id} to user {notification.User.TelegramUserId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[NotificationBackgroundTask] Failed to send notification {notification.Id}: {ex.Message}");
                }
            }
        }
    }
}