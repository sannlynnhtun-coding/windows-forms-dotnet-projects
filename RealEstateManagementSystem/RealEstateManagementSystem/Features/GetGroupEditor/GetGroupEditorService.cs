using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetGroupEditor;

public sealed class GetGroupEditorService(IDatabaseConnections connections)
{
    public Result<GetGroupEditorResponse> Execute(GetGroupEditorRequest request)
    {
        #region Get Group Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = Sql.Command(connection, null, "SELECT MAX(GROUPID) FROM ProductGroup");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = Sql.Read(connection, "SELECT GROUPID,GROUPNAME FROM ProductGroup");

            return Result<GetGroupEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetGroupEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetGroupEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
