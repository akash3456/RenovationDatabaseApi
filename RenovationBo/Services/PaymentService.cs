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
                        {"roomId", !string.IsNullOrEmpty(request.RoomId.ToString()) ? request.RoomId.ToString() : null },
                        {"amountPaid", request.AmountPaid.ToString() ?? string.Empty },
                        {"paymentDate", request.PaymentDate.ToString() ?? string.Empty },
                        {"paidToWhom", request.PaidToWhom },
                        {"description", request.Description },
                        {"paymentType", request.PaymentType},
                    { (request.ItemId,request.LabourJobId,request.ContractId) switch
                        {
                            (_,null,null) => "itemId",
                            (null,_,null) => "labourJobId",
                            (null,null,_) => "contractId"
                        },
                        (request.ItemId,request.LabourJobId,request.ContractId) switch
                        {
                            (_,null,null) => request.ItemId.Value.ToString(),
                            (null,_,null) => request.LabourJobId.Value.ToString(),
                            (null,null,_) => request.ContractId.Value.ToString(),
                        }}
                        //request.ItemId.HasValue ? request.ItemId.Value.ToString() : 
                        //request.LabourJobId.Value.ToString() }
                    }
            };

            if (createEventModel.Keys.TryGetValue("labourJobId", out var labourJobId))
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
