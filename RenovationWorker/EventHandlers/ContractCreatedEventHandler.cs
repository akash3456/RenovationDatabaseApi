using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationWorker.Features.Contracts;
using RenovationWorker.Features.Items;
using RenovationWorker.Interfaces;
using RenovationWorker.Publishers;

namespace RenovationWorker.EventHandlers
{
    public class ContractCreatedEventHandler(
        AddContractOperation operation,
        IAuditEventPublisher auditEventPublisher,
        ItemPaymentRecordedOperation paymentRecorded) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.ContractCreated;
        public DateTime Created { get; set; } = DateTime.Now;

        public Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
