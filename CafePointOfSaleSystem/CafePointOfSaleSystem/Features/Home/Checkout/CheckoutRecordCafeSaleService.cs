using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Sales.Checkout;

public sealed class CheckoutRecordCafeSaleService(IDatabaseConnections connections)
{
    public Result<RecordCafeSaleResponse> RecordCafeSale(RecordCafeSaleRequest request)
    {
        #region Validate input

        if (request.Items == null || request.Items.Count == 0 || request.Items.Any(item => item.ProductId <= 0))
            return Result<RecordCafeSaleResponse>.InvalidDataError("Nothing to pay!");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();
            var ids = request.Items.Select(item => item.ProductId).Distinct().ToArray();

            if (connection.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM tblProduct WHERE productId IN @Ids",
                new
                {
                    Ids = ids
                },
                transaction) != ids.Length)
                return Result<RecordCafeSaleResponse>.NotFoundError("An ordered product no longer exists.");

            var id = connection.ExecuteScalar<int>(
                "INSERT INTO tblTransaction (transactionDate) VALUES (@Date) RETURNING transactionId",
                new
                {
                    Date = DateTime.Now
                },
                transaction);

            connection.Execute(
                "INSERT INTO tblTransactionItem (transactionId, productId) VALUES (@TransactionId, @ProductId)",
                request.Items.Select(
                    item => new
                    {
                        TransactionId = id,
                        item.ProductId
                    }),
                transaction);

            transaction.Commit();

            return Result<RecordCafeSaleResponse>.Success(new(id));
        }
        catch (Exception ex)
        {
            return Result<RecordCafeSaleResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
