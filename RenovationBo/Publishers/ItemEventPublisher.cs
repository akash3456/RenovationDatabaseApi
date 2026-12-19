using Dapr.Client;
using Newtonsoft.Json;
using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Publishers
{
    public class ItemEventPublisher : IItemEventPublisher
    {
        private readonly DaprClient client;
        public ItemEventPublisher(DaprClient client)
        {
            this.client = client;
        }
        public async Task PublishAsync(EventModel @event, CancellationToken cancellationToken)
        {
            @event.Name = EventNames.ItemAdded;
            @event.DateStarted = DateTime.UtcNow;
            @event.Id = Guid.NewGuid();
            //can use httpclient invoke here as alternative. rathern than use an obsolete method. 
            //await client.InvokeMethodAsync(HttpMethod.Post,"publisher","api/Publisher/publish",@event, cancellationToken);
            await client.PublishEventAsync("pubsub",EventTopicNames.ItemCreated, @event, cancellationToken);
        }
    }
}
