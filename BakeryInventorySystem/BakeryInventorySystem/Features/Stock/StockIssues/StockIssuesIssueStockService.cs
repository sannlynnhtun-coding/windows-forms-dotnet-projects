using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Stock.StockIssues;

public sealed class StockIssuesIssueStockService(IDatabaseConnections connections)
{
    public Result<IssueStockResponse> IssueStock(IssueStockRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty())
            return Result<IssueStockResponse>.ValidationError("Complete all required fields.");

        if (!int.TryParse(request.Quantity, out var quantity) || quantity <= 0)
            return Result<IssueStockResponse>.ValidationError("Enter a positive whole quantity.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            if (connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblAutoNumber SET INCNUM=INCNUM+1 WHERE ID=1")) == 0)
                return Result<IssueStockResponse>.NotFoundError("Stock sequence missing.");

            string number;
            number = Convert.ToString(
                connection.ExecuteScalar(
                connection.Sql(
                transaction,
                "SELECT (STARTNUM || CAST(INCNUM-1 AS TEXT)) FROM tblAutoNumber WHERE ID=1")));

            decimal price;

            {
                var product = connection.Sql(
                transaction,
                "SELECT PROPRICE FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code));
                var value = connection.ExecuteScalar(product);

                if (value is null)
                    return Result<IssueStockResponse>.NotFoundError("Product not found.");

                price = Convert.ToDecimal(value);
            }

            if (connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblProductInfo SET PROQTY=PROQTY-@qty WHERE PROCODE=@code AND PROQTY>=@qty",
                ("@qty", quantity),
                ("@code", request.Code))) == 0)
                return Result<IssueStockResponse>.ValidationError("Insufficient available stock.");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblStockOut(TRANSNUM,PROCODE,DATEOUT,OUTQTY,OUTTOTPRICE,OUTUNIT) VALUES(@number,@code,@date,@qty,@total,@unit)",
                ("@number", number),
                ("@code", request.Code),
                ("@date", request.Date),
                ("@qty", quantity),
                ("@total", checked(price * quantity)),
                ("@unit", request.Unit)));

            transaction.Commit();

            return Result<IssueStockResponse>.Success(new(number), "Stock recorded.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<IssueStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<IssueStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
