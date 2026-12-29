namespace Renovation.UI.Components.Pages.Models
{
    public class WindowListViewModel : BaseWindowViewModel
    {
        //will track the payments for the windows and put at the bottom of page
        //how much has been paid thus far. need to dig into bank details to see how much has been paid.
        //
        public Guid Id { get; set; }

        //date on which money went out of bank account
        public string Description { get; set; }

        public decimal AgreedContractPrice { get; set; } 

        public DateTime ContractDate { get; set; }       
    }

    //common stuff for the viewModel.
    public abstract class BaseWindowViewModel 
    {
        public string LinkWorkSchedule { get; set; }
        public decimal PaidSoFar { get; set; }

        public double InterestRate { get; set; }
    }
}
