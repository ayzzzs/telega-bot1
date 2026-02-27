using System.Threading;
using System.Threading.Tasks;

namespace bbbbb.Project.BackgroundTasks
{
    public interface IBackgroundTask
    {
        Task Start(CancellationToken ct);
    }
}