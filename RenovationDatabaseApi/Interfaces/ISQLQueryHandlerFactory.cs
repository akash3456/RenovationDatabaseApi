namespace RenovationDatabaseApi.Interfaces
{
    public interface ISQLQueryHandlerFactory
    {
        ISQLQueryHandler GetQueryHandler(string name);
    }
}
