using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Shared.StockLookups;

public sealed class StockLookupsGetNextStockNumberService(IDatabaseConnections connections)
{
    public Result<GetNextStockNumberResponse> GetNextStockNumber(GetNextStockNumberRequest request)
    {
        #region Get Next Stock Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "SELECT (STARTNUM || CAST(INCNUM AS TEXT)) FROM tblAutoNumber WHERE ID=1");
            var value = connection.ExecuteScalar(command);

            if (value is null)
                return Result<GetNextStockNumberResponse>.NotFoundError("Number sequence missing.");

            return Result<GetNextStockNumberResponse>.Success(new(Convert.ToString(value)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
