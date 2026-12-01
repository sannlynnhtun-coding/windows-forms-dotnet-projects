using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Items;

public sealed class ItemsReceiveStockService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<ReceiveStockResponse> ReceiveStock(ReceiveStockRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Description.IsNullOrEmpty()
            || request.Category.IsNullOrEmpty()
            || request.Unit.IsNullOrEmpty())
            return Result<ReceiveStockResponse>.ValidationError("Complete all required fields.");

        if (!decimal.TryParse(request.Price, out var price) || price < 0 || !int.TryParse(request.Quantity, out var qty)
            || qty <= 0)
            return Result<ReceiveStockResponse>.ValidationError("Enter a valid price and positive whole quantity.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string id = request.Id;
            bool creating = id.IsNullOrEmpty();

            if (creating)
            {
                var seq = connection.Sql(
                    transaction,
                    "SELECT STRT || `END` FROM tblautonumber WHERE DESCRIPTION=@category",
                    ("@category", request.Category));
                var value = connection.ExecuteScalar(seq);

                if (value is null)
                    return Result<ReceiveStockResponse>.NotFoundError("Category number sequence is missing.");

                id = Convert.ToString(value);

                var add = connection.Sql(
                    transaction,
                    "INSERT INTO tblitems(ITEMID,NAME,DESCRIPTION,TYPE,PRICE,QTY,UNIT) VALUES(@id,@name,@description,@category,@price,@qty,@unit)",
                    ("@id", id),
                    ("@name", request.Name),
                    ("@description", request.Description),
                    ("@category", request.Category),
                    ("@price", price),
                    ("@qty", qty),
                    ("@unit", request.Unit));

                connection.Execute(add);

                var advance = connection.Sql(
                    transaction,
                    "UPDATE tblautonumber SET `END`=`END`+`INCREMENT` WHERE DESCRIPTION=@category",
                    ("@category", request.Category));

                connection.Execute(advance);
            }
            else
            {
                var update = connection.Sql(
                    transaction,
                    "UPDATE tblitems SET QTY=QTY+@qty WHERE ITEMID=@id",
                    ("@qty", qty),
                    ("@id", id));

                if (connection.Execute(update) == 0)
                    return Result<ReceiveStockResponse>.NotFoundError("Item not found.");
            }

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblstock_in_out(TRANSACTIONNUMBER,ITEMID,QTY,TRANSACTIONDATE,TOTALPRICE,SUPLIERCUSTOMERID,REMARKS) VALUES('',@id,@qty,@date,@price,'','StockIn')",
                ("@id", id),
                ("@qty", qty),
                ("@date", clock.GetLocalNow().Date),
                ("@price", price)));

            transaction.Commit();

            return Result<ReceiveStockResponse>.Success(new(id), "Stock received.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<ReceiveStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<ReceiveStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
