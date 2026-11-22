using System.Data.Common;


namespace HumanResourceManagementSystem.Shared;

#region Related declarations

public interface IDatabaseConnections
{
    DbConnection CreateConnection(string connectionString = null);
}

public sealed class DatabaseConnections : IDatabaseConnections
{
    public DbConnection CreateConnection(string connectionString = null) => new Microsoft.Data.SqlClient.SqlConnection(
        connectionString ?? "Data Source=NUWAN\\SQLEXPRESS;Initial Catalog=HRMS_DB;Integrated Security=True;Encrypt=Optional");
}

#endregion
