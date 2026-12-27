using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortableCode.Models
{
    public class AuditEventModel
    {
        public Guid EventId { get; set; }

        public string EventName { get; set; } = null;

        public DateTime DateStarted { get; set; }

        public DateTime? DateUpdated { get; set; }

        public string Status { get; set; } = AuditEnum.Started.ToString("G");
        public Guid AuditId { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
