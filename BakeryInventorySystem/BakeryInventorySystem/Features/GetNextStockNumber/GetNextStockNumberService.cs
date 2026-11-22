using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetNextStockNumber;

public sealed class GetNextStockNumberService(IDatabaseConnections connections)
{
    public Result<GetNextStockNumberResponse> Execute(GetNextStockNumberRequest request)
    {
        #region Get Next Stock Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "SELECT (STARTNUM & CStr(INCNUM)) FROM tblAutoNumber WHERE ID=1");
            var value = command.ExecuteScalar();

            if (value is null)
                return Result<GetNextStockNumberResponse>.NotFoundError("Number sequence missing.");

            return Result<GetNextStockNumberResponse>.Success(new(Convert.ToString(value)));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextStockNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextStockNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
