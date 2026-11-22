using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;

public sealed class PurchaseInvoicesGetNextPurchaseInvoiceNumberService(IDatabaseConnections connections)
{
    public Result<GetNextPurchaseInvoiceNumberResponse> GetNextPurchaseInvoiceNumber(
        GetNextPurchaseInvoiceNumberRequest request)
    {
        #region Get Next Purchase Invoice Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextPurchaseInvoiceNumberResponse>.Success(
                new(
                connection.NextRecordNumber(
                null,
                "PurchaseMaster",
                "PURCHASEMASTERID")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextPurchaseInvoiceNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextPurchaseInvoiceNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
