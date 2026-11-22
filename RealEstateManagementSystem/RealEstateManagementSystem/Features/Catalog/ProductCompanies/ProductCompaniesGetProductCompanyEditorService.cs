using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

public sealed class ProductCompaniesGetProductCompanyEditorService(IDatabaseConnections connections)
{
    public Result<GetProductCompanyEditorResponse> GetProductCompanyEditor(GetProductCompanyEditorRequest request)
    {
        #region Get Product Company Editor

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var number = connection.CreateSqlCommand(null, "SELECT MAX(PRODUCTCOMPANYID) FROM ProductCompany");
            var current = number.ExecuteScalar();
            string next = (current is null || current == DBNull.Value ? 1 : checked(Convert.ToInt32(current) + 1))
                .ToString();
            var rows = connection.ReadTable("SELECT PRODUCTCOMPANYID,PRODUCTCOMPANYNAME FROM ProductCompany");

            return Result<GetProductCompanyEditorResponse>.Success(new(next, rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetProductCompanyEditorResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetProductCompanyEditorResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
