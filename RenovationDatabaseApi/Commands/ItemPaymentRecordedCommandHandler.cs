using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationDatabaseApi.Commands
{
    public class ItemPaymentRecordedCommandHandler : ISQLCommandHandler
    {
        private readonly RenovationDbContext _dbContext;
        public string CommandName { get; set; } = nameof(ItemPaymentRecordedCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.Now;

        public ItemPaymentRecordedCommandHandler(RenovationDbContext Database)
        {
            _dbContext = Database; 
        }

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", Guid.Parse(command.Keys["id"]));
            parameters.Add("@RoomId", int.Parse(command.Keys["roomId"]));
            parameters.Add("@AmountPaid", double.Parse(command.Keys["amountPaid"]));
            parameters.Add("@PaymentDate", DateTime.Parse(command.Keys["paymentDate"]));
            parameters.Add("@PaidToWhom", command.Keys["paidToWhom"]);
            parameters.Add("@PaymentType", command.Keys["paymentType"]);
            parameters.Add("@ItemId", command.Keys.ContainsKey("itemId") ? Guid.Parse(command.Keys["itemId"]) : null);
            parameters.Add("@LabourJobId", command.Keys.ContainsKey("labourJobId") ? Guid.Parse(command.Keys["labourJobId"]) : null);
            var result = await connection.ExecuteAsync(SqlQuery.PaymentInsert,parameters);

            return new ResultDto 
            {             
                IsSuccess = result == 0 ? false: true, 
                Message= "Payment Recorded Successfully", Keys = new Dictionary<string, string>
                {
                    { "Id", command.Keys["id"] }
                }
            };
        }
    }
}
