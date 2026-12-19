using Dapr.Client;
using Newtonsoft.Json;
using PortableCode.Models;
using RenovationWorker.Interfaces;
using System.Runtime.CompilerServices;

namespace RenovationWorker.Publishers
{
    public class AuditEventPublisher : IAuditEventPublisher
    {
        private readonly DaprClient _daprClient;

        private readonly ILogger<AuditEventPublisher> _logger;

        public AuditEventPublisher(DaprClient client, 
            ILogger<AuditEventPublisher> logger)
        {
            _daprClient = client;
            _logger = logger;
        }

        public async Task PublishAsync(EventModel @event, string sTopicName, CancellationToken cancellationToken)
        {
            await _daprClient.PublishEventAsync("pubsub",sTopicName, @event, cancellationToken);
        }
    }
}
