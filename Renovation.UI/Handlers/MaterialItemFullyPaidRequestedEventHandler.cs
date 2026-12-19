using MediatR;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Services;

namespace Renovation.UI.Handlers
{
    public class MaterialItemFullyPaidRequestedEventHandler : INotificationHandler<MaterialItemFullyPaidRequestedEvent>
    {
        private readonly RenovationEventService _renovationEventService;

        public MaterialItemFullyPaidRequestedEventHandler(RenovationEventService EventService)
        {
            _renovationEventService = EventService;
        }

        public Task Handle(MaterialItemFullyPaidRequestedEvent notification, CancellationToken cancellationToken)
        {
            _renovationEventService.Publish(notification);
            return Task.CompletedTask;
        }
    }
}
