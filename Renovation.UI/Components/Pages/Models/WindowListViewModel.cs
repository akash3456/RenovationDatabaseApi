using Renovation.UI.Components.Pages.Models.Enums;
using System.ComponentModel;

namespace Renovation.UI.Components.Pages.Models
{
    public class WindowListViewModel : BaseWindowViewModel
    {
        //will track the payments for the windows and put at the bottom of page
        [Description("ContractId")]
        public Guid Id { get; set; }
        public Guid PaymentId { get; set; }
        //date on which money went out of bank account
        public string Description { get; set; }

        public decimal AgreedContractPrice { get; set; } 

        public DateTime ContractDate { get; set; }       

        public decimal AmountPaid { get; set; }

        public RoomType RoomType { get; set; }

        public ContractType ContractType { get; set; }

        public DateTime? paymentDate { get; set; } = DateTime.Now;

        public string PaidToWhom { get; set; } = "";

        public PaymentType PaymentType { get; set; } = PaymentType.Contract;
    }

    [Description("Common Stuff for Base View Model")]
    public abstract class BaseWindowViewModel 
    {
        public string LinkWorkSchedule { get; set; }

        public decimal PaidSoFar { get; set; }

        public double InterestRate { get; set; } = 24.9;
    }
}
