using System.Data.Common;


namespace BakeryInventorySystem.Shared;

#region Related declarations

public interface IDatabaseConnections
{
    DbConnection CreateConnection(string connectionString = null);
}

public sealed class DatabaseConnections : IDatabaseConnections
{
    public DbConnection CreateConnection(string connectionString = null) => new System.Data.OleDb.OleDbConnection(
        connectionString ?? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + System.IO.Path.Combine(
        System.AppContext.BaseDirectory,
        "dbBakeshop.accdb") + ";JET OLEDB:Database Password=admin1234"));
}

#endregion
