using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetSupplierEditor;

public sealed class GetSupplierEditorService(IDatabaseConnections connections)
{
    public Result<GetSupplierEditorResponse> Execute(GetSupplierEditorRequest request)
    {
        #region Get Supplier Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = Sql.Command(connection, null, "SELECT MAX(ACCOUNTID) FROM Account");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = Sql.Read(connection, "SELECT * FROM Account WHERE 1=0");

            return Result<GetSupplierEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetSupplierEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSupplierEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
