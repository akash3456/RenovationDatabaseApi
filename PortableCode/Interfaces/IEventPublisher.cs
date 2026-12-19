using PortableCode.Models;

namespace PortableCode.Interfaces
{
    public interface IEventPublisher
    {
        Task PublishAsync(EventModel @event);
    }
}
