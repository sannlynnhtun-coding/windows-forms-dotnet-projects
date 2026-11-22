using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetNextSaleInvoiceNumber;

public sealed class GetNextSaleInvoiceNumberService(IDatabaseConnections connections)
{
    public Result<GetNextSaleInvoiceNumberResponse> Execute(GetNextSaleInvoiceNumberRequest request)
    {
        #region Get Next Sale Invoice Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextSaleInvoiceNumberResponse>.Success(
                new(
                RecordNumbers.Next(
                connection,
                null,
                "SaleMaster",
                "SALEMASTERID")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
