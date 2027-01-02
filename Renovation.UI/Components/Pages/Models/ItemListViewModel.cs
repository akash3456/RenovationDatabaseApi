using MediatR;
using Renovation.UI.Components.Pages.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Renovation.UI.Components.Pages.Models
{
    public class ItemListViewModel
    {
        public string? ItemId { get; set; }

        public double? ItemTotal { get; set; }

        public double? AgreedCost { get; set; }

        public double TotalPaid { get; set; }

        [Range(0.50, 10000.00)]
        public double? AmountToPay
        {
            get
            {
                if (AgreedCost != null)
                {
                    return AgreedCost;
                }
                return ItemTotal - TotalPaid;
            }
            set { }
        }

        public string Description { get; set; }

        public string paidToWhom { get; set; }

        public RoomType roomType { get; set; }

        public DateTime? lastPaymentDate { get; set; }

        public PaymentType PaymentType { get; set; }

        public string? LabourJobId { get; set; }

        public string? ContractId { get; set; }

        public bool IsFullyPaid
        {
            get
            {
                return
                    ItemTotal > 0.00 && ItemTotal == TotalPaid ||
                    (MarkAsFullyPaid ==  PaidStatus.Paid);
            }
        }

        private PaidStatus _markAsFullyPaid;

        public PaidStatus MarkAsFullyPaid
        {
            get => _markAsFullyPaid;
            set
            {
                _markAsFullyPaid = value;
            }
        }

    }

    public record ItemPaymentRequestedEvent(ItemListViewModel item) : INotification;

    public record LabourJobFullyPaidRequestedEvent(Guid? labourJobId) : INotification;

    public record MaterialItemFullyPaidRequestedEvent(Guid itemId) : INotification;

    public record ContractCreatedRequestedEvent(WindowListViewModel ViewModel) : INotification;
}
