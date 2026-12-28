using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortableCode.Models
{
    public static class EventTopicNames
    {
        public const string ItemCreated = "renovation.item.created";
        public const string ItemUpdated = "renovation.item.updated";
        public const string ItemRemoved = "renovation.item.removed";
        public const string ItemPaymentRecorded = "renovation.item.paymentrecorded";

        public const string LabourJobFullyPaid = "renovation.labourjob.paid";
        public const string ContractCreated = "renovation.contract.created";

        public const string SupplierCreated = "renovation.supplier.created";

        // Audit events
        public const string AuditEventFailed = "renovation.audit.event.failed";
        public const string AuditEventStarted = "renovation.audit.event.started";
        public const string AuditEventSucceeded = "renovation.audit.event.succeeded";



    }
}
