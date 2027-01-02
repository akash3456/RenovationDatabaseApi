using MediatR;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using PortableCode.Models;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;
using Renovation.UI.Components.Pages.Specifications;
using Renovation.UI.Controls.Datagrid.EventArgs;
using System.Net.Http.Headers;

namespace Renovation.UI.Components.Pages
{
    public partial class Items : ComponentBase
    {
        private readonly FilterChangedEventArgs<ItemListViewModel>? selectedFilter = 
            new FilterChangedEventArgs<ItemListViewModel>();

        public List<ItemListViewModel> Source = [];

        public ItemListViewModel? SelectedListViewModel = new();

        public PaymentFormModel PaymentFormModel = new();
        [Inject] public HttpClient oclient { get; set; }
        [Inject] public IConfiguration _config { get; set; }

        [Inject] public ILogger<Items> _logger { get; set; }    
        [Inject] public required IMediator _eventPublisher { get; set; }        

        public RoomType? selectedRoom;
        public PaymentType selectedPayment;
        private bool showModal;
        private bool labourModal;
        private bool paymentHistoryModal;
        private bool showToast = false;
        private bool markPaidModel;

        private string baseUrl = string.Empty;
        protected override async Task OnInitializedAsync()
        {
            baseUrl = _config.GetSection("RenovationBo").Value ?? throw new NullReferenceException();

            renovationEventService.ItemPaymentRequested += RenovationEventService_ItemPaymentRequested;
            renovationEventService.LabourPaidRequestedEvent += RenovationEventService_LabourPaidRequestedEvent;
            await LoadSource();
        }

        private async Task LoadSource()
        {
            try
            {
                var performRequest = await oclient.GetAsync(new Uri($"{baseUrl}api/renovation/payment-summary"), new CancellationToken());
                performRequest.EnsureSuccessStatusCode();
                var readContent = await performRequest.Content.ReadFromJsonAsync<ResultDto>();

                if (readContent?.resultSet != null)
                {
                    Source =
                        [.. readContent.resultSet.Values.Select(q => new ItemListViewModel
                    {
                        Description = q.Keys["description"],
                        ItemId = q.Keys.TryGetValue("itemId", out var itemResult) ? itemResult : null,
                        LabourJobId = q.Keys.TryGetValue("labourJobId", out var result) ? result : null,
                        ContractId = q.Keys.TryGetValue("contractId", out var contractResult) ? contractResult : null,
                        ItemTotal = double.Parse(q.Keys["itemTotal"]),
                        AgreedCost = q.Keys.TryGetValue("agreedCost",out var agCost) && double.TryParse(agCost, out var parsedAgreedCost) ? parsedAgreedCost : null,
                        lastPaymentDate = DateTime.Parse(q.Keys["lastPaymentDate"]) == DateTime.MinValue ? null : DateTime.Parse(q.Keys["lastPaymentDate"]),
                        PaymentType = itemResult == null ? (contractResult == null ? PaymentType.Labour : PaymentType.Contract) : PaymentType.Material,
                        roomType = Enum.Parse<RoomType>(q.Keys["roomType"]),
                        TotalPaid = double.Parse(q.Keys["totalPaid"]),
                        MarkAsFullyPaid = q.Keys.TryGetValue("fullyPaid", out var value) && bool.TryParse(value, out bool fullyPaid) ? (fullyPaid ? PaidStatus.Paid : PaidStatus.Unpaid):PaidStatus.All
                    })];
                }
                else
                {
                    Source = [];
                }
            }
            catch (Exception oException)
            {
                _logger.LogError(oException, "Error occurred while loading source data.");
            }
        }

        private async void RenovationEventService_ItemPaymentRequested(ItemPaymentRequestedEvent obj)
        {
            if (showModal) return;

            showModal = true;
            Source.Add(SelectedListViewModel ?? new ItemListViewModel
            {
                AmountToPay = PaymentFormModel.AmountPaid,
                lastPaymentDate = PaymentFormModel.PaymentDate,
                PaymentType = PaymentType.Labour,
                Description = PaymentFormModel.Description,
                ItemTotal = 0,
                paidToWhom = PaymentFormModel.PaidTo,
                AgreedCost = PaymentFormModel.AgreedCost,
                roomType = PaymentFormModel.roomType,
                LabourJobId = PaymentFormModel.ItemId
            });

            await InvokeAsync(StateHasChanged);
        }

        private void RenovationEventService_LabourPaidRequestedEvent(LabourJobFullyPaidRequestedEvent obj)
        {
            if (markPaidModel) return;

            markPaidModel = true;
            Source.Add(SelectedListViewModel ?? throw new NullReferenceException());
            InvokeAsync(StateHasChanged);
        }

