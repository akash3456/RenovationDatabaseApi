

using System.Collections.Generic;

namespace PortableCode.Static
{
    public static class SqlQuery
    {
        public const string EventAuditInsert =
            "INSERT INTO Events(AuditId, EventId, EventName, DateStarted, DateUpdated, Status, ErrorMessage)" +
            "VALUES(@AuditId, @EventId, @EventName, @DateStarted, @DateUpdated, @Status, @ErrorMessage)";

        public const string PaymentInsert =
            "INSERT INTO Payments(Id,RoomId, AmountPaid, PaymentDate,PaidToWhom,ItemId,PaymentType,LabourJobId)" +
            "VALUES(@Id,@RoomId, @AmountPaid, @PaymentDate, @PaidToWhom, @ItemId, @PaymentType, @LabourJobId)";

        public const string GetPaymentSummaries = "[dbo].[GetPaymentSummaries]";

        public const string ItemsInsert =
            "INSERT INTO dbo.Items(Id, productName, width, height, quantity, material, price, supplierName, unit, Stamped, RoomType) " +
                $"values(@id,@productName,@width,@height,@quantity,@material,@price,@supplierName,@unit,@Stamped,@RoomType)";

        public const string AddLabourJob = "INSERT INTO LabourJobs(Id,Description,RoomId, FullyPaid, CreatedAt, AgreedCost)" +
            "VALUES(@Id, @Description,@RoomId, @FullyPaid,@CreatedAt, @AgreedCost)";

        public const string RoomSpendingSelect = "select COALESCE((select sum(i.price * i.quantity) FROM DBO.Items" +
                " as I where i.RoomType = @roomId\r\n),0) as ItemTotal,\r\n" +
                "COALESCE((SELECT sum(p.AmountPaid) from dbo.Payments as p where p.RoomId = @roomId),0) as PaidTotal";
    }
}
