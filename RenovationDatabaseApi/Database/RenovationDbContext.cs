using Microsoft.Data.SqlClient;
using System.Data;

namespace RenovationDatabaseApi.Database
{
    public class RenovationDbContext(IConfiguration config)
    {
        private readonly string _connectionString = config.GetConnectionString("DatabaseConfig") ?? throw new NullReferenceException();

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        } 
    }
}
