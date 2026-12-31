namespace RenovationDatabaseApi.Models
{
    public class Contract
    {
        public Guid ContractId { get; set; }

        public required string Description { get; set; }

        public decimal AgreedContractPrice { get; set; }

        public DateTime ContractDate { get; set; }

        public Guid PaymentId { get; set; }

        public decimal BalancePaid { get; set; }

        public DateTime paymentDate { get; set; }

        public int RoomId { get; set; }
    }
}
