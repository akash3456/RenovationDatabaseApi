using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortableCode.Exceptions
{
    public class EventHandlerNotFoundException : Exception
    {
        public EventHandlerNotFoundException(string eventName) : base($"Event handler not found for event: {eventName}") { }
    }
}
