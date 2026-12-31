using Newtonsoft.Json;
using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationWorker.Features.Items
{
    public sealed class ItemPaymentRecordedOperation(HttpClient httpClient)
    {
        public async Task<bool> ExecuteAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            var commandModel = new CommandModel
            {
                Name = CommandName.ItemPaymentRecordedCommandHandler,
                CreatedDate = DateTime.UtcNow,
                Keys = new Dictionary<string, string>
                {
                    {"id",payment.Id.ToString() },
                    { (payment.LabourJobId,payment.ItemId, payment.ContractId) switch{

                        (_,null,null) => "labourJobId",
                        (null,_,null) => "itemId",
                        (null,null,_) => "contractId"
                    }, (payment.LabourJobId,payment.ItemId, payment.ContractId) switch{

                        (_,null,null) => payment.LabourJobId.Value.ToString(),
                        (null,_,null) => payment.ItemId.Value.ToString(),
                        (null,null,_) => payment.ContractId.Value.ToString(),
                    } },
                    {"roomId",payment.RoomId?.ToString() },
                    {"amountPaid",payment.AmountPaid.ToString() },
                    {"paymentDate", payment.PaymentDate.ToString() },
                    {"paidToWhom", payment.PaidToWhom },
                    {"description", payment.Description },
                    {"paymentType", payment.PaymentType },
                }
            };

            var jsonContent = JsonConvert.SerializeObject(commandModel);
            var request = new HttpRequestMessage(HttpMethod.Post, "")
            {
                Content = new StringContent(jsonContent, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"))
            };
            var makeRequest = await httpClient.SendAsync(request, cancellationToken);
            makeRequest.EnsureSuccessStatusCode();
            return makeRequest.IsSuccessStatusCode;
        }


    }
}
