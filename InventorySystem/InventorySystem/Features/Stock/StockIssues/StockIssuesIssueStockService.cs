using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockIssues;

public sealed class StockIssuesIssueStockService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<IssueStockResponse> IssueStock(IssueStockRequest request)
    {
        #region Validate input

        if (request.CustomerId.IsNullOrEmpty() || request.Lines is null || request.Lines.Count == 0)
            return Result<IssueStockResponse>.ValidationError("Select a customer and at least one item.");

        if (request.Lines.Any(l => l.ItemId.IsNullOrEmpty() || l.Quantity <= 0))
            return Result<IssueStockResponse>.ValidationError("Enter positive whole quantities.");

        if (request.Lines.Select(l => l.ItemId).Distinct().Count() != request.Lines.Count)
            return Result<IssueStockResponse>.DuplicateRecordError("An item appears twice.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblperson WHERE SUPLIERCUSTOMERID=@id AND TYPE='Customer'",
                ("@id", request.CustomerId))) == 0)
                return Result<IssueStockResponse>.NotFoundError("Customer not found.");

            string id;

            {
                var sequence = connection.Sql(
                transaction,
                "SELECT STRT || `END` FROM tblautonumber WHERE ID=5");
                var value = connection.ExecuteScalar(sequence);

                if (value is null)
                    return Result<IssueStockResponse>.NotFoundError("Stock-out sequence is missing.");

                id = Convert.ToString(value);
            }

            foreach (var line in request.Lines)
            {
                decimal price;

                using (var reader = connection.ExecuteReader(
                    connection.Sql(
                    transaction,
                    "SELECT PRICE,QTY FROM tblitems WHERE ITEMID=@id",
                    ("@id", line.ItemId))))
                {
                    if (!reader.Read())
                        return Result<IssueStockResponse>.NotFoundError("Item not found: " + line.ItemId);

                    price = Convert.ToDecimal(reader[0]);

                    if (Convert.ToInt32(reader[1]) < line.Quantity)
                        return Result<IssueStockResponse>.ValidationError(
                            "Insufficient available stock: " + line.ItemId);
                }

                connection.Execute(
                    connection.Sql(
                    transaction,
                    "INSERT INTO tblstock_in_out(TRANSACTIONNUMBER,ITEMID,TRANSACTIONDATE,QTY,TOTALPRICE,SUPLIERCUSTOMERID,REMARKS) VALUES(@transaction,@id,@date,@qty,@total,@customer,'StockOut')",
                    ("@transaction", id),
                    ("@id", line.ItemId),
                    ("@date", clock.GetLocalNow().Date),
                    ("@qty", line.Quantity),
                    ("@total", checked(price * line.Quantity)),
                    ("@customer", request.CustomerId)));

                connection.Execute(
                    connection.Sql(
                    transaction,
                    "UPDATE tblitems SET QTY=QTY-@qty WHERE ITEMID=@id",
                    ("@qty", line.Quantity),
                    ("@id", line.ItemId)));
            }

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tbltransaction(TRANSACTIONNUMBER,TRANSACTIONDATE,TYPE,SUPLIERCUSTOMERID) VALUES(@id,@date,'StockOut',@customer)",
                ("@id", id),
                ("@date", clock.GetLocalNow().Date),
                ("@customer", request.CustomerId)));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblautonumber SET `END`=`END`+`INCREMENT` WHERE ID=5"));

            transaction.Commit();

            return Result<IssueStockResponse>.Success(new(id), "Stock issued.");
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
