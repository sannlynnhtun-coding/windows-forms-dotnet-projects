using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Taxes;

public sealed class TaxesDeleteTaxService(IDatabaseConnections connections)
{
    public Result<DeleteTaxResponse> DeleteTax(DeleteTaxRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.TAXID, out var valueTAXID))
            return Result<DeleteTaxResponse>.ValidationError("Enter a valid taxid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM Tax WHERE TAXID=@TAXID",
                ("@TAXID", valueTAXID));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteTaxResponse>.NotFoundError("Record not found.");

            return Result<DeleteTaxResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<DeleteTaxResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteTaxResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
