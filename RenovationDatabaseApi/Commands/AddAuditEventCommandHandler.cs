using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Commands
{
    public class AddAuditEventCommandHandler : ISQLCommandHandler
    {
        private readonly RenovationDbContext _dbContext;
        public string CommandName { get; set; } = nameof(AddAuditEventCommandHandler);
        public DateTime QueryDate { get; set; }

        public AddAuditEventCommandHandler(RenovationDbContext context)
        {
            _dbContext = context;
        }

        public async Task<ResultDto> Handle(CommandModel command)
        {
            using var connection = _dbContext.CreateConnection();
            const string sqlQuery = SqlQuery.EventAuditInsert;

            var dateUpdatedValue = command.Keys.TryGetValue("dateUpdated", out var dateUpdatedStr) && !string.IsNullOrWhiteSpace(dateUpdatedStr)
                ? DateTime.Parse(dateUpdatedStr)
                : (DateTime?)null;

            var result = await connection.ExecuteAsync(sqlQuery, new AuditEventModel
            {
                AuditId = Guid.Parse(command.Keys["auditId"]),
                EventId = Guid.Parse(command.Keys["eventId"]),
                EventName = command.Keys["eventName"],
                DateStarted = DateTime.Parse(command.Keys["dateStarted"]),
                DateUpdated = dateUpdatedValue,
                Status = command.Keys["status"],
                ErrorMessage = command.Keys.ContainsKey("errorMessage") ?
                command.Keys["errorMessage"] : null
            });
            return new ResultDto
            {
                AuditMessages = ["Audit Event successful"],
                IsSuccess = result > 0
            };
        }
    }
}
