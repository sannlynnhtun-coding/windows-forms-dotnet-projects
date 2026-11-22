using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetStockIssues;

public sealed class GetStockIssuesService(IDatabaseConnections connections)
{
    public Result<GetStockIssuesResponse> Execute(GetStockIssuesRequest request)
    {
        #region Get Stock Issues

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                " SELECT TRANSNUM AS [Transaction#],P.PROCODE as [ProductCode], PRONAME AS [Product], CATEGORY AS [Category],DATEOUT AS  [TransactionDate],OUTQTY AS [Quantity],OUTTOTPRICE AS [Price]  FROM tblStockOut as O, tblProductInfo AS P   WHERE P.PROCODE=O.PROCODE  AND (PRONAME + ' ' + PRODESC + ' ' + CATEGORY) LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetStockIssuesResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetStockIssuesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockIssuesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
