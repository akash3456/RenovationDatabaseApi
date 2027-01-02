using Newtonsoft.Json;
using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationWorker.Features.Contracts
{
    public sealed class AddContractOperation(HttpClient httpClient)
    {
        public async Task<bool> ExecuteAsync(Contract oContract, CancellationToken token = default) {

            var commandModel = new CommandModel 
            {             
                 CreatedDate = DateTime.UtcNow,
                 Name = CommandName.AddContractCommandHandler,
                 Keys = new Dictionary<string, string>
                 {
                     { "id", oContract.ContractId.ToString() },
                     { "description", oContract.Description },
                     { "agreedContractPrice", oContract.AgreedContractPrice.ToString() },
                     { "contractDate", oContract.ContractDate.ToString() }
                 }  
            };
            var jsonBody = JsonConvert.SerializeObject(commandModel);
            Console.WriteLine(jsonBody);
            var requestBody = new HttpRequestMessage(HttpMethod.Post,"");
            requestBody.Content = new StringContent(jsonBody,new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
            var executeRequest = await httpClient.SendAsync(requestBody, token);
            executeRequest.EnsureSuccessStatusCode();
            return executeRequest.StatusCode == System.Net.HttpStatusCode.OK ? true : false;
        }

    }
}
