

using System.Collections.Generic;

namespace PortableCode.Static
{
    public static class SqlQuery
    {
        public const string GetPaymentHistory = "SELECT * FROM LabourJobs t inner join Payments payments on t.Id = payments.LabourJobId where t.Id = @LabourJobId";

        public const string EventAuditInsert =
            "INSERT INTO Events(AuditId, EventId, EventName, DateStarted, DateUpdated, Status, ErrorMessage)" +
            "VALUES(@AuditId, @EventId, @EventName, @DateStarted, @DateUpdated, @Status, @ErrorMessage)";

        public const string PaymentInsert =
            "INSERT INTO Payments(Id,RoomId, AmountPaid, PaymentDate,PaidToWhom,ItemId,PaymentType,LabourJobId,ContractId)" +
            "VALUES(@Id,@RoomId, @AmountPaid, @PaymentDate, @PaidToWhom, @ItemId, @PaymentType, @LabourJobId, @ContractId)";

        public const string ContractsJoin = "" +
            "select cont.Id as ContractId,cont.Description,cont.ContractDate,cont.AgreedContractPrice from Contracts cont";

        public const string GetPaymentSummaries = "[dbo].[GetPaymentSummaries]";

        public const string ItemsInsert =
            "INSERT INTO dbo.Items(Id, productName, width, height, quantity, material, price, supplierName, unit, Stamped, RoomType) " +
                $"values(@id,@productName,@width,@height,@quantity,@material,@price,@supplierName,@unit,@Stamped,@RoomType)";

        public const string AddLabourJob = "INSERT INTO LabourJobs(Id,Description,RoomId, FullyPaid, CreatedAt, AgreedCost)" +
            "VALUES(@Id, @Description,@RoomId, @FullyPaid,@CreatedAt, @AgreedCost)";

        public const string ReadLabourJob = "select CAST(CASE WHEN EXISTS(select 1 from LabourJobs t where t.Id = @LabourJobId) THEN 1 ELSE 0 END as BIT)";

        public const string RoomSpendingSelect = "select COALESCE((select sum(i.price * i.quantity) FROM DBO.Items" +
                " as I where i.RoomType = @roomId\r\n),0) as ItemTotal,\r\n" +
                "COALESCE((SELECT sum(p.AmountPaid) from dbo.Payments as p where p.RoomId = @roomId),0) as PaidTotal";

        public const string AddContract = "INSERT INTO Contracts(Id,Description,AgreedContractPrice,ContractDate)VALUES(@Id,@Description,@AgreedContractPrice,@ContractDate);";
    }
}
