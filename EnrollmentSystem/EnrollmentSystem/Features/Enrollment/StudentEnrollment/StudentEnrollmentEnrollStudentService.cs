using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

public sealed class StudentEnrollmentEnrollStudentService(IDatabaseConnections connections)
{
    public Result<EnrollStudentResponse> EnrollStudent(EnrollStudentRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select" || request.Level.IsNullOrEmpty()
            || request.Level == "Select"
            || request.Section.IsNullOrEmpty()
            || request.Section == "Select"
            || request.AcademicYear.IsNullOrEmpty()
            || request.AcademicYear == "Select")
            return Result<EnrollStudentResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            if (connection.ExecuteScalar(
                connection.Sql(
                transaction,
                "SELECT IDNO FROM tblstudent WHERE IDNO=@id",
                ("@id", request.Id))) is null)
                return Result<EnrollStudentResponse>.NotFoundError("Student not found.");

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblsection WHERE LEVEL=@level AND SECTION=@section",
                ("@level", request.Level),
                ("@section", request.Section))) == 0)
                return Result<EnrollStudentResponse>.InvalidDataError(
                    "Section does not belong to the selected level.");

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM schoolyr WHERE IDNO=@id AND AY=@year",
                ("@id", request.Id),
                ("@year", request.AcademicYear))) > 0)
                return Result<EnrollStudentResponse>.DuplicateRecordError(
                    "Student is already enrolled for this academic year.");

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblstudupdatelevel WHERE IDNO=@id",
                ("@id", request.Id)));

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblstudupdatelevel(IDNO,LEVEL,SECTION,AY) VALUES(@id,@level,@section,@year)",
                ("@id", request.Id),
                ("@level", request.Level),
                ("@section", request.Section),
                ("@year", request.AcademicYear)));

            var schoolYearId = connection.ExecuteScalar<long>(
                connection.Sql(
                transaction,
                "INSERT INTO schoolyr(AY,YR,SECTION,IDNO,STATUS) VALUES(@year,@level,@section,@id,'') RETURNING SYID",
                ("@year", request.AcademicYear),
                ("@level", request.Level),
                ("@section", request.Section),
                ("@id", request.Id)));

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO grades(IDNO,SUBJ_ID,INST_ID,SYID,PRE,MID,FIN,FIN_AVE,REMARKS) SELECT @id,SUBJ_ID,0,@year,0,0,0,0,'' FROM subject WHERE YR=@level",
                ("@id", request.Id),
                ("@year", schoolYearId),
                ("@level", request.Level)));

            transaction.Commit();

            return Result<EnrollStudentResponse>.Success(new(schoolYearId), "Student enrolled.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<EnrollStudentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<EnrollStudentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
