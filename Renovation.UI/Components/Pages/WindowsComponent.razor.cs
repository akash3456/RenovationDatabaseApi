using MediatR;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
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

        private readonly List<ContractModel>? Contracts;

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
            var readResponse = await CreateResponse.Content.ReadFromJsonAsync<ResultDto>() ?? throw new NullReferenceException();            
            Source = readResponse.resultSet.Values.Select(c=> new WindowListViewModel
            {
                 ContractId = Guid.Parse(c.Keys["id"]),
                 Description = c.Keys["description"],
                 AgreedContractPrice = decimal.Parse(c.Keys["agreedContractPrice"]),
                 ContractDate = DateTime.Parse(c.Keys["contractDate"])
            }).ToList();
        }

        public Func<WindowListViewModel,decimal> AgreedContractPrice { get; set; }

        [Inject] HttpClient oClient { get; set; } 

        [Inject] public required IMediator _eventPublisher { get; set; }

        public List<WindowListViewModel> Source = new List<WindowListViewModel> 
        {         
            new WindowListViewModel
            {
                 AgreedContractPrice = 9987.88M,
                 ContractDate = new DateTime(2024,10,15),
                 Description = "Windows Doors Contract excluding 2 bedrooms.",
                 InterestRate = 23.8,
                 ContractId = Guid.NewGuid(),                 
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

        private async Task HandleSubmit()
        {
            //need to create a dropdown with all the ContractId to ensure the select one gets assigned.
            if (!string.IsNullOrEmpty(Item.Description) && Item.AmountPaid != Decimal.Zero)
            {
                if (SelectedContract != null)
                {
                    //pass in the correct contract ID to join up the payment.
                    switch (SelectedContract)
                    {
                        case ContractType.WindowsAndDoors:
                            Item.ContractId = Guid.Parse("12baba20-6148-424a-aa80-7fc38fb4bd95");
                            break;
                        case ContractType.WindowsOnly:
                            Item.ContractId = Guid.Parse("27345AFB-2104-45CC-BDD1-B49B77EEEFE0");
                            break;
                    }

                    Item.RoomType = null;
                    Item.PaymentType = PaymentType.Contract.ToString("G");
                    Item.PaidToWhom = SelectedContract.Value.ToString();
                }

                var jsonContent = JsonConvert.SerializeObject(Item);

                var prepareRequest = new HttpRequestMessage();
                var httpContent = new StringContent(jsonContent, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
                prepareRequest.RequestUri = new Uri($"{baseUrl}api/renovation/add-payment");
                prepareRequest.Content = httpContent;
                prepareRequest.Method = HttpMethod.Post;

                var executeRequest = await oClient.SendAsync(prepareRequest, new CancellationTokenSource().Token);
                executeRequest.EnsureSuccessStatusCode();

                showPaymentModal = false;
                StateHasChanged();
            }
            else
            {
                //its a contract addition.do this later.
                if (Contract.ContractDate != null && Contract.AgreedContractPrice != Decimal.Zero
                   && Contract.Description != string.Empty)
                {
                    //need to test now.
                    var serializeContract = JsonConvert.SerializeObject(Contract);
                    var content = new StringContent(serializeContract, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
                    var response = await oClient.PostAsync($"{baseUrl}api/renovation/add-contract", content);
                    response.EnsureSuccessStatusCode();
                    
                    showAddContract = false;
                    StateHasChanged();
                }
            }
        }

        private List<ContractModel> GetContracts()
        {
            //return null for now. 
            //logic to bring back all contracts load them into memory so i can check against the correct one.
            return null;
        }
    }
}
