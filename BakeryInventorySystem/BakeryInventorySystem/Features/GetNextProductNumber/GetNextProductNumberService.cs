using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetNextProductNumber;

public sealed class GetNextProductNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextProductNumberResponse> Execute(GetNextProductNumberRequest request)
    {
        #region Get Next Product Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "SELECT (STARTNUM & CStr(INCNUM)) FROM tblAutoNumber WHERE ID=2");
            var value = command.ExecuteScalar();

            if (value is null)
                return Result<GetNextProductNumberResponse>.NotFoundError("Number sequence missing.");

            return Result<GetNextProductNumberResponse>.Success(
                new(
                clock.GetLocalNow().Year.ToString() + Convert.ToString(
                value)));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextProductNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextProductNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
