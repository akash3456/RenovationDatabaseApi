using PortableCode.Exceptions;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Factories
{
    public class SQLCommandHandlerFactory : ISQLCommandHandlerFactory
    {
        private readonly IEnumerable<ISQLCommandHandler> _commands;

        public SQLCommandHandlerFactory(IEnumerable<ISQLCommandHandler> commands)
        {
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));
        }

        public ISQLCommandHandler GetCommandHandler(string commandName)
        {
            var getCommand = _commands.Where(c => c.CommandName == commandName).FirstOrDefault();
            if (getCommand == null)
                throw new CommandHandlerNotFoundException($"Command not found {commandName}");
            return getCommand;
        }
    }
}
