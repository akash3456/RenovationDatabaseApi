namespace RenovationDatabaseApi.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public int? RoomId { get; set; }

        public Guid? ItemId { get; set; }
        public double AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaidToWhom { get; set; } = "";

        public string PaymentType { get; set; } = "";

        public string Description { get; set; } = "";

        public Guid? LabourJobId { get; set; }

        public double? AgreedCost { get; set; }

        public Guid? ContractId { get; set; }
    }

    public class LabourJob
    {
        public Guid Id { get; set; }

        public string Description { get; set; } = "";

        public int RoomId { get; set; }

        public bool FullyPaid { get; set; }

        public DateTime CreatedAt { get; set; }

        public double? AgreedCost { get; set; }


    }
}
