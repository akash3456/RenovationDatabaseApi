using PortableCode.Models;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Commands
{
    public class AddContractCommandHandler : ISQLCommandHandler
    {
        public string CommandName { get; set; } = nameof(AddContractCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        private readonly RenovationDbContext dbContext;

        public Task<ResultDto> Handle(CommandModel command)
        {
            throw new NotImplementedException();
        }
    }
}
