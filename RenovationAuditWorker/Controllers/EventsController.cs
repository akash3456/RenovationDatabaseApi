using Dapr;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PortableCode.Interfaces;
using PortableCode.Models;

namespace RenovationAuditWorker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventHandlerFactory _eventHandlerFactory;
        public EventsController(IEventHandlerFactory eventHandlerFactory)
        {
            this._eventHandlerFactory = eventHandlerFactory;
        }

        [Topic("pubsub", EventTopicNames.AuditEventFailed)]
        [Topic("pubsub", EventTopicNames.AuditEventStarted)]
        [Topic("pubsub", EventTopicNames.AuditEventSucceeded)]
        [HttpPost("/events")]
        public async Task<ActionResult> PostAsync([FromBody] EventModel @event, 
            CancellationToken cancellationToken)
        {
            var handler = _eventHandlerFactory.GetEventHandler(@event.Name);
            if (handler == null)
            {
                return BadRequest($"No handler found for event: {@event.Name}");
            }
            await handler.HandleAsync(@event, cancellationToken);
            return Accepted();
        }
    }
}
