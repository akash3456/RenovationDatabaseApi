using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Models
{
    public class PaymentFormModel
    {
        public RoomType roomType { get; set; }

        public double AmountPaid { get; set; } = 0.50;

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public string PaidTo { get; set; } = string.Empty;

        public string? ItemId { get; set; }

        public PaymentType paymentType { get; set; }

        public string Description { get; set; } = string.Empty;

        public double? AgreedCost { get; set; } = 100.00;

        public Guid LabourJobId { get; set; }
    }
}
