using Newtonsoft.Json;
using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationAuditWorker.Features;

namespace RenovationAuditWorker.EventHandlers
{
    public class StartedAuditEventHandler(AuditEvent auditEvent) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.AuditEventStarted;
        public DateTime Created { get; set; }

        public async Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {           
            await auditEvent.ExecuteAsync(@event, AuditEnum.Started.ToString(), cancellationToken);
        }
    }
}
