using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LinqToDB;
using LinqToDB.Async;
using bbbbb.Project.Core.Entities;
using bbbbb.Project.Core.Services;
using bbbbb.Project.Core.DataAccess.Models;

namespace bbbbb.Project.Infrastructure.DataAccess
{
    public class NotificationService : INotificationService
    {
        private readonly IDataContextFactory<ToDoDataContext> _factory;

        public NotificationService(IDataContextFactory<ToDoDataContext> factory)
        {
            _factory = factory;
        }

        public async Task<bool> ScheduleNotification(
            Guid userId,
            string type,
            string text,
            DateTime scheduledAt,
            CancellationToken ct)
        {
            using var db = _factory.CreateDataContext();

            // Если уже есть запись с таким userId и type — не добавляем
            var exists = await db.Notifications
                .AnyAsync(n => n.UserId == userId && n.Type == type, ct);

            if (exists)
                return false;

            var model = new NotificationModel
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Type = type,
                Text = text,
                ScheduledAt = scheduledAt,
                IsNotified = false,
                NotifiedAt = null
            };

            await db.InsertAsync(model, token: ct);
            return true;
        }

        public async Task<IReadOnlyList<Notification>> GetScheduledNotification(DateTime scheduledBefore, CancellationToken ct)
        {
            using var db = _factory.CreateDataContext();

            var models = await db.Notifications
                .Where(n => !n.IsNotified && n.ScheduledAt <= scheduledBefore)
                .LoadWith(n => n.User)
                .ToListAsync(ct);

            return models.Select(MapFromModel).ToList();
        }

        public async Task MarkNotified(Guid notificationId, CancellationToken ct)
        {
            using var db = _factory.CreateDataContext();

            await db.Notifications
                .Where(n => n.Id == notificationId)
                .Set(n => n.IsNotified, true)
                .Set(n => n.NotifiedAt, DateTime.UtcNow)
                .UpdateAsync(ct);
        }

        private static Notification MapFromModel(NotificationModel model) => new()
        {
            Id = model.Id,
            User = new ToDoUser
            {
                UserId = model.User.UserId,
                TelegramUserId = model.User.TelegramUserId,
                Username = model.User.Username
            },
            Type = model.Type,
            Text = model.Text,
            ScheduledAt = model.ScheduledAt,
            IsNotified = model.IsNotified,
            NotifiedAt = model.NotifiedAt
        };
    }
}