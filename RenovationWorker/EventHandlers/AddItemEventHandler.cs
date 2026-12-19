using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationDatabaseApi.Models;
using RenovationWorker.Features.Items;
using RenovationWorker.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace RenovationWorker.EventHandlers
{
    public class AddItemEventHandler(AddItemOperation addItem,
        ILogger<AddItemEventHandler> logger, IAuditEventPublisher auditEvent) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.ItemAdded;
        public DateTime Created { get; set; }
        private readonly ILogger<AddItemEventHandler> _logger = logger;
        private readonly AddItemOperation _addItem = addItem;

        private readonly IAuditEventPublisher _auditEventPublisher = auditEvent;

        private readonly string[] requiredKeys = [ "id",
            "productName", "height", "width",
            "material", "price", "quantity",
            "supplierName", "unit" ];

        public async Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            Item? parsedItem = null;
            try
            {
                await _auditEventPublisher.PublishAsync(new EventModel
                {
                    Id = @event.Id,
                    Name = EventNames.AuditEventStarted,
                    DateStarted = DateTime.Now
                }, EventTopicNames.AuditEventStarted, cancellationToken);

                var invalidKeys = requiredKeys.Where(
                        key => !@event.Keys.TryGetValue(key, out var value) ||
                        string.IsNullOrWhiteSpace(value)).ToArray();

                if (invalidKeys.Length > 0)
                {
                    throw new ValidationException($"Missing or invalid keys: {string.Join(", ", invalidKeys)}");
                }

                parsedItem = new Item
                {
                    Id = Guid.Parse(@event.Keys["id"]),
                    ProductName = @event.Keys["productName"],
                    Height = int.Parse(@event.Keys["height"]),
                    Width = int.Parse(@event.Keys["width"]),
                    Material = @event.Keys["material"],
                    Price = double.Parse(@event.Keys["price"]),
                    Quantity = int.Parse(@event.Keys["quantity"]),
                    SupplierName = @event.Keys["supplierName"],
                    Unit = @event.Keys["unit"],
                    RoomType = int.Parse(@event.Keys["roomType"]),
                    Stamped = DateTime.Now
                };
            }
            catch (KeyNotFoundException ex)
            {
                string message = $"Key not found: {ex.Message}";
                _logger.LogError(message: message);
                throw;
            }
            catch (FormatException ex)
            {
                _logger.LogError($"Format error: {ex.Message}");
                throw;
            }

            try
            {
                bool response = await _addItem.ExecuteAsync(parsedItem ?? throw new ArgumentNullException("parsedItem is null"),
                    cancellationToken);

                if (!response)
                {
                    throw new Exception("Failed to Insert Item into database");
                }
                else
                {
                    @event.Keys["eventName"] = EventNames.ItemAdded;
                    await _auditEventPublisher.PublishAsync(new EventModel
                    {
                        Id = @event.Id,
                        Name = EventNames.AuditEventSucceeded,
                        DateStarted = DateTime.Now,
                        Keys = @event.Keys
                    }, EventTopicNames.AuditEventSucceeded, cancellationToken);

                    Console.WriteLine($"Item Registered Successfully {@event.Id}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding item: {ex.Message}");
                @event.Keys["errorMessage"] = ex.Message;
                await _auditEventPublisher.PublishAsync(new EventModel
                {
                    Id = @event.Id,
                    Name = EventNames.AuditEventFailed,
                    DateStarted = DateTime.Now,
                    Keys = @event.Keys
                }, EventTopicNames.AuditEventFailed, cancellationToken);
            }
        }
    }
}
