using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.ReturnStock;

public sealed class ReturnStockService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<ReturnStockResponse> Execute(ReturnStockRequest request)
    {
        #region Validate input

        if (request.TransactionId.IsNullOrEmpty() || request.Lines is null || request.Lines.Count == 0)
            return Result<ReturnStockResponse>.ValidationError("Select a transaction and at least one item.");

        if (request.Lines.Any(l => l.StockOutId.IsNullOrEmpty() || l.Quantity <= 0))
            return Result<ReturnStockResponse>.ValidationError("Enter positive whole quantities.");

        if (request.Lines.Select(l => l.StockOutId).Distinct().Count() != request.Lines.Count)
            return Result<ReturnStockResponse>.DuplicateRecordError("A return line appears twice.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string id;

            using (var seq = Sql.Command(
                connection,
                transaction,
                "SELECT CONCAT(STRT,END) FROM tblautonumber WHERE ID=6 FOR UPDATE"))
            {
                var value = seq.ExecuteScalar();

                if (value is null)
                    return Result<ReturnStockResponse>.NotFoundError("Return sequence is missing.");

                id = Convert.ToString(value);
            }

            string customer = null;

            foreach (var line in request.Lines)
            {
                string itemId;
                decimal total;
                int remaining;

                using (var get = Sql.Command(
                    connection,
                    transaction,
                    "SELECT ITEMID,QTY,TOTALPRICE,SUPLIERCUSTOMERID FROM tblstock_in_out WHERE STOCKOUTID=@line AND TRANSACTIONNUMBER=@transaction AND REMARKS='StockOut' FOR UPDATE",
                    ("@line", line.StockOutId),
                    ("@transaction", request.TransactionId)))
                using (var reader = get.ExecuteReader())
                {
                    if (!reader.Read())
                        return Result<ReturnStockResponse>.NotFoundError("Stock-out line not found.");

                    itemId = Convert.ToString(reader[0]);

                    remaining = Convert.ToInt32(reader[1]);

                    total = Convert.ToDecimal(reader[2]);

                    string owner = Convert.ToString(reader[3]);

                    if (customer is not null && customer != owner)
                        return Result<ReturnStockResponse>.InvalidDataError("Transaction contains different customers.");

                    customer = owner;
                }

                if (line.Quantity > remaining || remaining <= 0)
                    return Result<ReturnStockResponse>.ValidationError("Return exceeds outstanding quantity.");

                decimal refund = checked(total / remaining * line.Quantity);

                using (var add = Sql.Command(
                    connection,
                    transaction,
                    "INSERT INTO tblstock_return(STOCKRETURNNUMBER,ITEMID,RETURNDATE,QTY,TOTALPRICE,OWNER_CUS_ID) VALUES(@return,@item,@date,@qty,@total,@customer)",
                    ("@return", id),
                    ("@item", itemId),
                    ("@date", clock.GetLocalNow().Date),
                    ("@qty", line.Quantity),
                    ("@total", refund),
                    ("@customer", customer)))
                    add.ExecuteNonQuery();

                using (var stock = Sql.Command(
                    connection,
                    transaction,
                    "UPDATE tblitems SET QTY=QTY+@qty WHERE ITEMID=@id",
                    ("@qty", line.Quantity),
                    ("@id", itemId)))
                    if (stock.ExecuteNonQuery() == 0)
                        return Result<ReturnStockResponse>.NotFoundError("The inventory item no longer exists.");

                using (var remainingLine = Sql.Command(
                    connection,
                    transaction,
                    "UPDATE tblstock_in_out SET QTY=QTY-@qty,TOTALPRICE=TOTALPRICE-@total WHERE STOCKOUTID=@id",
                    ("@qty", line.Quantity),
                    ("@total", refund),
                    ("@id", line.StockOutId)))
                    remainingLine.ExecuteNonQuery();
            }

            using (var header = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tbltransaction(TRANSACTIONNUMBER,TRANSACTIONDATE,TYPE,SUPLIERCUSTOMERID) VALUES(@id,@date,'Returned',@customer)",
                ("@id", request.TransactionId),
                ("@date", clock.GetLocalNow().Date),
                ("@customer", customer)))
                header.ExecuteNonQuery();

            using (var advance = Sql.Command(
                connection,
                transaction,
                "UPDATE tblautonumber SET END=END+INCREMENT WHERE ID=6"))
                advance.ExecuteNonQuery();

            transaction.Commit();

            return Result<ReturnStockResponse>.Success(new(id), "Stock returned.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<ReturnStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<ReturnStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
