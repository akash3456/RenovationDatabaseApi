using Microsoft.AspNetCore.Components;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;
using Renovation.UI.Controls.Datagrid.EventArgs;
using System.Linq.Expressions;

namespace Renovation.UI.Components.Pages
{
    public partial class ToolbarComponent : ComponentBase
    {
        public PaidStatus? selectedPaid;

        public CostFilters? selectedCostFilters;

        public PaymentType? selectedPaymentType;

        [Parameter]
        public Expression<Func<ItemListViewModel, bool>>? Criteria { get; set; }

        //need some form of event callback here i reckon here. 

        [Parameter]
        public EventCallback<SelectionFilterChanged> OnFilterChanged { get; set; }



        private void ClearFilters(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            //reset the filters.
            if (selectedPaid != null)
            {
                selectedPaid = PaidStatus.All;
            }
        }
    }
}
