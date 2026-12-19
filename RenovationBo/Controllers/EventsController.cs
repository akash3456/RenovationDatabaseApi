using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PortableCode.Interfaces;
using PortableCode.Models;

namespace RenovationBo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventHandlerFactory _eventHandlerFactory;
        public EventsController(IEventHandlerFactory eventHandlerFactory) => _eventHandlerFactory = eventHandlerFactory;

        //add any topics that can be supported here. 
        [HttpPost]
        public IActionResult Post([FromBody] EventModel @event)
        {
            //handle the event via Subscription. 
            return Ok();
        }

    }
}
