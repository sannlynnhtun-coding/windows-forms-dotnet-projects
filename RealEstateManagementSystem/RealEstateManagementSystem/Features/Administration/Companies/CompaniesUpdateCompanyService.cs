using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Administration.Companies;

public sealed class CompaniesUpdateCompanyService(IDatabaseConnections connections, CompanyFiles files)
{
    public Result<UpdateCompanyResponse> UpdateCompany(UpdateCompanyRequest request)
    {
        #region Validate input

        if (request.Id <= 0 || !request.Name.IsValidCompanyName() || request.YearTo < request.YearFrom)
            return Result<UpdateCompanyResponse>.ValidationError("Enter a valid company and financial year.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(files.RegistryConnectionString);

            connection.Open();

            using var update = connection.CreateSqlCommand(
                null,
                "UPDATE Company SET COMPANYNAME=@name,ADDRESS=@address,PHONENO=@phone,EMAIL=@email,WEB=@web,FINANCIALYEARFROM=@from,FINANCIALYEAREND=@to,TINNO=@tin,CSTNO=@cst,EXTRA1=@extra1,EXTRA2=@extra2 WHERE COMPANYID=@id",
                ("@name", request.Name),
                ("@address", request.Address),
                ("@phone", request.Phone),
                ("@email", request.Email),
                ("@web", request.Web),
                ("@from", request.YearFrom.Date),
                ("@to", request.YearTo.Date),
                ("@tin", request.Tin),
                ("@cst", request.Cst),
                ("@extra1", request.Extra1),
                ("@extra2", request.Extra2),
                ("@id", request.Id));

            if (update.ExecuteNonQuery() == 0)
                return Result<UpdateCompanyResponse>.NotFoundError("Company not found.");

            return Result<UpdateCompanyResponse>.Success(new(), "Company updated.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdateCompanyResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateCompanyResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
