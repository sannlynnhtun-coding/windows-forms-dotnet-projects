using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.GetPositions;

public sealed class GetPositionsService(IDatabaseConnections connections)
{
    public Result<GetPositionsResponse> Execute(GetPositionsRequest request)
    {
        #region Get Positions

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT ID,DESCRIPTION AS Position FROM tblsettings WHERE FORTHE='Position'");

            return Result<GetPositionsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetPositionsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPositionsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
