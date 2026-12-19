using PortableCode.Exceptions;
using PortableCode.Interfaces;

namespace RenovationWorker.Factories
{
    public class EventHandlerFactory : IEventHandlerFactory
    {
        private readonly IEnumerable<IEventHandler> _handlers;

        public EventHandlerFactory(IEnumerable<IEventHandler> handlers)
        {
            _handlers = handlers; 
        }
        public IEventHandler GetEventHandler(string eventName)
        {
            var getHandler = _handlers.Where(c=>c.EventName == eventName).FirstOrDefault();
            return getHandler == null ? throw new EventHandlerNotFoundException($"Event not found..{eventName}") : getHandler;
        }
    }
}
