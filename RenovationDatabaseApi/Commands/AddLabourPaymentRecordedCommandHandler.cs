using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationDatabaseApi.Commands
{
    public class AddLabourPaymentRecordedCommandHandler(RenovationDbContext renovationDb) : ISQLCommandHandler
    {
        private readonly RenovationDbContext renovationDb = renovationDb;
        public string CommandName { get; set; } = nameof(AddLabourPaymentRecordedCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        public async Task<ResultDto> Handle(CommandModel command)
        {
            // Implement the logic to handle the command and add a labour payment record to the database.
            // This is a placeholder implementation. You should replace it with your actual database logic.
            if (!command.Keys.TryGetValue("id", out var id) ||
                !command.Keys.TryGetValue("description", out var description) ||
                !command.Keys.TryGetValue("roomId", out var roomId) ||
                !command.Keys.TryGetValue("fullyPaid", out var fullyPaid) ||
                !command.Keys.TryGetValue("createdAt", out var createdAt)||
                !command.Keys.TryGetValue("agreedCost", out var agreedCost))
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Missing required keys in the command."
                };
            }

            //construct sql query.
            using var sqlConnection = renovationDb.CreateConnection();
            const string sqlQuery = SqlQuery.AddLabourJob;

            var result = await sqlConnection.ExecuteAsync(sqlQuery, new LabourJob
            {
                Id = Guid.Parse(id),
                RoomId = int.Parse(roomId),
                FullyPaid = false,
                Description = description,
                CreatedAt = DateTime.Parse(createdAt), 
                AgreedCost = double.Parse(agreedCost)
            });

            return new ResultDto
            {
                IsSuccess = true,
                Message = "Labour payment recorded successfully."
            };
        }
    }
}
