using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

public sealed class CustomerAccountsUpdateCustomerAccountService(IDatabaseConnections connections)
{
    public Result<UpdateCustomerAccountResponse> UpdateCustomerAccount(UpdateCustomerAccountRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.ACCOUNTID, out var valueACCOUNTID))
            return Result<UpdateCustomerAccountResponse>.ValidationError("Enter a valid accountid.");

        if (request.ACCOUNTNAME.IsNullOrEmpty())
            return Result<UpdateCustomerAccountResponse>.ValidationError("Enter a name.");

        if (!int.TryParse(request.OPBAL, out var valueOPBAL))
            return Result<UpdateCustomerAccountResponse>.ValidationError("Enter a valid opbal.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Account SET ACCOUNTNAME=@ACCOUNTNAME,ADDRESS=@ADDRESS,PHONE=@PHONE,EMAIL=@EMAIL,EXTRA=@EXTRA,EXTRA1=@EXTRA1,OPBAL=@OPBAL,DC=@DC WHERE ACCOUNTID=@ACCOUNTID",
                ("@ACCOUNTID", valueACCOUNTID),
                ("@ACCOUNTNAME", request.ACCOUNTNAME),
                ("@ADDRESS", request.ADDRESS),
                ("@PHONE", request.PHONE),
                ("@EMAIL", request.EMAIL),
                ("@EXTRA", request.EXTRA),
                ("@EXTRA1", request.EXTRA1),
                ("@OPBAL", valueOPBAL),
                ("@DC", request.DC));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateCustomerAccountResponse>.NotFoundError("Record not found.");

            return Result<UpdateCustomerAccountResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdateCustomerAccountResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateCustomerAccountResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
