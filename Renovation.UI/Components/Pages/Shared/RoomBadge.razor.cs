using Microsoft.AspNetCore.Components;
using Renovation.UI.Components.Pages.Models.Enums;

namespace Renovation.UI.Components.Pages.Shared
{
    public partial class RoomBadge : ComponentBase
    {
        [Parameter]
        public RoomType RoomType { get; set; }
    }
}
