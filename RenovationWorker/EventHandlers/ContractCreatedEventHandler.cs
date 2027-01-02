using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationDatabaseApi.Models;
using RenovationWorker.Features.Contracts;
using RenovationWorker.Features.Items;
using RenovationWorker.Interfaces;
using RenovationWorker.Publishers;
using System.ComponentModel.DataAnnotations;

namespace RenovationWorker.EventHandlers
{
    public class ContractCreatedEventHandler(
        AddContractOperation operation,
        IAuditEventPublisher auditEventPublisher,
        ILogger<ContractCreatedEventHandler> logger) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.ContractCreated;
        public DateTime Created { get; set; } = DateTime.Now;

        private readonly List<string> requiredKeys = new()
        {
            "id",
            "description",
            "agreedContractPrice",
            "contractDate"
        };

        public async Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            Contract? contract = null;
            await auditEventPublisher.PublishAsync(new EventModel
            {
                DateStarted = DateTime.UtcNow,
                Name = EventNames.AuditEventStarted,
                Keys = new Dictionary<string, string>(),
                Id = @event.Id
            }, EventTopicNames.AuditEventStarted, cancellationToken);

            var invalidKeys = requiredKeys.Where(key => !@event.Keys.TryGetValue(key, out var value));
            try
            {
                if (invalidKeys.Any()) 
                {
                    throw new ValidationException($"Missing required keys or value:{string.Join(", ", invalidKeys)}");
                }

                //add to the contract table now. 
                contract = new Contract 
                {                 
                    ContractId = Guid.Parse(@event.Keys["id"]),
                    Description = @event.Keys["description"],
                    AgreedContractPrice = decimal.Parse(@event.Keys["agreedContractPrice"]),
                    ContractDate = DateTime.Parse(@event.Keys["contractDate"])
                };

                var makeRequest = await operation.ExecuteAsync(contract,cancellationToken);
                if (!makeRequest)
                {
                    throw new Exception("Failed to create contract.");
                }
                else
                {
                    @event.Keys["eventName"] = EventNames.ContractCreated;
                    await auditEventPublisher.PublishAsync(new EventModel
                    {
                        DateStarted = DateTime.UtcNow,
                        Name = EventNames.AuditEventSucceeded,
                        Keys = new Dictionary<string, string>(),
                        Id = @event.Id
                    }, EventTopicNames.AuditEventSucceeded, cancellationToken);
                    logger.LogInformation($"Contract created successfully with ID: {contract.ContractId}");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error processing event {@event.Id}: {ex.Message}");
                @event.Keys.Add("errorMessage", ex.Message);
                await auditEventPublisher.PublishAsync(new EventModel
                {
                    DateStarted = DateTime.UtcNow,
                    Id = @event.Id,
                    Name = EventNames.AuditEventFailed,
                    Keys = @event.Keys
                }, EventTopicNames.AuditEventFailed, cancellationToken);
            }
        }
    }
}
