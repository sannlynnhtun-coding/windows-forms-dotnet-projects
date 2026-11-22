using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Units;

public sealed class UnitsGetUnitEditorService(IDatabaseConnections connections)
{
    public Result<GetUnitEditorResponse> GetUnitEditor(GetUnitEditorRequest request)
    {
        #region Get Unit Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = connection.CreateSqlCommand(null, "SELECT MAX(UNITID) FROM Unit");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = connection.ReadTable("SELECT UNITID,UNITNAME FROM Unit");

            return Result<GetUnitEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetUnitEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUnitEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
