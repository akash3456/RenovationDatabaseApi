using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Models
{
    public class ContractModel
    {
        public Guid ContractId { get; set; } = Guid.NewGuid();

        public string Description { get; set; }

        public decimal AgreedContractPrice { get; set; } = 2.50M;

        public DateTime ContractDate { get; set; } = DateTime.Now;

        public ContractType? ContractType { get; set; }
    }
}
