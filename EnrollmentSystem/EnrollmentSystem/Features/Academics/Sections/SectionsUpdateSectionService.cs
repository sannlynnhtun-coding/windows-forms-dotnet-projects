using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Sections;

public sealed class SectionsUpdateSectionService(IDatabaseConnections connections)
{
    public Result<UpdateSectionResponse> UpdateSection(UpdateSectionRequest request)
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

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblsection WHERE SECTION=@name AND LEVEL=@level AND SECTIONID<>@id",
                ("@id", request.Id),
                ("@name", request.Name),
                ("@level", request.Level))) > 0)
                return Result<UpdateSectionResponse>.DuplicateRecordError("This record already exists.");

            var command = connection.Sql(
                transaction,
                "UPDATE tblsection SET SECTION=@name,LEVEL=@level WHERE SECTIONID=@id",
                ("@id", request.Id),
                ("@name", request.Name),
                ("@level", request.Level));

            if (connection.Execute(command) == 0)
                return Result<UpdateSectionResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<UpdateSectionResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
