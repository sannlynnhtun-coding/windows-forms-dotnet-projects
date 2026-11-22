using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

public sealed class SuppliersDeleteSupplierService(IDatabaseConnections connections)
{
    public Result<DeleteSupplierResponse> DeleteSupplier(DeleteSupplierRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.ACCOUNTID, out var valueACCOUNTID))
            return Result<DeleteSupplierResponse>.ValidationError("Enter a valid accountid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM Account WHERE ACCOUNTID=@ACCOUNTID",
                ("@ACCOUNTID", valueACCOUNTID));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteSupplierResponse>.NotFoundError("Record not found.");

            return Result<DeleteSupplierResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<DeleteSupplierResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteSupplierResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
