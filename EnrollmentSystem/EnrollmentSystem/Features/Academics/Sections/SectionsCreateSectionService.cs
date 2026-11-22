using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Sections;

public sealed class SectionsCreateSectionService(IDatabaseConnections connections)
{
    public Result<CreateSectionResponse> CreateSection(CreateSectionRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Name == "Select"
            || request.Level.IsNullOrEmpty()
            || request.Level == "Select")
            return Result<CreateSectionResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var duplicate = connection.CreateSqlCommand(
                transaction,
                "SELECT COUNT(*) FROM tblsection WHERE SECTION=@name AND LEVEL=@level",
                ("@name", request.Name),
                ("@level", request.Level)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<CreateSectionResponse>.DuplicateRecordError("This record already exists.");

            using var command = connection.CreateSqlCommand(
                transaction,
                "INSERT INTO tblsection(SECTION,LEVEL) VALUES(@name,@level)",
                ("@name", request.Name),
                ("@level", request.Level));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateSectionResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<CreateSectionResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateSectionResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateSectionResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
