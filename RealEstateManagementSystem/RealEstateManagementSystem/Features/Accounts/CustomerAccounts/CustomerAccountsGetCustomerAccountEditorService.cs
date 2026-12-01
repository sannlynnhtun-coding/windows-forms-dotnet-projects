using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

public sealed class CustomerAccountsGetCustomerAccountEditorService(IDatabaseConnections connections)
{
    public Result<GetCustomerAccountEditorResponse> GetCustomerAccountEditor(GetCustomerAccountEditorRequest request)
    {
        #region Get Customer Account Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var number = connection.Sql(null, "SELECT MAX(ACCOUNTID) FROM Account");
            var current = connection.ExecuteScalar(number);
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = connection.ReadTable("SELECT * FROM Account WHERE 1=0");

            return Result<GetCustomerAccountEditorResponse>.Success(new(next, rows));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetCustomerAccountEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCustomerAccountEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
