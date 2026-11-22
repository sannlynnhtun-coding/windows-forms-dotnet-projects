using System;
using System.Linq;
using System.Data.Entity;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Sales.Checkout;

public sealed class CheckoutRecordCafeSaleService(Func<Database1Entities> createContext)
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
            using var context = createContext();
            using var transaction = context.Database.BeginTransaction();
            var ids = request.Items.Select(item => item.ProductId).Distinct().ToList();

            if (context.tblProduct.Count(product => ids.Contains(product.productId)) != ids.Count)
                return Result<RecordCafeSaleResponse>.NotFoundError("An ordered product no longer exists.");

            var sale = new tblTransaction
            {
                transactionDate = DateTime.Now
            };

            foreach (var item in request.Items)
                sale.tblTransactionItem.Add(
                    new tblTransactionItem
                    {
                        productId = item.ProductId
                    });

            context.tblTransaction.Add(sale);

            context.SaveChanges();

            transaction.Commit();

            return Result<RecordCafeSaleResponse>.Success(new(sale.transactionId));
        }
        catch (Exception ex)
        {
            return Result<RecordCafeSaleResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
