using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Students.StudentRecords;

public sealed class StudentRecordsGetNextStudentNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextStudentNumberResponse> GetNextStudentNumber(GetNextStudentNumberRequest request)
    {
        #region Get Next Student Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "SELECT (Autonumber || EndValue) FROM tblautonumber WHERE Remarks='StudentID'");
            var value = connection.ExecuteScalar(command);

            if (value is null)
                return Result<GetNextStudentNumberResponse>.NotFoundError("Student sequence missing.");

            return Result<GetNextStudentNumberResponse>.Success(new(clock.GetLocalNow().Year + Convert.ToString(value)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetNextStudentNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextStudentNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
