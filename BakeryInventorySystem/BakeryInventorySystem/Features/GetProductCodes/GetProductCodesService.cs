using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetProductCodes;

public sealed class GetProductCodesService(IDatabaseConnections connections)
{
    public Result<GetProductCodesResponse> Execute(GetProductCodesRequest request)
    {
        #region Get Product Codes

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT PROCODE FROM tblProductInfo");

            return Result<GetProductCodesResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetProductCodesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetProductCodesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
