using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

public sealed class ProductCompaniesCreateProductCompanyService(IDatabaseConnections connections)
{
    public Result<CreateProductCompanyResponse> CreateProductCompany(CreateProductCompanyRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.PRODUCTCOMPANYID, out var valuePRODUCTCOMPANYID))
            return Result<CreateProductCompanyResponse>.ValidationError("Enter a valid productcompanyid.");

        if (request.PRODUCTCOMPANYNAME.IsNullOrEmpty())
            return Result<CreateProductCompanyResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO ProductCompany(PRODUCTCOMPANYID,PRODUCTCOMPANYNAME) VALUES(@PRODUCTCOMPANYID,@PRODUCTCOMPANYNAME)",
                ("@PRODUCTCOMPANYID", valuePRODUCTCOMPANYID),
                ("@PRODUCTCOMPANYNAME", request.PRODUCTCOMPANYNAME));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateProductCompanyResponse>.NotFoundError("Record not found.");

            return Result<CreateProductCompanyResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateProductCompanyResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateProductCompanyResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
