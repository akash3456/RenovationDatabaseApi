using PortableCode.Interfaces;

namespace RenovationAuditWorker.Factories
{
    public class EventHandlerFactory : IEventHandlerFactory
    {
        private readonly IEnumerable<IEventHandler> eventHandlers;

        public EventHandlerFactory(IEnumerable<IEventHandler> eventHandlers)
        {
            this.eventHandlers = eventHandlers;
        }

        public IEventHandler GetEventHandler(string eventName)
        {
            var getEventHandler = eventHandlers.FirstOrDefault(c=>c.EventName == eventName);
            if (getEventHandler == null)
                throw new PortableCode.Exceptions.EventHandlerNotFoundException(eventName);
            return getEventHandler;
        }
    }
}
