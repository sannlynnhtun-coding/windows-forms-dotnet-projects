using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Sections;

public sealed class SectionsDeleteSectionService(IDatabaseConnections connections)
{
    public Result<DeleteSectionResponse> DeleteSection(DeleteSectionRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteSectionResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = connection.CreateSqlCommand(
                transaction,
                "DELETE FROM tblsection WHERE SECTIONID=@id",
                ("@id", request.Id));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteSectionResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<DeleteSectionResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteSectionResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteSectionResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
