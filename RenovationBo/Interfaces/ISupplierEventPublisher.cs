using PortableCode.Models;

namespace RenovationBo.Interfaces
{
    public interface ISupplierEventPublisher
    {
        Task PublishEventAsync(EventModel @eventModel, RenovationDatabaseApi.Models.Supplier supplier, CancellationToken cancellation);

    }
}
