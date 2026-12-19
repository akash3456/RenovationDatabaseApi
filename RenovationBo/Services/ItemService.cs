using Newtonsoft.Json;
using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemEventPublisher itemEventPublisher;
        private readonly HttpClient httpClient;
        public ItemService(IItemEventPublisher itemEventPublisher,
            HttpClient httpClient, IConfiguration configuration)
        {
            this.itemEventPublisher = itemEventPublisher;
            this.httpClient = httpClient;
            this.httpClient.BaseAddress = new Uri(configuration.GetSection("DatabaseApiUrl").Value ?? throw new NullReferenceException());
        }
        public async Task<bool> AddItemAsync(Item request, CancellationToken cancellationToken)
        {
            if (request.Width <= 0 || request.Height <= 0 || request.Quantity < 0 || request.Price < 0)
            {
                Console.WriteLine("Bad Request invalid inputs.");
                return false;
            }

            try
            {
                await itemEventPublisher.PublishAsync(
                    new EventModel()
                    {
                        Keys = new Dictionary<string, string>
                        {
                            { "id", request.Id.ToString() },
                            { "productName", request.ProductName },
                            { "width", request.Width.ToString() },
                            { "height", request.Height.ToString() },
                            { "quantity", request.Quantity.ToString() },
                            { "material", request.Material },
                            { "price", request.Price.ToString() },
                            { "supplierName", request.SupplierName },
                            { "unit", request.Unit },
                            { "roomType", request.RoomType?.ToString() ?? string.Empty }
                        }
                    }, cancellationToken);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"Error publishing item event: {ex.Message}");
                return false;
            }
            return true;
        }

        public async Task<ResultDto> GetPaymentSummary(string handlerName, CancellationToken token, int? roomId = null)
        {
            var response = await httpClient.GetAsync($"{this.httpClient.BaseAddress}payment-summary?handlerName={handlerName}&roomId={roomId}", token);
            response.EnsureSuccessStatusCode();
            var readContent = await response.Content.ReadFromJsonAsync<ResultDto>();
            return readContent ?? throw new BadHttpRequestException("Failed to get payment summaries");
        }

        public async Task<ResultDto> GetRoomSpendSummary(int roomType)
        {
            try
            {
                var response = await httpClient.GetAsync($"rooms/{roomType}/spend-summary");
                response.EnsureSuccessStatusCode();
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<ResultDto>(content);
                    return items ?? new ResultDto
                    {
                        IsSuccess = false,
                        Message = "No data returned."
                    };
                }
            }
            catch
            {
                throw;
            }
            return new ResultDto
            {
                IsSuccess = false,
                Message = "Failed to retrieve room spend summary."
            };
        }

        public Task<bool> RemoveItemAsync(Guid Id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateItemAsync(Item request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
