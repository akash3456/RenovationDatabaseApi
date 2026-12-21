using Dapper;
using PortableCode.Models;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Commands
{
    public class UpdateLabourPaymentRecordedCommandHandler(RenovationDbContext renovationDbContext) : ISQLCommandHandler
    {
        private readonly RenovationDbContext renovationDbContext = renovationDbContext;
        public string CommandName { get; set; } = nameof(UpdateLabourPaymentRecordedCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = renovationDbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", command.Keys["id"]);
            var result = await connection.ExecuteAsync("UPDATE LabourJobs set FullyPaid = 1 WHERE Id = @Id", parameters);

            return new ResultDto
            {
                IsSuccess = result != 0,
                Message = "Labour payment updated successfully.",
                AuditMessages = ["Labour payment updated"],
                Keys = command.Keys,
                resultSet = []
            };
        }
    }
}
