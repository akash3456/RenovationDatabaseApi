using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;
using System.Collections;
using System.Linq.Expressions;

namespace RenovationDatabaseApi.Queries
{
    public class GetContractsQueryHandler(RenovationDbContext databaseContext) : ISQLQueryHandler
    {
        public string Name { get; set; } = nameof(GetContractsQueryHandler);
        public DateTime QueryDate { get; set; } = DateTime.Now;        

        public async Task<ResultDto> Handle(QueryModel queryModel)
        {
            using var connection = databaseContext.CreateConnection();
            connection.Open();
            var dictionary = new Dictionary<string, QueryModel>();

            var query = SqlQuery.ContractsJoin;
            var executeQuery = await connection.QueryAsync<Contract>(query);

            foreach (var contract in executeQuery) 
            {
                var contractSummary = new QueryModel
                {
                     QueryName = SqlQuery.ContractsJoin,
                     QueryDate = DateTime.UtcNow,
                     Keys = new Dictionary<string, string>
                     {
                         { "id", contract.Id.ToString() },
                         { "paymentId", contract.PaymentId.ToString() },
                         { "description", contract.Description },
                         { "contractDate",contract.ContractDate.ToString() },
                         { "agreedContractPrice", contract.AgreedContractPrice.ToString() },
                         { "balancePaid", contract.BalancePaid.ToString() },
                         { "paymentDate", contract.paymentDate.ToString() },
                         { "roomId", contract.RoomId.ToString() }
                     }
                };

                dictionary.Add(contract.Id.ToString(), contractSummary);
            }

            return new ResultDto { Message = dictionary.Count == 0 ? "No Contracts paid" : $" {dictionary.Count} Contracts Found", 
                resultSet = dictionary};
        }
    }
}
