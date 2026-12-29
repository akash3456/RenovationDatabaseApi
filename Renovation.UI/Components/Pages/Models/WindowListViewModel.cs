using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Models
{
    public class WindowListViewModel : BaseWindowViewModel
    {
        //will track the payments for the windows and put at the bottom of page
        
        public Guid Id { get; set; }
        public Guid PaymentId { get; set; }
        //date on which money went out of bank account
        public string Description { get; set; }

        public decimal AgreedContractPrice { get; set; } 

        public DateTime ContractDate { get; set; }       

        public decimal AmountPaid { get; set; }

        public RoomType RoomType { get; set; }

        public ContractType ContractType { get; set; }

        public DateTime paymentDate { get; set; } = DateTime.Now;

        public void HandleSubmit()
        {

        }
    }

    //common stuff for the viewModel.
    public abstract class BaseWindowViewModel 
    {
        public string LinkWorkSchedule { get; set; }

        public decimal PaidSoFar { get; set; }

        public double InterestRate { get; set; } = 24.9;
    }
}
