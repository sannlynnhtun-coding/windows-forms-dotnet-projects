using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.CreateTax;

public sealed class CreateTaxService(IDatabaseConnections connections)
{
    public Result<CreateTaxResponse> Execute(CreateTaxRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.TAXID, out var valueTAXID))
            return Result<CreateTaxResponse>.ValidationError("Enter a valid taxid.");

        if (request.TAXNAME.IsNullOrEmpty())
            return Result<CreateTaxResponse>.ValidationError("Enter a name.");

        if (!decimal.TryParse(request.TAXPER, out var valueTAXPER))
            return Result<CreateTaxResponse>.ValidationError("Enter a valid taxper.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "INSERT INTO Tax(TAXID,TAXNAME,TAXATIONTYPE,TAXPER) VALUES(@TAXID,@TAXNAME,@TAXATIONTYPE,@TAXPER)",
                ("@TAXID", valueTAXID),
                ("@TAXNAME", request.TAXNAME),
                ("@TAXATIONTYPE", request.TAXATIONTYPE),
                ("@TAXPER", valueTAXPER));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateTaxResponse>.NotFoundError("Record not found.");

            return Result<CreateTaxResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateTaxResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateTaxResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
