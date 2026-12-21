using Newtonsoft.Json;
using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Services
{
    public class PaymentService(
        IPaymentItemRecordedEventPublisher eventPublisher, 
        HttpClient oClient) : IPaymentService
    {
        public async Task<bool> AddPaymentInfo(Payment request, CancellationToken cancellationToken)
        {
            var createEventModel = new EventModel
            {
                Keys = new Dictionary<string, string>
                    {
                        {"id", Guid.NewGuid().ToString() },
                        {"roomId", request.RoomId.ToString() },
                        {"amountPaid", request.AmountPaid.ToString() ?? string.Empty },
                        {"paymentDate", request.PaymentDate.ToString() ?? string.Empty },
                        {"paidToWhom", request.PaidToWhom },
                        {"description", request.Description },
                        {"paymentType", request.PaymentType},
                        { request.ItemId == null ? "labourJobId" : "itemId", request.ItemId.HasValue ? request.ItemId.Value.ToString() : request.LabourJobId.Value.ToString() }
                    }
            };

            if(createEventModel.Keys.TryGetValue("labourJobId", out var labourJobId))
            {
                if (request.AgreedCost.HasValue)
                {
                    createEventModel.Keys.Add("agreedCost", request.AgreedCost.Value.ToString());
                }
            }

            bool succeeded = false;
            try
            {
                await eventPublisher.PublishAsync(createEventModel, cancellationToken);
                succeeded = true;
            }
            catch
            {
                throw;
            }
            return succeeded;
        }

        public async Task<ResultDto> GetPaymentHistory(string labourJobId, CancellationToken cancellationToken)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"payment-history?labourJobId={labourJobId}");
            var makeRequest = await oClient.SendAsync(requestMessage, cancellationToken);
            makeRequest.EnsureSuccessStatusCode();
            var responseContent = await makeRequest.Content.ReadFromJsonAsync<ResultDto>();
            return responseContent ?? new ResultDto();
        }

        public async Task<bool> MarkLabourPaymentFullyPaid(string labourJobId, CancellationToken cancellationToken)
        {
            var createEventModel = new EventModel
            {
                Keys = new Dictionary<string, string>
                    {
                        {"labourJobId", labourJobId }
                    }
            };
            bool succeeded = false;
            try
            {
                await eventPublisher.PublishLabourJobFullyPaidEventAsync(createEventModel, cancellationToken);
                succeeded = true;
            }
            catch
            {
                throw;
            }
            return succeeded;
        }
    }
}