        private async Task RoomChanged()
        {
            //filter by room on the items page.
            var getRoomSelected = (int?)selectedRoom;
            var performRequest = await oclient.GetAsync(new Uri($"{baseUrl}api/renovation/payment-summary?roomId={(int?)selectedRoom}"), new CancellationToken());
            performRequest.EnsureSuccessStatusCode();

            var readContent = await performRequest.Content.ReadFromJsonAsync<ResultDto>();

            if (readContent?.resultSet != null)
            {
                try
                {
                    Source =
                        [.. readContent.resultSet.Values.Select(q => new ItemListViewModel
                        {
                            Description = q.Keys["description"],
                            ItemId = q.Keys.ContainsKey("itemId") ? q.Keys["itemId"] : null,
                            LabourJobId = q.Keys.ContainsKey("labourJobId") ? q.Keys["labourJobId"] : null,
                            ItemTotal = double.Parse(q.Keys["itemTotal"]),
                            AgreedCost = q.Keys.TryGetValue("agreedCost",out var agCost) && double.TryParse(agCost, out var parsedAgCost) ? parsedAgCost : null,
                            lastPaymentDate = DateTime.Parse(q.Keys["lastPaymentDate"]) == DateTime.MinValue ? null : DateTime.Parse(q.Keys["lastPaymentDate"]),
                            PaymentType = !q.Keys.ContainsKey("itemId") ? PaymentType.Labour : PaymentType.Material,
                            roomType = Enum.Parse<RoomType>(q.Keys["roomType"]),
                            TotalPaid = double.Parse(q.Keys["totalPaid"])
                        })];
                }
                catch (Exception oException)
                {
                    Console.WriteLine(oException.Message);
                }
            }
            else
            {
                Source = [];
            }
        }

        private async Task ShowPaidModal(ItemListViewModel item)
        {
            SelectedListViewModel = item;

            if (markPaidModel) return;

            markPaidModel = true;

            await InvokeAsync(StateHasChanged);
        }

        private async Task RequestPayment(ItemListViewModel? viewModel)
        {
            SelectedListViewModel = viewModel;
            if (showModal) return;
            showModal = true;
            await InvokeAsync(StateHasChanged);
        }

        private async Task RequestLabourPayment(ItemListViewModel? context)
        {
            SelectedListViewModel = null;
            if (labourModal) return;

            labourModal = true;
            PaymentFormModel.paymentType = PaymentType.Labour;
            PaymentFormModel.LabourJobId = Guid.Parse(context?.LabourJobId ?? Guid.NewGuid().ToString());

            await InvokeAsync(StateHasChanged);
        }
        private async Task HandleSubmit()
        {
            Guid newLabourJobId;
            if (SelectedListViewModel?.ItemId == null)
            {
                newLabourJobId = Guid.NewGuid();
            }
            else
            {
                newLabourJobId = Guid.Parse(SelectedListViewModel.ItemId);
            }


            if (SelectedListViewModel?.ItemId != null)
            {
                await _eventPublisher.Publish(new ItemPaymentRequestedEvent(SelectedListViewModel));
            }
            else
            {
                if (PaymentFormModel == null) return;

                //means its a labour payment
                await _eventPublisher.Publish(new ItemPaymentRequestedEvent(new ItemListViewModel
                {
                    AmountToPay = PaymentFormModel?.AmountPaid,
                    lastPaymentDate = PaymentFormModel?.PaymentDate,
                    PaymentType = PaymentType.Labour,
                    Description = PaymentFormModel?.Description,
                    ItemTotal = 0,
                    AgreedCost = PaymentFormModel?.AgreedCost,
                    paidToWhom = PaymentFormModel.PaidTo,
                    roomType = PaymentFormModel.roomType,
                    LabourJobId = newLabourJobId.ToString()
                }));
            }
            try
            {
                //we know its labour payment.
                if (PaymentFormModel != null && SelectedListViewModel?.ItemId == null)
                {
                    //submit as a payment form model. //generate new labour job id for this.
                    var jsonToSend = JsonConvert.SerializeObject(new RenovationDatabaseApi.Models.Payment
                    {
                        Id = Guid.NewGuid(),
                        AmountPaid = PaymentFormModel.AmountPaid,
                        ItemId = null,
                        PaidToWhom = PaymentFormModel.PaidTo,
                        PaymentDate = PaymentFormModel.PaymentDate,
                        Description = PaymentFormModel.Description,
                        PaymentType = PaymentType.Labour.ToString("G"),
                        RoomId = (int)PaymentFormModel.roomType,
                        AgreedCost = PaymentFormModel.AgreedCost,
                        LabourJobId = PaymentFormModel.LabourJobId
                    });

                    var jsonString = new StringContent(jsonToSend, new MediaTypeHeaderValue("application/json"));

                    var RequestMessage = new HttpRequestMessage
                    {
                        RequestUri = new Uri($"{baseUrl}api/renovation/add-payment"),
                        Content = jsonString,
                        Method = HttpMethod.Post
                    };

                    var makeRequest = await oclient.SendAsync(RequestMessage,new CancellationToken());
                    makeRequest.EnsureSuccessStatusCode();

                    labourModal = false;
                }
                else
                {
                    var json = JsonConvert.SerializeObject(new RenovationDatabaseApi.Models.Payment
                    {
                        Id = Guid.NewGuid(),
                        AmountPaid = SelectedListViewModel?.AmountToPay != null ? SelectedListViewModel.AmountToPay.Value : double.NaN,
                        ItemId = Guid.Parse(SelectedListViewModel?.ItemId),
                        PaidToWhom = SelectedListViewModel.paidToWhom,
                        PaymentDate = SelectedListViewModel.lastPaymentDate != null ? SelectedListViewModel.lastPaymentDate.Value : DateTime.MinValue,
                        RoomId = (int)SelectedListViewModel.roomType,
                        PaymentType = SelectedListViewModel.PaymentType.ToString("G")
                    });
                    var httpContent = new StringContent(json, new MediaTypeHeaderValue("application/json"));

                    var httpRequestMessage = new HttpRequestMessage();
                    httpRequestMessage.RequestUri = new Uri($"{baseUrl}api/renovation/add-payment");
                    httpRequestMessage.Content = httpContent;
                    httpRequestMessage.Method = HttpMethod.Post;

                    var performRequest = await oclient.SendAsync(httpRequestMessage,
                        new CancellationTokenSource().Token);

                    var response = performRequest.EnsureSuccessStatusCode();

                    if (SelectedListViewModel.PaymentType == PaymentType.Labour)
                    {
                        labourModal = false;
                    }
                }

                //maybe display a modal for when the item has succeeded.
                showModal = false;

                showToast = true;
                StateHasChanged();
                await Task.Delay(3000);
                showToast = false;
            }
            catch
            {
                throw;
            }
        }
        private void OnToastChanged(bool args)
        {
            showToast = args;
            StateHasChanged();
        }

