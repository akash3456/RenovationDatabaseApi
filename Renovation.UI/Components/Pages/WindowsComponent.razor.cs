using MediatR;
using Microsoft.AspNetCore.Components;
using PortableCode.Models;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;
using Renovation.UI.Services;

namespace Renovation.UI.Components.Pages
{
    public partial class WindowsComponent : ComponentBase
    {
        public WindowListViewModel Item { get; set; } = new();

        public ContractModel Contract { get; set; } = new();

        public ContractType? SelectedContract;

        private string baseUrl = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            baseUrl = _config.GetSection("RenovationBo").Value ?? throw new NullReferenceException();
            oClient.BaseAddress = new Uri(baseUrl);
            eventService.ContractCreated += EventService_ContractCreated;
            await LoadDataSourceAsync();
        }

        private void EventService_ContractCreated(ContractCreatedRequestedEvent? obj)
        {
            throw new NotImplementedException();
        }

        [Inject] public IConfiguration _config { get; set; }

        [Inject] public RenovationEventService eventService { get; set; }

        private bool showPaymentModal = false;

        private bool showAddContract = false;

        private async Task LoadDataSourceAsync()
        {
            var CreateResponse = await oClient.GetAsync("api/renovation/get-contract-summaries");
            CreateResponse.EnsureSuccessStatusCode();
            var readResponse = await CreateResponse.Content.ReadFromJsonAsync<ResultDto>();            
            Source = readResponse.resultSet.Values.Select(c=> new WindowListViewModel
            {
                 Id = Guid.Parse(c.Keys["id"]),
                 Description = c.Keys["description"],
                 AgreedContractPrice = decimal.Parse(c.Keys["agreedContractPrice"]),
                 ContractDate = DateTime.Parse(c.Keys["contractDate"]),
                 paymentDate = DateTime.Parse(c.Keys["paymentDate"]),
                 PaymentId = Guid.Parse(c.Keys["paymentId"]),
                 RoomType = (RoomType)Enum.Parse(typeof(RoomType), c.Keys["roomId"]),
                 AmountPaid = decimal.Parse(c.Keys["balancePaid"])
            }).ToList();
        }

        public Func<WindowListViewModel,decimal> AgreedContractPrice { get; set; }

        [Inject] HttpClient oClient { get; set; } 

        [Inject] public required IMediator _eventPublisher { get; set; }

        public List<WindowListViewModel> Source = new List<WindowListViewModel> { 
        
            new WindowListViewModel
            {
                 AgreedContractPrice = 9987.88M,
                 ContractDate = new DateTime(2024,10,15),
                 Description = "Windows Doors Contract excluding 2 bedrooms.",
                 InterestRate = 23.8, 
                 Id = Guid.NewGuid(),                 
            }
        };

        private async Task AddPayment()
        {
            if (showPaymentModal) return;

            showPaymentModal = true;

            await InvokeAsync(StateHasChanged);
        }

        private async Task AddContract()
        {
            if (showAddContract) return;

            showAddContract = true;

            await InvokeAsync(StateHasChanged);
        }

        private void HandleSubmit()
        {
            //assign to the correct contract and ID and insert it as a payment.
            //have the one method to handle both bits of data. 

            
        }
    }
}
