using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Students.StudentRecords;

public sealed class StudentRecordsCalculateStudentAgeService(TimeProvider clock)
{
    public Result<CalculateStudentAgeResponse> CalculateStudentAge(CalculateStudentAgeRequest request)
    {
        #region Calculate Student Age

        try
        {
            int age = request.BirthDate.AgeOn(clock.GetLocalNow().Date);

            return age < 0 ? Result<CalculateStudentAgeResponse>.ValidationError("Birth date cannot be in the future.") : Result<CalculateStudentAgeResponse>.Success(
                new(
                age));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CalculateStudentAgeResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CalculateStudentAgeResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
