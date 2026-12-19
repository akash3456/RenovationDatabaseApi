using PortableCode.Models;

namespace PortableCode.Interfaces
{
    public interface IEventHandler
    {
        string EventName { get; set; }

        DateTime Created { get; set; }

        Task HandleAsync(EventModel @event, CancellationToken cancellationToken);

    }
}
