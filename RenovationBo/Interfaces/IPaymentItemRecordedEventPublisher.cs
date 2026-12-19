using PortableCode.Models;

namespace RenovationBo.Interfaces
{
    public interface IPaymentItemRecordedEventPublisher
    {
        Task PublishAsync(EventModel @event, CancellationToken cancellationToken);

        Task PublishLabourJobFullyPaidEventAsync(EventModel @event, CancellationToken cancellationToken);
    }
}
