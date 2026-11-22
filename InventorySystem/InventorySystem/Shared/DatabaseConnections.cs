using System.Data.Common;


namespace InventorySystem.Shared;

#region Related declarations

public interface IDatabaseConnections
{
    DbConnection CreateConnection(string connectionString = null);
}

public sealed class DatabaseConnections : IDatabaseConnections
{
    public DbConnection CreateConnection(string connectionString = null) => new MySql.Data.MySqlClient.MySqlConnection(
        connectionString ?? "server=localhost;user id=root;database=db_inventory;sslMode=Disabled");
}

#endregion
