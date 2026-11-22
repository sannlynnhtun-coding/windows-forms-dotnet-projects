using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.EnrollStudent;

public sealed class EnrollStudentService(IDatabaseConnections connections)
{
    public Result<EnrollStudentResponse> Execute(EnrollStudentRequest request)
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

            using (var student = Sql.Command(
                connection,
                transaction,
                "SELECT IDNO FROM tblstudent WHERE IDNO=@id FOR UPDATE",
                ("@id", request.Id)))
                if (student.ExecuteScalar() is null)
                    return Result<EnrollStudentResponse>.NotFoundError("Student not found.");

            using (var section = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblsection WHERE LEVEL=@level AND SECTION=@section",
                ("@level", request.Level),
                ("@section", request.Section)))
                if (Convert.ToInt32(section.ExecuteScalar()) == 0)
                    return Result<EnrollStudentResponse>.InvalidDataError(
                        "Section does not belong to the selected level.");

            using (var duplicate = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM schoolyr WHERE IDNO=@id AND AY=@year",
                ("@id", request.Id),
                ("@year", request.AcademicYear)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<EnrollStudentResponse>.DuplicateRecordError(
                        "Student is already enrolled for this academic year.");

            using (var old = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblstudupdatelevel WHERE IDNO=@id",
                ("@id", request.Id)))
                old.ExecuteNonQuery();

            using (var current = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblstudupdatelevel(IDNO,LEVEL,SECTION,AY) VALUES(@id,@level,@section,@year)",
                ("@id", request.Id),
                ("@level", request.Level),
                ("@section", request.Section),
                ("@year", request.AcademicYear)))
                current.ExecuteNonQuery();

            using (var enrollment = Sql.Command(
                connection,
                transaction,
                "INSERT INTO schoolyr(AY,YR,SECTION,IDNO,STATUS) VALUES(@year,@level,@section,@id,'')",
                ("@year", request.AcademicYear),
                ("@level", request.Level),
                ("@section", request.Section),
                ("@id", request.Id)))
                enrollment.ExecuteNonQuery();

            long schoolYearId;

            using (var key = Sql.Command(connection, transaction, "SELECT LAST_INSERT_ID()"))
                schoolYearId = Convert.ToInt64(key.ExecuteScalar());

            using (var grades = Sql.Command(
                connection,
                transaction,
                "INSERT INTO grades(IDNO,SUBJ_ID,INST_ID,SYID,PRE,MID,FIN,FIN_AVE,REMARKS) SELECT @id,SUBJ_ID,0,@year,0,0,0,0,'' FROM subject WHERE YR=@level",
                ("@id", request.Id),
                ("@year", schoolYearId),
                ("@level", request.Level)))
                grades.ExecuteNonQuery();

            transaction.Commit();

            return Result<EnrollStudentResponse>.Success(new(schoolYearId), "Student enrolled.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
