using Newtonsoft.Json;
using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationDatabaseApi.Models;
using RenovationWorker.Features.Items;
using RenovationWorker.Features.Payments;
using RenovationWorker.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace RenovationWorker.EventHandlers
{
    public class ItemPaymentRecordedEventHandler(
        ItemPaymentRecordedOperation recordedOperation,
        LabourPaymentRecordedOperation labourPaymentRecorded,
        LabourJobExistsOperation jobExistsOperation,
        IAuditEventPublisher auditEventPublisher,
        ILogger<ItemPaymentRecordedEventHandler> _logger) : IEventHandler
    {
        public string EventName { get; set; } = EventNames.ItemPaymentRecorded;
        public DateTime Created { get; set; }

        private readonly List<string> requiredKeys =
        [
            "id",
            "amountPaid",
            "paymentDate",
            "paidToWhom",
            "paymentType"
        ];

        public async Task HandleAsync(EventModel @event, CancellationToken cancellationToken)
        {
            Payment? paymentToBeRecorded = null;
            //await auditEventPublisher.PublishAsync(new EventModel
            //{
            //    DateStarted = DateTime.UtcNow,
            //    Name = EventNames.AuditEventStarted,
            //    Keys = new Dictionary<string, string>(),
            //    Id = @event.Id
            //}, EventTopicNames.AuditEventStarted, cancellationToken);

            var invalidKeys = requiredKeys.Where(key => !@event.Keys.TryGetValue(key, out var value));
            try
            {
                if (invalidKeys.Any())
                {
                    throw new ValidationException($"Missing required keys or value:{string.Join(", ", invalidKeys)}");
                }

                //need to add lines in the labour jobs table. 
                if (@event.Keys.ContainsKey("labourJobId"))
                {
                    var checkForLabourJobExistence = await jobExistsOperation.ExecuteAsync(Guid.Parse(@event.Keys["labourJobId"]), cancellationToken);
                    if (!checkForLabourJobExistence)
                    {
                        var addLabourPayment = labourPaymentRecorded.ExecuteAsync(new LabourJob
                        {
                            Id = Guid.Parse(@event.Keys["labourJobId"]),
                            RoomId = int.Parse(@event.Keys["roomId"]),
                            CreatedAt = DateTime.Parse(@event.Keys["paymentDate"]),
                            Description = @event.Keys["description"],
                            AgreedCost = double.Parse(@event.Keys["agreedCost"])
                        }, CommandName.AddLabourPaymentRecordedCommandHandler, cancellationToken);

                        if (!addLabourPayment.Result)
                        {
                            throw new Exception("Failed to Insert Labour Job into database");
                        }

                        @event.Keys.Add("eventName", EventNames.LabourPaymentRecorded);
                        await auditEventPublisher.PublishAsync(new EventModel
                        {
                            DateStarted = DateTime.UtcNow,
                            Id = @event.Id,
                            Name = EventNames.AuditEventSucceeded,
                            Keys = @event.Keys
                        },
                            EventTopicNames.AuditEventSucceeded, cancellationToken);
                    }
                }

                paymentToBeRecorded = new Payment
                {
                    Id = Guid.Parse(@event.Keys["id"]),
                    RoomId = @event.Keys.TryGetValue("roomId", out var value) && int.TryParse(@event.Keys["roomId"], out var number) ? number : null,
                    AmountPaid = double.Parse(@event.Keys["amountPaid"]),
                    PaymentDate = DateTime.Parse(@event.Keys["paymentDate"]),
                    PaidToWhom = @event.Keys["paidToWhom"],
                    PaymentType = @event.Keys["paymentType"],
                    Description = @event.Keys["description"],
                    ContractId = @event.Keys.ContainsKey("contractId") ? Guid.Parse(@event.Keys["contractId"]) : null,
                    ItemId = @event.Keys.ContainsKey("itemId") ? Guid.Parse(@event.Keys["itemId"]) : null,
                    LabourJobId = @event.Keys.ContainsKey("labourJobId") ? Guid.Parse(@event.Keys["labourJobId"]) : null
                };

                var makeDbRequest = await recordedOperation.ExecuteAsync(paymentToBeRecorded, cancellationToken);
                if (!makeDbRequest)
                {
                    throw new Exception("Failed to Insert Payment into database");
                }
                else
                {
                    @event.Keys["eventName"] = "PaymentPersisted";
                    await auditEventPublisher.PublishAsync(new EventModel
                    {
                        DateStarted = DateTime.UtcNow,
                        Id = @event.Id,
                        Name = EventNames.AuditEventSucceeded,
                        Keys = @event.Keys
                    },
                        EventTopicNames.AuditEventSucceeded, cancellationToken);
                    _logger.LogInformation($"Payment Recorded Successfully {@event.Id}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing event {@event.Id}: {ex.Message}");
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
