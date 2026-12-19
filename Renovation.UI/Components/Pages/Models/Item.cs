using MediatR;
using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Models
{
    public class ItemModel
    {
        public int height { get; set; }
        public int width { get; set; }
        public int quantity { get; set; }
        public string material { get; set; }
        public double price { get; set; }
        public string supplierName { get; set; }
        public string unit { get; set; }
        public DateTime stamped { get; set; }

        public string productName { get; set; }

        public RoomType? RoomType { get; set; }

        public Guid id { get; set; }
    }

    public record ItemAddedEvent(ItemModel item) : INotification;
}
