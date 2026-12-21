using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Queries
{
    public class LabourJobExistsQueryHandler : ISQLQueryHandler
    {
        public string Name { get; set; } = nameof(LabourJobExistsQueryHandler);
        public DateTime QueryDate { get; set; }

        private readonly RenovationDbContext dbContext;

        public LabourJobExistsQueryHandler(RenovationDbContext renovationDb)
        {
            dbContext = renovationDb;
        }

        public async Task<ResultDto> Handle(QueryModel queryModel)
        {
            using var connection = dbContext.CreateConnection();

            const string sql = SqlQuery.ReadLabourJob;
            var parameters = new DynamicParameters();
            parameters.Add("@LabourJobId", queryModel.Keys["labourJobId"]);

            var result = await connection.ExecuteScalarAsync<bool>(sql, parameters);

            var resultDto = new ResultDto
            {
                Keys = new Dictionary<string, string>
                {
                    { "LabourJobExists", result.ToString() }
                }
            };
            return resultDto;
        }
    }
}
