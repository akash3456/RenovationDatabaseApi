using PortableCode.Models;

namespace RenovationDatabaseApi.Interfaces
{
    public interface ISQLCommandHandler
    {
        string CommandName { get; set; }

        DateTime QueryDate { get; set; }

        Task<ResultDto> Handle(CommandModel command);
    }
}
