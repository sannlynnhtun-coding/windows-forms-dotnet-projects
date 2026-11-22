using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetUnits;

public sealed class GetUnitsService(IDatabaseConnections connections)
{
    public Result<GetUnitsResponse> Execute(GetUnitsRequest request)
    {
        #region Get Units

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT ID,DESCRIPTION AS Unit FROM tblsettings WHERE PARA='Unit'");

            return Result<GetUnitsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetUnitsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUnitsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
