using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

public sealed class ProductCompaniesUpdateProductCompanyService(IDatabaseConnections connections)
{
    public Result<UpdateProductCompanyResponse> UpdateProductCompany(UpdateProductCompanyRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.PRODUCTCOMPANYID, out var valuePRODUCTCOMPANYID))
            return Result<UpdateProductCompanyResponse>.ValidationError("Enter a valid productcompanyid.");

        if (request.PRODUCTCOMPANYNAME.IsNullOrEmpty())
            return Result<UpdateProductCompanyResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE ProductCompany SET PRODUCTCOMPANYNAME=@PRODUCTCOMPANYNAME WHERE PRODUCTCOMPANYID=@PRODUCTCOMPANYID",
                ("@PRODUCTCOMPANYID", valuePRODUCTCOMPANYID),
                ("@PRODUCTCOMPANYNAME", request.PRODUCTCOMPANYNAME));

            if (connection.Execute(command) == 0)
                return Result<UpdateProductCompanyResponse>.NotFoundError("Record not found.");

            return Result<UpdateProductCompanyResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateProductCompanyResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateProductCompanyResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
