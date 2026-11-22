using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetProductDetails;

public sealed class GetProductDetailsService(IDatabaseConnections connections)
{
    public Result<GetProductDetailsResponse> Execute(GetProductDetailsRequest request)
    {
        #region Get Product Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT * FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code));

            if (table.Rows.Count == 0)
                return Result<GetProductDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetProductDetailsResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetProductDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetProductDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
