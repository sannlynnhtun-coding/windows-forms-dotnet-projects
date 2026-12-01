using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Taxes;

public sealed class TaxesUpdateTaxService(IDatabaseConnections connections)
{
    public Result<UpdateTaxResponse> UpdateTax(UpdateTaxRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.TAXID, out var valueTAXID))
            return Result<UpdateTaxResponse>.ValidationError("Enter a valid taxid.");

        if (request.TAXNAME.IsNullOrEmpty())
            return Result<UpdateTaxResponse>.ValidationError("Enter a name.");

        if (!decimal.TryParse(request.TAXPER, out var valueTAXPER))
            return Result<UpdateTaxResponse>.ValidationError("Enter a valid taxper.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE Tax SET TAXNAME=@TAXNAME,TAXATIONTYPE=@TAXATIONTYPE,TAXPER=@TAXPER WHERE TAXID=@TAXID",
                ("@TAXID", valueTAXID),
                ("@TAXNAME", request.TAXNAME),
                ("@TAXATIONTYPE", request.TAXATIONTYPE),
                ("@TAXPER", valueTAXPER));

            if (connection.Execute(command) == 0)
                return Result<UpdateTaxResponse>.NotFoundError("Record not found.");

            return Result<UpdateTaxResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateTaxResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateTaxResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
