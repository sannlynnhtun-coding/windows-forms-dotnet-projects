using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.UpdateSection;

public sealed class UpdateSectionService(IDatabaseConnections connections)
{
    public Result<UpdateSectionResponse> Execute(UpdateSectionRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select" || request.Name.IsNullOrEmpty()
            || request.Name == "Select"
            || request.Level.IsNullOrEmpty()
            || request.Level == "Select")
            return Result<UpdateSectionResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var duplicate = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblsection WHERE SECTION=@name AND LEVEL=@level AND SECTIONID<>@id",
                ("@id", request.Id),
                ("@name", request.Name),
                ("@level", request.Level)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<UpdateSectionResponse>.DuplicateRecordError("This record already exists.");

            using var command = Sql.Command(
                connection,
                transaction,
                "UPDATE tblsection SET SECTION=@name,LEVEL=@level WHERE SECTIONID=@id",
                ("@id", request.Id),
                ("@name", request.Name),
                ("@level", request.Level));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateSectionResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<UpdateSectionResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateSectionResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateSectionResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
