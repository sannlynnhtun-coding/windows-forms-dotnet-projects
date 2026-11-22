using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.CreateCompany;

public sealed class CreateCompanyService(IDatabaseConnections connections, CompanyFiles files)
{
    public Result<CreateCompanyResponse> Execute(CreateCompanyRequest request)
    {
        #region Validate input

        if (!CompanyFiles.ValidName(request.Name) || request.YearTo.Date < request.YearFrom.Date)
            return Result<CreateCompanyResponse>.ValidationError("Enter a valid company name and financial-year dates.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            string folder = System.IO.Path.GetFullPath(System.IO.Path.Combine(files.DataDirectory, request.Name));

            if (System.IO.Directory.Exists(folder))
                return Result<CreateCompanyResponse>.DuplicateRecordError("Company folder already exists.");

            System.IO.Directory.CreateDirectory(folder);

            string target = System.IO.Path.Combine(folder, "accountmanagement.mdb");
            string stage = System.IO.Path.Combine(folder, "staging-" + Guid.NewGuid().ToString("N") + ".mdb");
            bool published = false, completed = false;

            try
            {
                System.IO.File.Copy(files.RegistryPath, stage, false);

                using var registry = connections.CreateConnection(files.RegistryConnectionString);

                registry.Open();

                using var registryTransaction = registry.BeginTransaction();

                using (var duplicate = Sql.Command(
                    registry,
                    registryTransaction,
                    "SELECT COUNT(*) FROM Company WHERE COMPANYNAME=@name",
                    ("@name", request.Name)))
                    if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                        return Result<CreateCompanyResponse>.DuplicateRecordError("Company name already exists.");

                string insert = "INSERT INTO Company(COMPANYNAME,ADDRESS,PHONENO,EMAIL,WEB,FINANCIALYEARFROM,FINANCIALYEAREND,TINNO,CSTNO,EXTRA1,EXTRA2,PATH) VALUES(@name,@address,@phone,@email,@web,@from,@to,@tin,@cst,@extra1,@extra2,@path)";

                using (var company = connections.CreateConnection(CompanyFiles.ConnectionString(stage)))
                {
                    company.Open();

                    using var transaction = company.BeginTransaction();

                    using (var clear = Sql.Command(company, transaction, "DELETE FROM Company"))
                        clear.ExecuteNonQuery();

                    using (var add = Sql.Command(
                        company,
                        transaction,
                        insert,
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
                        ("@path", CompanyFiles.ConnectionString(target))))
                        add.ExecuteNonQuery();

                    transaction.Commit();
                }

                using (var add = Sql.Command(
                    registry,
                    registryTransaction,
                    insert,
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
                    ("@path", CompanyFiles.ConnectionString(target))))
                    add.ExecuteNonQuery();

                int id;

                using (var key = Sql.Command(registry, registryTransaction, "SELECT @@IDENTITY"))
                    id = Convert.ToInt32(key.ExecuteScalar());

                System.IO.File.Move(stage, target);

                published = true;

                registryTransaction.Commit();

                completed = true;

                return Result<CreateCompanyResponse>.Success(new(id), "Company created.");
            }
            finally
            {
                // Paths are created directly under the validated company folder and never traverse arbitrary input.
                if (!completed)
                {
                    if (System.IO.File.Exists(stage))
                        System.IO.File.Delete(stage);

                    if (published && System.IO.File.Exists(target))
                        System.IO.File.Delete(target);

                    if (System.IO.Directory.Exists(folder)
                        && System.IO.Directory.GetFileSystemEntries(folder).Length == 0)
                        System.IO.Directory.Delete(folder);
                }
            }
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateCompanyResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateCompanyResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
