using Newtonsoft.Json;
using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationWorker.Features.Items
{
    public sealed class AddItemOperation(HttpClient httpClient)
    {
        public async Task<bool> ExecuteAsync(Item item, CancellationToken cancellationToken = default) {

            //move json logic to here?
            var jsonContent = JsonConvert.SerializeObject(new CommandModel
            {
                Name = CommandName.AddItemCommandHandler,
                CreatedDate = DateTime.UtcNow,
                Keys = new Dictionary<string, string>
                {
                    {"id",item.Id.ToString() },
                    {"productName",item.ProductName },
                    {"supplierName",item.SupplierName },
                    {"material",item.Material }, 
                    {"width",item.Width.ToString() },
                    {"height",item.Height.ToString() },
                    {"quantity",item.Quantity.ToString() },
                    {"unit",item.Unit },
                    {"price", item.Price.ToString() },
                    {"stamped",item.Stamped.ToString() },
                    {"roomType",item.RoomType?.ToString() ?? string.Empty }
                }
            });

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
