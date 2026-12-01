using System.Data.Common;


namespace RealEstateManagementSystem.Shared;

#region Related declarations

public interface IDatabaseConnections
{
    DbConnection CreateConnection(string connectionString = null);
}

public sealed class DatabaseConnections : IDatabaseConnections
{
    public DbConnection CreateConnection(string connectionString = null) => TursoDatabase.TursoDb.CreateConnection(
        connectionString);
}

#endregion
