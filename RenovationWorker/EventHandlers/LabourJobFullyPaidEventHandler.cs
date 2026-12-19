using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationWorker.Features.Payments;
using RenovationWorker.Interfaces;

namespace RenovationWorker.EventHandlers
{
    public class LabourJobFullyPaidEventHandler(
        LabourPaymentRecordedOperation labourPaymentRecorded,
        IAuditEventPublisher eventPublisher) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.LabourJobFullyPaid;
        public DateTime Created { get; set; } = DateTime.UtcNow;

        private readonly List<string> requiredKeys =
        [
            "labourJobId"
        ];

        public async Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            await eventPublisher.PublishAsync(new EventModel
            {
                DateStarted = DateTime.UtcNow,
                Name = EventNames.AuditEventStarted,
                Keys = new Dictionary<string, string>(),
                Id = @event.Id
            }, EventTopicNames.AuditEventStarted, cancellationToken);

            var LabourJobId = Guid.Parse(@event.Keys["labourJobId"]);
            var invalidKeys = requiredKeys.Where(key => !@event.Keys.TryGetValue(key, out var value));

            try
            {
                if (invalidKeys.Any())
                {
                    throw new ArgumentException($"Missing required keys: {string.Join(", ", invalidKeys)}");
                }

                var performRequest = await labourPaymentRecorded.ExecuteAsync(new RenovationDatabaseApi.Models.LabourJob
                { Id = LabourJobId }, cancellationToken);

                if (performRequest)
                {
                    @event.Keys.Add("eventName", EventNames.LabourJobFullyPaid);
                    await eventPublisher.PublishAsync(new EventModel
                    {
                        DateStarted = DateTime.UtcNow,
                        Id = @event.Id,
                        Name = EventNames.AuditEventSucceeded,
                        Keys = @event.Keys
                    }, EventTopicNames.AuditEventSucceeded, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error handling event {EventName}: {ex.Message}");
                @event.Keys.Add("errorMessage", ex.Message);
                await eventPublisher.PublishAsync(new EventModel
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