using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Commands
{
    public class AddContractCommandHandler(RenovationDbContext dbContext) : ISQLCommandHandler
    {
        public string CommandName { get; set; } = nameof(AddContractCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        private readonly RenovationDbContext renovationDbContext = dbContext;

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = renovationDbContext.CreateConnection();
            connection.Open();
            var query = SqlQuery.AddContract;
            var dynamicParams = new DynamicParameters();
            dynamicParams.Add("@Id", Guid.Parse(command.Keys["id"]));
            dynamicParams.Add("@Description", command.Keys["description"]);
            dynamicParams.Add("@AgreedContractPrice", decimal.Parse(command.Keys["agreedContractPrice"]));
            dynamicParams.Add("@ContractDate", DateTime.Parse(command.Keys["contractDate"]));

            var executeQuery = await connection.ExecuteAsync(query, dynamicParams);
            var result = new ResultDto();
            if (executeQuery == 1)
                return new ResultDto { IsSuccess = true, Message = "Contract Added Successfully" };
            return new ResultDto { IsSuccess = false, Message = "Failed to insert contract successfully" };
        }
    }
}
