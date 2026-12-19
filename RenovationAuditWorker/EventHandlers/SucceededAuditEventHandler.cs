using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationAuditWorker.Features;

namespace RenovationAuditWorker.EventHandlers
{
    public class SucceededAuditEventHandler(AuditEvent auditEvent) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.AuditEventSucceeded;
        public DateTime Created { get; set; }

        public async Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            await auditEvent.ExecuteAsync(@event, AuditEnum.Succeeded.ToString(), cancellationToken);
        }
    }
}
