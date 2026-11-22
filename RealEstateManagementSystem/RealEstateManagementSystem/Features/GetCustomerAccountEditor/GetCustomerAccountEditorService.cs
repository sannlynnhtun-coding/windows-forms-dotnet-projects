using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetCustomerAccountEditor;

public sealed class GetCustomerAccountEditorService(IDatabaseConnections connections)
{
    public Result<GetCustomerAccountEditorResponse> Execute(GetCustomerAccountEditorRequest request)
    {
        #region Get Customer Account Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = Sql.Command(connection, null, "SELECT MAX(ACCOUNTID) FROM Account");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = Sql.Read(connection, "SELECT * FROM Account WHERE 1=0");

            return Result<GetCustomerAccountEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
