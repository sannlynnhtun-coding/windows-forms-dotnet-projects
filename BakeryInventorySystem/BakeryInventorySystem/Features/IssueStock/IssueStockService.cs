using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.IssueStock;

public sealed class IssueStockService(IDatabaseConnections connections)
{
    public Result<IssueStockResponse> Execute(IssueStockRequest request)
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

            using (var reserve = Sql.Command(
                connection,
                transaction,
                "UPDATE tblAutoNumber SET INCNUM=INCNUM+1 WHERE ID=1"))
                if (reserve.ExecuteNonQuery() == 0)
                    return Result<IssueStockResponse>.NotFoundError("Stock sequence missing.");

            string number;

            using (var sequence = Sql.Command(
                connection,
                transaction,
                "SELECT (STARTNUM & CStr(INCNUM-1)) FROM tblAutoNumber WHERE ID=1"))
                number = Convert.ToString(sequence.ExecuteScalar());

            decimal price;

            using (var product = Sql.Command(
                connection,
                transaction,
                "SELECT PROPRICE FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code)))
            {
                var value = product.ExecuteScalar();

                if (value is null)
                    return Result<IssueStockResponse>.NotFoundError("Product not found.");

                price = Convert.ToDecimal(value);
            }

            using (var update = Sql.Command(
                connection,
                transaction,
                "UPDATE tblProductInfo SET PROQTY=PROQTY-@qty WHERE PROCODE=@code AND PROQTY>=@qty",
                ("@qty", quantity),
                ("@code", request.Code)))
                if (update.ExecuteNonQuery() == 0)
                    return Result<IssueStockResponse>.ValidationError("Insufficient available stock.");

            using (var insert = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblStockOut(TRANSNUM,PROCODE,DATEOUT,OUTQTY,OUTTOTPRICE,OUTUNIT) VALUES(@number,@code,@date,@qty,@total,@unit)",
                ("@number", number),
                ("@code", request.Code),
                ("@date", request.Date),
                ("@qty", quantity),
                ("@total", checked(price * quantity)),
                ("@unit", request.Unit)))
                insert.ExecuteNonQuery();

            transaction.Commit();

            return Result<IssueStockResponse>.Success(new(number), "Stock recorded.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
