using Microsoft.AspNetCore.Components;
using PortableCode.Models;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages
{
    public partial class PaymentHistory : ComponentBase
    {
        [Parameter]
        public string LabourJobId { get; set; }

        [Parameter]
        public Func<string> LabourId { get; set; }

        [Inject] public HttpClient oClient { get; set; }

        [Inject] public IConfiguration _config { get; set; }

        private string baseUrl = string.Empty;

        public List<Models.PaymentHistory> Source = [];

        private bool isLoading;

        protected override void OnInitialized()
        {
            baseUrl = _config.GetSection("RenovationBo").Value ?? throw new NullReferenceException();
            oClient.BaseAddress = new Uri(baseUrl);
        }

        protected override async Task OnParametersSetAsync()
        {
            if (!string.IsNullOrWhiteSpace(LabourJobId))
            {
                await GetSourceAsync();
            }
        }

        private async Task GetSourceAsync()
        {
            try
            {
                isLoading = true;
                var makeRequest = await oClient.GetAsync($"api/renovation/get-payment-history?labourJobId={LabourJobId}");
                makeRequest.EnsureSuccessStatusCode();
                var readContent = await makeRequest.Content.ReadFromJsonAsync<ResultDto>();
                if (readContent?.resultSet?.Count > 0)
                {
                    Source = [.. readContent.resultSet.Values.Select(c => new Models.PaymentHistory
                {
                    Description = c.Keys["description"],
                    RoomType = Enum.Parse<RoomType>(c.Keys["roomType"]),
                    FullyPaid = bool.Parse(c.Keys["fullyPaid"]),
                    CreatedAt = DateTime.Parse(c.Keys["createdAt"]),
                    PaymentType = Enum.Parse<PaymentType>(c.Keys["paymentType"]),
                    PaidToWhom = c.Keys["paidToWhom"],
                    AmountPaid = double.Parse(c.Keys["amountPaid"]),
                    PaymentDate = DateTime.Parse(c.Keys["paymentDate"]),
                    PaymentId = c.Keys["paymentId"],
                    ItemId = c.Keys.TryGetValue("itemId", out var itemId) ? itemId : null,
                    LabourJobId = c.Keys.TryGetValue("labourJobId", out var result) ? result : null,
                })];
                }
            }
            finally
            {  
                isLoading = false;
            }
        }
    }
}
