using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using var command = connection.CreateSqlCommand(
                null,
                "SELECT CONCAT(Autonumber,EndValue) FROM tblautonumber WHERE Remarks='StudentID'");
            var value = command.ExecuteScalar();

            if (value is null)
                return Result<GetNextStudentNumberResponse>.NotFoundError("Student sequence missing.");

            return Result<GetNextStudentNumberResponse>.Success(new(clock.GetLocalNow().Year + Convert.ToString(value)));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
