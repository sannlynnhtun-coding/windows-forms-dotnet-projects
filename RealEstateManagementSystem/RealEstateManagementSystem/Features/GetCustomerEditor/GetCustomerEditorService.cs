using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetCustomerEditor;

public sealed class GetCustomerEditorService(IDatabaseConnections connections)
{
    public Result<GetCustomerEditorResponse> Execute(GetCustomerEditorRequest request)
    {
        #region Get Customer Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = Sql.Command(connection, null, "SELECT MAX(CUSTOMERID) FROM Customer");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = Sql.Read(connection, "SELECT * FROM Customer WHERE 1=0");

            return Result<GetCustomerEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetCustomerEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCustomerEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
