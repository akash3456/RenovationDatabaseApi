
namespace PortableCode.Models
{
    public class EventModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public Dictionary<string, string> Keys { get; set; }
        public DateTime DateStarted { get; set; }

        public DateTime? DateUpdated { get; set; }
    }
}
