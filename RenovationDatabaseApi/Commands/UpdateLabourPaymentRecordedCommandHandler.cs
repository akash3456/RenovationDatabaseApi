using Dapper;
using PortableCode.Models;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Commands
{
    public class UpdateLabourPaymentRecordedCommandHandler : ISQLCommandHandler
    {
        private readonly RenovationDbContext renovationDbContext;
        public string CommandName { get; set; } = nameof(UpdateLabourPaymentRecordedCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        public UpdateLabourPaymentRecordedCommandHandler(RenovationDbContext renovationDbContext)
        {
            this.renovationDbContext = renovationDbContext;
        }

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = renovationDbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", command.Keys["id"]);
            var result = await connection.ExecuteAsync("UPDATE LabourJobs set FullyPaid = 1 WHERE Id = @Id", parameters);

            return new ResultDto
            {
                IsSuccess = result != 0,
                Message = "Labour payment recorded successfully.",
                AuditMessages = new List<string> { "Labour payment recorded." },
                Keys = command.Keys,
                resultSet = new Dictionary<string, QueryModel>()
            };
        }
    }
}
