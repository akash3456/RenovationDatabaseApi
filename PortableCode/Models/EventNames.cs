

namespace PortableCode.Models
{
    public static class EventNames
    {
        public const string ItemAdded = "ItemAdded";
        public const string ItemUpdated = "ItemUpdated";
        public const string ItemDeleted = "ItemDeleted";
        public const string ItemPaymentRecorded = "ItemPaymentRecorded";
        public const string LabourPaymentRecorded = "LabourPaymentRecorded";
        public const string ContractCreated = "ContractCreated";
        public const string LabourJobFullyPaid = "LabourJobFullyPaid";

        public const string AuditEventStarted = "AuditEventStarted";
        public const string AuditEventFailed = "AuditEventFailed";
        public const string AuditEventSucceeded = "AuditEventSucceeded";

    }

    public static class CommandName
    {
        public const string AddItemCommandHandler = "AddItemCommandHandler";
        public const string AddSupplierCommandHandler = "AddSupplierCommandHandler";

        public const string ItemPaymentRecordedCommandHandler = "ItemPaymentRecordedCommandHandler";
        public const string GetRoomSpendSummaryQueryHandler = "GetRoomSpendSummaryQueryHandler";

        public const string GetPaymentSummariesQueryHandler = "GetPaymentSummariesQueryHandler";

        public static string AddAuditEventCommandHandler = "AddAuditEventCommandHandler";

        public static string UpdateLabourPaymentRecordedCommandHandler = "UpdateLabourPaymentRecordedCommandHandler";

        public static string AddLabourPaymentRecordedCommandHandler = "AddLabourPaymentRecordedCommandHandler";
        public static string AddContractCommandHandler = "AddContractCommandHandler";
    }
}
