using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using bbbbb.Project.Core.Repositories;
using bbbbb.Project.Core.Services;

namespace bbbbb.Project.BackgroundTasks
{
    public class TodayBackgroundTask : BackgroundTask
    {
        private readonly INotificationService _notificationService;
        private readonly IUserRepository _userRepository;
        private readonly IToDoRepository _toDoRepository;

        public TodayBackgroundTask(
            INotificationService notificationService,
            IUserRepository userRepository,
            IToDoRepository toDoRepository)
            : base(TimeSpan.FromDays(1), nameof(TodayBackgroundTask))
        {
            _notificationService = notificationService;
            _userRepository = userRepository;
            _toDoRepository = toDoRepository;
        }

        protected override async Task Execute(CancellationToken ct)
        {
            var users = await _userRepository.GetUsers(ct);

            Console.WriteLine($"[TodayBackgroundTask] Building today's digest for {users.Count} users");

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            foreach (var user in users)
            {
                var todayTasks = await _toDoRepository.GetActiveWithDeadline(user.UserId, today, tomorrow, ct);

                if (!todayTasks.Any())
                    continue;

                var type = $"Today_{DateOnly.FromDateTime(DateTime.UtcNow)}";

                var taskList = string.Join("\n", todayTasks.Select((t, i) => $"{i + 1}. {t.Name}"));
                var text = $"📋 Задачи на сегодня:\n{taskList}";

                var scheduled = await _notificationService.ScheduleNotification(
                    user.UserId,
                    type,
                    text,
                    DateTime.UtcNow,
                    ct
                );

                if (scheduled)
                    Console.WriteLine($"[TodayBackgroundTask] Scheduled today digest for user {user.UserId} ({todayTasks.Count} tasks)");
            }
        }
    }
}