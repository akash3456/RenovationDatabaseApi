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

        public Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            var LabourJobId = Guid.Parse(@event.Keys["labourJobId"]);

            var invalidKeys = requiredKeys.Where(key => !@event.Keys.TryGetValue(key, out var value));

            try
            {
                if (invalidKeys.Any())
                {
                    throw new ArgumentException($"Missing required keys: {string.Join(", ", invalidKeys)}");
                }
                return labourPaymentRecorded.ExecuteAsync(new RenovationDatabaseApi.Models.LabourJob 
                { Id = LabourJobId}, cancellationToken);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error handling event {EventName}: {ex.Message}");
                // Optionally, you can rethrow the exception or handle it as needed
                throw;
            }
        }
    }
}