using PortableCode.Models;

namespace RenovationWorker.Features.Payments
{
    public class LabourJobExistsOperation(HttpClient oClient)
    {
        public async Task<bool> ExecuteAsync(Guid labourJobId, CancellationToken cancellationToken = default)
        {            
            var request = new HttpRequestMessage(HttpMethod.Get, $"labour-job-exists?labourJobId={labourJobId}");            
            var makeRequest = await oClient.SendAsync(request, cancellationToken);
            makeRequest.EnsureSuccessStatusCode();
            var responseContent = await makeRequest.Content.ReadFromJsonAsync<ResultDto>();
            return bool.TryParse(responseContent?.Keys?["LabourJobExists"], out bool exists) && exists;
        }
    }
}
