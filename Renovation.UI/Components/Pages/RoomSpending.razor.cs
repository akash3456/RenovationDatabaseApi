using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using PortableCode.Models;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages
{
    public partial class RoomSpending : ComponentBase
    {
        private List<RoomSpendingSummary> Source;

        RoomType? selectedRoom { get; set; }

        [Inject] private HttpClient httpClient { get; set; }
        [Inject] private IConfiguration? _configuration { get; set; }

        private string baseUrl = string.Empty;

        protected override void OnInitialized()
        {
            Source ??= new List<RoomSpendingSummary>();

            baseUrl = _configuration?.GetSection("RenovationBo").Value
              ?? throw new ArgumentNullException();

            httpClient.BaseAddress = new Uri(baseUrl);
        }

        private async Task RoomChanged()
        {
            var getRoomSpendingSummary = await httpClient.GetAsync($"/api/renovation/rooms/{((int?)selectedRoom)}/spend-summary");
            var content = await getRoomSpendingSummary.Content.ReadFromJsonAsync<ResultDto>();
            if (content?.Keys != null && selectedRoom.HasValue)
            {
                Source = new List<RoomSpendingSummary>
                {
                    new RoomSpendingSummary
                    {
                        ItemTotal = double.Parse(content.Keys["ItemTotal"].ToString() ?? throw new NullReferenceException()),
                        PaidTotal = double.Parse(content.Keys["PaidTotal"].ToString() ?? throw new NullReferenceException()),
                        RoomType = selectedRoom.Value
                    }
                };
            }
        }
    }




}
