using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

public sealed class ProductCompaniesDeleteProductCompanyService(IDatabaseConnections connections)
{
    public Result<DeleteProductCompanyResponse> DeleteProductCompany(DeleteProductCompanyRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.PRODUCTCOMPANYID, out var valuePRODUCTCOMPANYID))
            return Result<DeleteProductCompanyResponse>.ValidationError("Enter a valid productcompanyid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "DELETE FROM ProductCompany WHERE PRODUCTCOMPANYID=@PRODUCTCOMPANYID",
                ("@PRODUCTCOMPANYID", valuePRODUCTCOMPANYID));

            if (connection.Execute(command) == 0)
                return Result<DeleteProductCompanyResponse>.NotFoundError("Record not found.");

            return Result<DeleteProductCompanyResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteProductCompanyResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteProductCompanyResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
