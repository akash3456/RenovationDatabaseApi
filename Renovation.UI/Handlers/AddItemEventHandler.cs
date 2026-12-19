using MediatR;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Services;

namespace Renovation.UI.Handlers
{
    public class AddItemEventHandler : INotificationHandler<ItemAddedEvent>
    {
        private readonly RenovationEventService _renovationEventService;
        public AddItemEventHandler(RenovationEventService renovationEventService)
        {
            _renovationEventService = renovationEventService;
        }
        public Task Handle(ItemAddedEvent notification, 
            CancellationToken cancellationToken)
        {
            _renovationEventService.Publish(notification);
            return Task.CompletedTask;
        }
    }
}
