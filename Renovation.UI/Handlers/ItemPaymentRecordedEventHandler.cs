using MediatR;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Services;
using System.Runtime.CompilerServices;

namespace Renovation.UI.Handlers
{
    public class ItemPaymentRecordedEventHandler : INotificationHandler<ItemPaymentRequestedEvent>
    {
        private readonly RenovationEventService _renovationEventService;

        public ItemPaymentRecordedEventHandler(RenovationEventService eventService)
        {
            _renovationEventService = eventService;
        }

        public Task Handle(ItemPaymentRequestedEvent notification, CancellationToken cancellationToken)
        {
            _renovationEventService.Publish(notification);
            return Task.CompletedTask;
        }
    }
}
