using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationDatabaseApi.Commands
{
    public class ItemPaymentRecordedCommandHandler(RenovationDbContext Database) : ISQLCommandHandler
    {
        private readonly RenovationDbContext _dbContext = Database;
        public string CommandName { get; set; } = nameof(ItemPaymentRecordedCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.Now;

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", Guid.Parse(command.Keys["id"]));
            parameters.Add("@RoomId", command.Keys.TryGetValue("roomId",out var roomId) && int.TryParse(command.Keys["roomId"],out var roomResult) ? roomResult : null);
            parameters.Add("@AmountPaid", double.Parse(command.Keys["amountPaid"]));
            parameters.Add("@PaymentDate", DateTime.Parse(command.Keys["paymentDate"]));
            parameters.Add("@PaidToWhom", command.Keys["paidToWhom"]);
            parameters.Add("@PaymentType", command.Keys["paymentType"]);
            parameters.Add("@ContractId", command.Keys.TryGetValue("contractId", out var contractId) ? Guid.Parse(contractId) : null);
            parameters.Add("@ItemId", command.Keys.TryGetValue("itemId", out string? value) ? Guid.Parse(value) : null);
            parameters.Add("@LabourJobId", command.Keys.TryGetValue("labourJobId", out string? labourJobId) ? Guid.Parse(labourJobId) : null);
            var result = await connection.ExecuteAsync(SqlQuery.PaymentInsert,parameters);

            return new ResultDto 
            {             
                IsSuccess = result != 0, 
                Message= "Payment Recorded Successfully", Keys = new Dictionary<string, string>
                {
                    { "Id", command.Keys["id"] }
                }
            };
        }
    }
}
