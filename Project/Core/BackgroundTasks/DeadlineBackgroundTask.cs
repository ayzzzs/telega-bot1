using System;
using System.Threading;
using System.Threading.Tasks;
using bbbbb.Project.Core.Repositories;
using bbbbb.Project.Core.Services;

namespace bbbbb.Project.BackgroundTasks
{
    public class DeadlineBackgroundTask : BackgroundTask
    {
        private readonly INotificationService _notificationService;
        private readonly IUserRepository _userRepository;
        private readonly IToDoRepository _toDoRepository;

        public DeadlineBackgroundTask(
            INotificationService notificationService,
            IUserRepository userRepository,
            IToDoRepository toDoRepository)
            : base(TimeSpan.FromHours(1), nameof(DeadlineBackgroundTask))
        {
            _notificationService = notificationService;
            _userRepository = userRepository;
            _toDoRepository = toDoRepository;
        }

        protected override async Task Execute(CancellationToken ct)
        {
            var users = await _userRepository.GetUsers(ct);

            Console.WriteLine($"[DeadlineBackgroundTask] Checking deadlines for {users.Count} users");

            foreach (var user in users)
            {
                var from = DateTime.UtcNow.AddDays(-1).Date;
                var to = DateTime.UtcNow.Date;

                var overdueTasks = await _toDoRepository.GetActiveWithDeadline(user.UserId, from, to, ct);

                foreach (var task in overdueTasks)
                {
                    var type = $"Deadline_{task.Id}";
                    var text = $"Ой! Вы пропустили дедлайн по задаче {task.Name}";

                    var scheduled = await _notificationService.ScheduleNotification(
                        user.UserId,
                        type,
                        text,
                        DateTime.UtcNow,
                        ct
                    );

                    if (scheduled)
                        Console.WriteLine($"[DeadlineBackgroundTask] Scheduled deadline notification for task '{task.Name}' (user {user.UserId})");
                }
            }
        }
    }
}