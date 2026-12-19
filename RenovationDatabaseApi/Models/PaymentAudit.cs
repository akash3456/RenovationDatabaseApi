using Microsoft.Extensions.Configuration.UserSecrets;

namespace RenovationDatabaseApi.Models
{
    public class PaymentAudit
    {
        public Guid AuditId { get; set; }

        public Guid PaymentId { get; set; }

        public string Action { get; set; }

        public DateTime RecordedAt { get; set; }

    }
}
