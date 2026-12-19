using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Interfaces
{
    public interface IItemEventPublisher
    {
        Task PublishAsync(EventModel @event, CancellationToken cancellationToken);
    }
}
