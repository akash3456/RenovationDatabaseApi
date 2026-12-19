using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationWorker.Interfaces
{
    public interface IAuditEventPublisher
    {
        Task PublishAsync(EventModel @event,string sTopicName, CancellationToken cancellationToken);
    }
}
