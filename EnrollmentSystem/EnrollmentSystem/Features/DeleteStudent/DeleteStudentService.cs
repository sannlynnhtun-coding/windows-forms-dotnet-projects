using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.DeleteStudent;

public sealed class DeleteStudentService(IDatabaseConnections connections)
{
    public Result<DeleteStudentResponse> Execute(DeleteStudentRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteStudentResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM grades WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM studentsubjects WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblrequirements WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblstuddetails WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblstudsiblings WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblstudupdatelevel WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM schoolyr WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblstudent WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            transaction.Commit();

            return Result<DeleteStudentResponse>.Success(new(), "Student deleted.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteStudentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteStudentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
