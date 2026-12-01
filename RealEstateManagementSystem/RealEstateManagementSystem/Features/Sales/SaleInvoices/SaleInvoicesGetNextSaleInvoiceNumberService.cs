using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Sales.SaleInvoices;

public sealed class SaleInvoicesGetNextSaleInvoiceNumberService(IDatabaseConnections connections)
{
    public Result<GetNextSaleInvoiceNumberResponse> GetNextSaleInvoiceNumber(GetNextSaleInvoiceNumberRequest request)
    {
        #region Get Next Sale Invoice Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextSaleInvoiceNumberResponse>.Success(
                new(
                connection.NextRecordNumber(
                null,
                "SaleMaster",
                "SALEMASTERID")));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetNextSaleInvoiceNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextSaleInvoiceNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
