using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

public sealed class CustomerAccountsDeleteCustomerAccountService(IDatabaseConnections connections)
{
    public Result<DeleteCustomerAccountResponse> DeleteCustomerAccount(DeleteCustomerAccountRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.ACCOUNTID, out var valueACCOUNTID))
            return Result<DeleteCustomerAccountResponse>.ValidationError("Enter a valid accountid.");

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
                return Result<DeleteCustomerAccountResponse>.NotFoundError("Record not found.");

            return Result<DeleteCustomerAccountResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<DeleteCustomerAccountResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteCustomerAccountResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
