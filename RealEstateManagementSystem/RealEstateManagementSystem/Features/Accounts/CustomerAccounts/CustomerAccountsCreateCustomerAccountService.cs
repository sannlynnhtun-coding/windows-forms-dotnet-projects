using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

public sealed class CustomerAccountsCreateCustomerAccountService(IDatabaseConnections connections)
{
    public Result<CreateCustomerAccountResponse> CreateCustomerAccount(CreateCustomerAccountRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.ACCOUNTID, out var valueACCOUNTID))
            return Result<CreateCustomerAccountResponse>.ValidationError("Enter a valid accountid.");

        if (request.ACCOUNTNAME.IsNullOrEmpty())
            return Result<CreateCustomerAccountResponse>.ValidationError("Enter a name.");

        if (!int.TryParse(request.OPBAL, out var valueOPBAL))
            return Result<CreateCustomerAccountResponse>.ValidationError("Enter a valid opbal.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Account(ACCOUNTID,ACCOUNTNAME,ADDRESS,PHONE,EMAIL,EXTRA,EXTRA1,OPBAL,DC,ACCOUNTGROUPID,ACCOUNTGROUPNAME) VALUES(@ACCOUNTID,@ACCOUNTNAME,@ADDRESS,@PHONE,@EMAIL,@EXTRA,@EXTRA1,@OPBAL,@DC,32,'CUSTOMERS')",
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
                return Result<CreateCustomerAccountResponse>.NotFoundError("Record not found.");

            return Result<CreateCustomerAccountResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateCustomerAccountResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateCustomerAccountResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
