using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Models
{
    public class RoomSpendingSummary
    {
        public RoomType? RoomType { get; set; }
        public double ItemTotal { get; set; }
        public double PaidTotal { get; set; }
    }
}
