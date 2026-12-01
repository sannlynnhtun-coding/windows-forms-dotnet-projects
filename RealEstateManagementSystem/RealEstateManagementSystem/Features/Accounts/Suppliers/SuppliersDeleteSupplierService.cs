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

            var command = connection.Sql(
                null,
                "DELETE FROM Account WHERE ACCOUNTID=@ACCOUNTID",
                ("@ACCOUNTID", valueACCOUNTID));

            if (connection.Execute(command) == 0)
                return Result<DeleteSupplierResponse>.NotFoundError("Record not found.");

            return Result<DeleteSupplierResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
