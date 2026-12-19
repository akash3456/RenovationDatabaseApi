namespace RenovationDatabaseApi.Interfaces
{
    public interface ISQLCommandHandlerFactory
    {
        ISQLCommandHandler GetCommandHandler(string commandName);
    }
}
