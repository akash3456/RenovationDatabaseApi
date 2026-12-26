using Renovation.UI.Components.Pages.Models.Enums;
using System.Reflection;

namespace Renovation.UI.Components.Helpers
{
    public static class EnumExtensions
    {
        public static string GetDisplayAttribute(this Enum genericEnum) {

            var src = genericEnum.GetType()?.GetField(genericEnum.ToString())?.CustomAttributes.Select(c => c.ConstructorArguments[0].Value).FirstOrDefault();
            return src?.ToString() ?? "";
        }
    }
}
