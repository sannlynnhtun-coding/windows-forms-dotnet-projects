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

            var command = connection.Sql(
                null,
                "DELETE FROM Tax WHERE TAXID=@TAXID",
                ("@TAXID", valueTAXID));

            if (connection.Execute(command) == 0)
                return Result<DeleteTaxResponse>.NotFoundError("Record not found.");

            return Result<DeleteTaxResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
