using MediatR;
using Microsoft.AspNetCore.Components;
using Renovation.UI.Components.Pages.Models;

namespace Renovation.UI.Components.Pages
{
    public partial class WindowsComponent : ComponentBase
    {
        public WindowListViewModel Item { get; set; }

        protected override async Task OnInitializedAsync()
        {
            //await LoadDataSourceAsync();
        }

        private async Task LoadDataSourceAsync()
        {
            //make the calls to the backend to bring this window data back.

            throw new NotImplementedException();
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

    }
}
