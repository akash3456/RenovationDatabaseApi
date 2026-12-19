using PortableCode.Exceptions;
using RenovationDatabaseApi.Interfaces;

namespace RenovationDatabaseApi.Factories
{
    public class SQLQueryHandlerFactory : ISQLQueryHandlerFactory
    {
        private readonly IEnumerable<ISQLQueryHandler> _queries;

        public SQLQueryHandlerFactory(IEnumerable<ISQLQueryHandler> queries)
        {
            _queries = queries;
        }

        public ISQLQueryHandler GetQueryHandler(string name)
        {
            var queryHandler = _queries.FirstOrDefault(q => q.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (queryHandler == null)
            {
                throw new QueryHandlerNotFoundException($"No query handler found for name: {name}");
            }
            return queryHandler;
        }
    }
}
