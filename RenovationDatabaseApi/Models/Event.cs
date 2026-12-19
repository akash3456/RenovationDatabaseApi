namespace RenovationDatabaseApi.Models
{
    public class Event
    {
        public Guid EventId { get; set; }

        public required string EventName { get; set; }

        public DateTime DateStarted { get; set; }

        public DateTime? DateCompleted { get; set; }
    }
}
