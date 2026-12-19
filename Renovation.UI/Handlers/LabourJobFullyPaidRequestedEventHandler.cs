using MediatR;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Services;

namespace Renovation.UI.Handlers
{
    public class LabourJobFullyPaidRequestedEventHandler : INotificationHandler<LabourJobFullyPaidRequestedEvent>
    {
        private readonly RenovationEventService _renovationEventService;

        public LabourJobFullyPaidRequestedEventHandler(RenovationEventService eventService)
        {
            _renovationEventService = eventService;
        }

        public Task Handle(LabourJobFullyPaidRequestedEvent notification, CancellationToken cancellationToken)
        {
            _renovationEventService.Publish(notification);
            return Task.CompletedTask;
        }
    }
}
