using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationDatabaseApi.Commands
{
    public class AddItemCommandHandler : ISQLCommandHandler
    {
        private readonly RenovationDbContext _dbContext;
        public required string CommandName { get; set; } = nameof(AddItemCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;
        public AddItemCommandHandler(RenovationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = _dbContext.CreateConnection();
            const string sql = SqlQuery.ItemsInsert;

            var result = await connection.ExecuteAsync(sql,new Item {
                 Id = Guid.Parse(command.Keys["id"]), 
                 Height = int.Parse(command.Keys["height"]),
                 Width = int.Parse(command.Keys["width"]),
                 Material = command.Keys["material"], 
                 Price = double.Parse(command.Keys["price"]),
                 ProductName = command.Keys["productName"],
                 Quantity = int.Parse(command.Keys["quantity"]), 
                 SupplierName = command.Keys["supplierName"], 
                 Unit = command.Keys["unit"],
                 Stamped = DateTime.UtcNow,
                 RoomType = command.Keys.ContainsKey("roomType") 
                 ? int.Parse(command.Keys["roomType"]) : null
            });

            return new ResultDto { IsSuccess = result == 0 ? false : true };
        }
    }
}
