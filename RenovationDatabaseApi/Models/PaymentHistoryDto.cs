namespace RenovationDatabaseApi.Models
{
    public class PaymentHistoryDto
    {
        public Guid Id { get; set; }

        public string Description { get; set; }

        public int RoomId { get; set; }

        public bool FullyPaid { get; set; }

        public DateTime CreatedAt { get; set; }

        public Guid PaymentId { get; set; }

        public double AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaidToWhom { get; set; }

        public string PaymentType { get; set; }

        public Guid? LabourJobId { get; set; }

        public Guid? ItemId { get; set; }
    }
}
