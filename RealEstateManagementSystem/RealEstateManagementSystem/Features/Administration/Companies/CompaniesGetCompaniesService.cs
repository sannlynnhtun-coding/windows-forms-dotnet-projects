using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Administration.Companies;

public sealed class CompaniesGetCompaniesService(IDatabaseConnections connections, CompanyFiles files)
{
    public Result<GetCompaniesResponse> GetCompanies(GetCompaniesRequest request)
    {
        #region Get Companies

        try
        {
            using var connection = connections.CreateConnection(files.RegistryConnectionString);

            connection.Open();

            var companies = connection.ReadTable(
                "SELECT COMPANYID,COMPANYNAME,FINANCIALYEARFROM,PATH FROM Company");

            foreach (DataRow row in companies.Rows)
            {
                var name = Convert.ToString(row["COMPANYNAME"]);
                var path = Convert.ToString(row["PATH"]);
                var accessPath = path.IsNullOrEmpty()
                    || path.Contains("Provider=", StringComparison.OrdinalIgnoreCase)
                    || path.EndsWith(".mdb", StringComparison.OrdinalIgnoreCase)
                    || path.EndsWith(".accdb", StringComparison.OrdinalIgnoreCase);

                if (name.IsValidCompanyName() && accessPath)
                    row["PATH"] = System
                        .IO
                        .Path
                        .Combine(files.DataDirectory, name, "accountmanagement.db")
                        .ToCompanyConnectionString();
            }

            return Result<GetCompaniesResponse>.Success(new(companies));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
