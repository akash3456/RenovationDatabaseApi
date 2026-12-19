using Dapper;
using Microsoft.VisualBasic;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Queries
{
    public class GetRoomSpendSummaryQueryHandler : ISQLQueryHandler
    {
        private readonly RenovationDbContext _dbContext;
        public string Name { get; set; } = nameof(GetRoomSpendSummaryQueryHandler);
        public DateTime QueryDate { get; set; }

        public GetRoomSpendSummaryQueryHandler(RenovationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultDto> Handle(QueryModel queryModel)
        {
            using var connection = _dbContext.CreateConnection();

            const string sql = SqlQuery.RoomSpendingSelect;

            var parameters = new DynamicParameters();
            parameters.Add("@roomId", int.Parse(queryModel.Keys["roomType"]));

            var result = await connection.QuerySingleAsync(sql, parameters);

            var resultDto = new ResultDto
            {
                IsSuccess = true,
                Message = "Room spend summary retrieved successfully.",
                Keys = new Dictionary<string, string>
                {
                    { "ItemTotal", result.ItemTotal.ToString() },
                    { "PaidTotal", result.PaidTotal.ToString() }
                }
            };
            return resultDto;
        }
    }
}
