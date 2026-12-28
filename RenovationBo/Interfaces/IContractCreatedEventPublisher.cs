using PortableCode.Models;

namespace RenovationBo.Interfaces
{
    public interface IContractCreatedEventPublisher
    {
        Task PublishEventAsync(EventModel @event, CancellationToken cancellationToken);
    }
}
