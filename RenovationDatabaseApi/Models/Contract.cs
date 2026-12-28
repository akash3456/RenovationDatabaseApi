namespace RenovationDatabaseApi.Models
{
    public class Contract
    {
        public Guid Id { get; set; }

        public required string Description { get; set; }

        public decimal AgreedContractPrice { get; set; }

        public DateTime ContractDate { get; set; }
    }
}
