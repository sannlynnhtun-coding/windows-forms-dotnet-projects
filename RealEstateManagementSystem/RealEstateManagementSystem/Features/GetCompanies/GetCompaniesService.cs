using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetCompanies;

public sealed class GetCompaniesService(IDatabaseConnections connections, CompanyFiles files)
{
    public Result<GetCompaniesResponse> Execute(GetCompaniesRequest request)
    {
        #region Get Companies

        try
        {
            using var connection = connections.CreateConnection(files.RegistryConnectionString);

            connection.Open();

            return Result<GetCompaniesResponse>.Success(
                new(
                Sql.Read(
                connection,
                "SELECT COMPANYID,COMPANYNAME,FINANCIALYEARFROM,PATH FROM Company")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetCompaniesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCompaniesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
