using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Taxes;

public sealed class TaxesGetTaxEditorService(IDatabaseConnections connections)
{
    public Result<GetTaxEditorResponse> GetTaxEditor(GetTaxEditorRequest request)
    {
        #region Get Tax Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = connection.CreateSqlCommand(null, "SELECT MAX(TAXID) FROM Tax");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = connection.ReadTable("SELECT TAXID,TAXNAME,TAXATIONTYPE,TAXPER FROM Tax");

            return Result<GetTaxEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetTaxEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetTaxEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
