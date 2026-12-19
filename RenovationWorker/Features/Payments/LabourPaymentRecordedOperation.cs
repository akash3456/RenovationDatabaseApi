using Newtonsoft.Json;
using PortableCode.Models;
using RenovationDatabaseApi.Models;
namespace RenovationWorker.Features.Payments
{
    public sealed class LabourPaymentRecordedOperation(HttpClient httpClient)
    {
        public List<string> auditMessages = new List<string>();

        public async Task<bool> ExecuteAsync(LabourJob labourJob, CancellationToken cancellationToken = default)
        {
            var jsonContent = JsonConvert.SerializeObject(new CommandModel
            {
                Name = CommandName.UpdateLabourPaymentRecordedCommandHandler,
                CreatedDate = DateTime.UtcNow,
                Keys = new Dictionary<string, string>
                {
                    {"id",labourJob.Id.ToString() }
                }
            });

            var request = new HttpRequestMessage(HttpMethod.Put, "update-labour-payment");
            request.Content = new StringContent(jsonContent, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
            var makeRequest = await httpClient.SendAsync(request, cancellationToken);
            makeRequest.EnsureSuccessStatusCode();
            var messages = await makeRequest.Content.ReadFromJsonAsync<List<string>>(cancellationToken);
            auditMessages = messages ?? new List<string>();
            return makeRequest.IsSuccessStatusCode; 
        }

        public async Task<bool> ExecuteAsync(LabourJob labourJob, string CommandName, CancellationToken token = default) 
        {            
            var jsonContent = JsonConvert.SerializeObject(new CommandModel
            {
                Name = CommandName,
                CreatedDate = DateTime.UtcNow,
                Keys = new Dictionary<string, string>
                {
                    {"id",labourJob.Id.ToString()   },
                    {"description",labourJob.Description },
                    {"roomId",labourJob.RoomId.ToString() },
                    {"fullyPaid",labourJob.FullyPaid.ToString() },
                    {"createdAt", labourJob.CreatedAt.ToString("o") },
                    {"agreedCost",labourJob.AgreedCost.Value.ToString()}
                }
            });

            var request = new HttpRequestMessage(HttpMethod.Post, "");
            request.Content = new StringContent(jsonContent, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
            var makeRequest = await httpClient.SendAsync(request, token);
            var response = makeRequest.EnsureSuccessStatusCode();
            return makeRequest.IsSuccessStatusCode;
        }

    }
}