        private void ShowPaymentHistory(ItemListViewModel item)
        {
            SelectedListViewModel = item;
            paymentHistoryModal = true;
            StateHasChanged();
        }

        private void FilterChanged(SelectionFilterChanged args)
        {
            if(args?.SelectedEnum?.GetType().Name == "PaymentType")
            {
                var specification = new PaymentTypeSpecification((PaymentType)args.SelectedEnum);
                selectedFilter.SelectedEnum = args.SelectedEnum;
                selectedFilter.Expression = specification.ToExpression();
            }

            if(args?.SelectedEnum?.GetType().Name == "CostFilters")
            {
                var specification = new CostFilterTypeSpecification((CostFilters)args?.SelectedEnum);
                selectedFilter.SelectedEnum = args.SelectedEnum;
                selectedFilter.propertyName = args.propertyName;
                selectedFilter.label = args.label;

                selectedFilter.Expression = specification.ToExpression();
            }

            if(args?.SelectedEnum.GetType().Name == "PaidStatus")
            {
                var spec = new PaidStatusTypeSpecification((PaidStatus)args.SelectedEnum);
                selectedFilter.SelectedEnum = args.SelectedEnum;
                selectedFilter.propertyName = args.propertyName;
                selectedFilter.label = args.label;

                selectedFilter.Expression = spec.ToExpression();
            }
        }

        private async Task SubmitPayment()
        {
            if (SelectedListViewModel != null)
            {
                //raise the event. mark the job as fully paid. 
                await _eventPublisher.Publish(new LabourJobFullyPaidRequestedEvent(Guid.TryParse(SelectedListViewModel.LabourJobId, out Guid tempResult) ? tempResult : (Guid?)null));

                //trigger some httpclient logic here as well to call renovationBo
                var json = JsonConvert.SerializeObject(new RenovationDatabaseApi.Models.LabourJob
                {
                    Id = Guid.Parse(SelectedListViewModel.LabourJobId ?? Guid.Empty.ToString())
                });

                var httpContent = new StringContent(json, new MediaTypeHeaderValue("application/json"));
                var response = await oclient.SendAsync(new HttpRequestMessage
                {
                    RequestUri = new Uri($"{baseUrl}api/renovation/mark-as-paid"),
                    Content = httpContent,
                    Method = HttpMethod.Put
                }, new CancellationTokenSource().Token);

                response.EnsureSuccessStatusCode();
                markPaidModel = false;

                StateHasChanged();
            }
        }
    }
}
