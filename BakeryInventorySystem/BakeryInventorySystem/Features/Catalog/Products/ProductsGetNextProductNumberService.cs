using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Catalog.Products;

public sealed class ProductsGetNextProductNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextProductNumberResponse> GetNextProductNumber(GetNextProductNumberRequest request)
    {
        #region Get Next Product Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "SELECT (STARTNUM || CAST(INCNUM AS TEXT)) FROM tblAutoNumber WHERE ID=2");
            var value = connection.ExecuteScalar(command);

            if (value is null)
                return Result<GetNextProductNumberResponse>.NotFoundError("Number sequence missing.");

            return Result<GetNextProductNumberResponse>.Success(
                new(
                clock.GetLocalNow().Year.ToString() + Convert.ToString(
                value)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
