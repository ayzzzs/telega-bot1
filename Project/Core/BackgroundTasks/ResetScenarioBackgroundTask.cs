using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using bbbbb.Project.TelegramBot.Scenarios;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace bbbbb.Project.BackgroundTasks
{
    public class ResetScenarioBackgroundTask : BackgroundTask
    {
        private readonly TimeSpan _resetScenarioTimeout;
        private readonly IScenarioContextRepository _scenarioRepository;
        private readonly ITelegramBotClient _bot;

        public ResetScenarioBackgroundTask(
            TimeSpan resetScenarioTimeout,
            IScenarioContextRepository scenarioRepository,
            ITelegramBotClient bot)
            : base(TimeSpan.FromHours(1), nameof(ResetScenarioBackgroundTask))
        {
            _resetScenarioTimeout = resetScenarioTimeout;
            _scenarioRepository = scenarioRepository;
            _bot = bot;
        }

        protected override async Task Execute(CancellationToken ct)
        {
            var contexts = await _scenarioRepository.GetContexts(ct);
            var now = DateTime.UtcNow;

            Console.WriteLine($"Checking {contexts.Count} active scenarios for timeout");

            foreach (var (userId, context) in contexts)
            {
                var age = now - context.CreatedAt;

                if (age > _resetScenarioTimeout)
                {
                    Console.WriteLine($"Resetting scenario for user {userId}. Age: {age}");

                    try
                    {
                        await _scenarioRepository.ResetContext(userId, ct);

                        var keyboard = new ReplyKeyboardMarkup(new[]
                        {
                            new[] { new KeyboardButton("/addtask"), new KeyboardButton("/show"), new KeyboardButton("/report") }
                        })
                        {
                            ResizeKeyboard = true
                        };

                        await _bot.SendMessage(
                            userId,
                            $"Сценарий отменен, так как не поступил ответ в течение {_resetScenarioTimeout}",
                            replyMarkup: keyboard,
                            cancellationToken: ct
                        );

                        Console.WriteLine($"Successfully reset scenario for user {userId}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to reset scenario for user {userId}: {ex.Message}");
                    }
                }
            }

            Console.WriteLine("Scenario timeout check completed");
        }
    }
}