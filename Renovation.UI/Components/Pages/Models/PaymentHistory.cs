using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Models
{
    public class PaymentHistory
    {
        public string Id { get; set; }

        public string Description { get; set; }

        public RoomType RoomType { get; set; }

        public bool FullyPaid { get; set; }

        public DateTime CreatedAt { get; set; }

        public string PaymentId { get; set; }

        public double AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaidToWhom { get; set; }

        public PaymentType PaymentType { get; set; }

        public string? LabourJobId { get; set; }

        public string? ItemId { get; set; }
    }
}
