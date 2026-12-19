using PortableCode.Models;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Commands
{
    public class AddSupplierCommandHandler : ISQLCommandHandler
    {
        public string CommandName { get; set; } = nameof(PortableCode.Models.CommandName.AddSupplierCommandHandler);
        public DateTime QueryDate { get; set; } = DateTime.Now;

        public Task<ResultDto> Handle(CommandModel command)
        {
            throw new NotImplementedException();
        }
    }
}
