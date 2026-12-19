using PortableCode.Interfaces;

namespace RenovationBo.Factories
{
    public class EventHandlerFactory : IEventHandlerFactory
    {
        private readonly IEnumerable<IEventHandler> _eventHandlers;

        public EventHandlerFactory(IEnumerable<IEventHandler> eventHandlers)
        {
            _eventHandlers = eventHandlers;
        }

        public IEventHandler GetEventHandler(string eventName)
        {
            throw new NotImplementedException();
        }
    }
}
