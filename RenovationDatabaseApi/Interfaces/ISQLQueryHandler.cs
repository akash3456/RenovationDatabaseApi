using PortableCode.Models;

namespace RenovationDatabaseApi.Interfaces
{
    public interface ISQLQueryHandler
    {
        string Name { get; set; }

        DateTime QueryDate { get; set; }

        Task<ResultDto> Handle(QueryModel queryModel);
    }
}
