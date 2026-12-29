using Microsoft.AspNetCore.Components;
using Renovation.UI.Components.Pages.Models;

namespace Renovation.UI.Components.Pages
{
    public partial class SpendSummaryCard : ComponentBase
    {        
        [Parameter]
        public decimal AgreedContractPrice { get; set; }

        [Parameter]
        public decimal Balance { get; set; }
    }
}
