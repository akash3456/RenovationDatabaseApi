using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PortableCode.Models;

namespace Renovation.Publisher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublisherController : ControllerBase
    {
        [HttpPost("publish")]
        public async Task<ActionResult> PostAsync([FromBody] EventModel @event)
        {
            Console.WriteLine(@event.Name);
            return Ok();
        }
    }
}
