using MySqlConnector;
using System.Data.Common;

namespace DataBaseConnect{
    public static class DatabaseConector
    {
        public static DbConnection DbConnect(string connectionString) => new MySqlConnection(connectionString);
    }
}