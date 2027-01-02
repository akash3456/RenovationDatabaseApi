namespace RenovationDatabaseApi.Models
{
    public class PaymentSummary
    {
        public Guid? ItemId { get; set; }

        public string Description { get; set; }

        public int RoomType { get; set; }

        public double ItemTotal { get; set; }

        public double TotalPaid { get; set; }

        public DateTime LastPaymentDate { get; set; }

        public string paymentType { get; set; }

        public Guid? LabourJobId { get; set; }

        public bool? FullyPaid { get; set; }

        public double? AgreedCost { get; set; }

        public Guid? ContractId { get; set; }
    }
}
