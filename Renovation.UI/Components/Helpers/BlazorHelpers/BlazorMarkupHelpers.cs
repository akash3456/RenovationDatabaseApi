using Microsoft.AspNetCore.Components;

namespace Renovation.UI.Components.Helpers.BlazorHelpers
{
    public static class BlazorMarkupHelpers
    {
        public static MarkupString DisplayAgoMarkup(string value) 
        {
            var html = $"<div class='small text-secondary'>{value}</div>";
            return new MarkupString(html);
        }
    }
}
