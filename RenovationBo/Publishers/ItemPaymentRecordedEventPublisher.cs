using Dapr.Client;
using Newtonsoft.Json;
using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Publishers
{
    public class ItemPaymentRecordedEventPublisher : IPaymentItemRecordedEventPublisher
    {
        private readonly DaprClient daprClient;

        public ItemPaymentRecordedEventPublisher(DaprClient Client)
        {
            this.daprClient = Client;           
        }

        public async Task PublishAsync(EventModel @event,CancellationToken cancellationToken)
        {
            @event.Id = Guid.NewGuid();
            @event.DateStarted = DateTime.Now;
            @event.Name = EventNames.ItemPaymentRecorded;
            await daprClient.PublishEventAsync("pubsub",EventTopicNames.ItemPaymentRecorded,@event, cancellationToken);
        }

        public async Task PublishLabourJobFullyPaidEventAsync(EventModel @event, CancellationToken cancellationToken)
        {
            @event.Id = Guid.NewGuid();
            @event.DateStarted = DateTime.Now;
            @event.Name = EventNames.LabourJobFullyPaid;
            await daprClient.PublishEventAsync("pubsub", EventTopicNames.LabourJobFullyPaid, @event, cancellationToken);
        }
    }
}
