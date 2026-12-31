using Dapr;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PortableCode.Interfaces;
using PortableCode.Models;

namespace RenovationWorker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IEventHandlerFactory _eventHandlerFactory;
        public EventController(IEventHandlerFactory eventHandlerFactory)
        {
            _eventHandlerFactory = eventHandlerFactory;
        }


        [Topic("pubsub", EventTopicNames.ItemCreated)]
        [Topic("pubsub", EventTopicNames.ItemUpdated)]
        [Topic("pubsub", EventTopicNames.ItemPaymentRecorded)]
        [Topic("pubsub", EventTopicNames.LabourJobFullyPaid)]
        [Topic("pubsub",EventTopicNames.ContractCreated)]
        [HttpPost("/events")]
        public async Task<IActionResult> Post([FromBody] EventModel @eventData, CancellationToken cancellationToken)
        {
            Console.WriteLine(JsonConvert.SerializeObject(eventData));
            var getEventHandler = _eventHandlerFactory.GetEventHandler(@eventData.Name);
            if (getEventHandler == null)
            {
                return NotFound();
            }
            else
            {
                try
                {
                    await getEventHandler.HandleAsync(@eventData, cancellationToken);
                }
                catch (Exception)
                {
                    return BadRequest($"Failure to subscribe to event {eventData.Name}");
                }
            }
            return Ok();
        }
    }
}
