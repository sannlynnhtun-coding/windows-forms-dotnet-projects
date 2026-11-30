using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetProductDetailsService(IDatabaseConnections connections)
{
    public Result<GetProductDetailsResponse> GetProductDetails(GetProductDetailsRequest request)
    {
        #region Get Product Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT * FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code));

            if (table.Rows.Count == 0)
                return Result<GetProductDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetProductDetailsResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
