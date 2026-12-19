using Dapr;
using Microsoft.AspNetCore.Mvc;
using PortableCode.Models;

namespace Renovation.Subscriber.Controllers
{
    [ApiController]
    [Route("subscriber")]
    public class SubscribeController : ControllerBase
    {
        //this is a generic subscriber.
        public SubscribeController()
        {
            
        }

        [Topic("pubsub", EventTopicNames.ItemCreated)]
        [HttpPost("ItemCreated")]
        public async Task<IActionResult> HandleItemCreated([FromBody] EventModel eventModel)
        {

            Console.WriteLine($"Subscriber received: {eventModel.Name}");
            Console.WriteLine($"Time recorded Subscription: {eventModel.DateStarted}");
            return Ok();
        }
    }
}
