using Dapr.Client;
using PortableCode.Models;
using RenovationBo.Interfaces;

namespace RenovationBo.Publishers
{
    public class ContractCreatedEventPublisher(DaprClient oClient) : IContractCreatedEventPublisher
    {
        public async Task PublishEventAsync(EventModel @event, CancellationToken cancellationToken)
        {
            @event.Id = Guid.NewGuid();
            @event.Name = EventNames.ContractCreated;
            @event.DateStarted = DateTime.UtcNow;
            await oClient.PublishEventAsync("pubsub", EventTopicNames.ContractCreated, @event, cancellationToken);
        }
    }
}
