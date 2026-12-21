

namespace Renovation.UI.Components.Helpers
{
    public static class DateFormatter
    {
        public static string DisplayAgo(this DateTime date)
        {
            var now = DateTime.UtcNow;
            string formattedString = string.Empty;
            
            var getDifference = now.Subtract(date);
            if (getDifference.Days < TimeSpan.FromDays(365).Days)
            {
                formattedString = getDifference.Days == 1 ? $"{getDifference.Days} day ago" : $"{getDifference.Days} days ago"; 
            }
            
            if(getDifference.Days > TimeSpan.FromDays(365).Days)
            {
                formattedString = $"{(int)getDifference.TotalDays / 365} years ago";
            }

            if (getDifference.TotalSeconds <= TimeSpan.FromSeconds(60).TotalSeconds)
            {
                formattedString = $"{getDifference} seconds ago";
            }

            if(getDifference.TotalMinutes <= TimeSpan.FromMinutes(60).TotalMinutes)
            {
                formattedString = $"{getDifference} minutes ago";
            }

            if(getDifference.TotalHours <= TimeSpan.FromHours(24).TotalHours)
            {
                formattedString = $"{getDifference} hours ago";
            }



            return formattedString;
        }
    }
}
