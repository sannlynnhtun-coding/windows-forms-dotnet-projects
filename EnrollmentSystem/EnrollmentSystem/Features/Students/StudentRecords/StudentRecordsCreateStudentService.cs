using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Students.StudentRecords;

public sealed class StudentRecordsCreateStudentService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<CreateStudentResponse> CreateStudent(CreateStudentRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select"
            || request.FirstName.IsNullOrEmpty()
            || request.FirstName == "Select"
            || request.LastName.IsNullOrEmpty()
            || request.LastName == "Select"
            || request.Address.IsNullOrEmpty()
            || request.Address == "Select"
            || request.Guardian.IsNullOrEmpty()
            || request.Guardian == "Select")
            return Result<CreateStudentResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Prepare age

        int age = request.BirthDate.AgeOn(clock.GetLocalNow().Date);

        #endregion

        #region Validate input

        if (age < 0 || !int.TryParse(request.GuardianTelephone, out int telephone)
            || !int.TryParse(request.Height, out int height)
            || height < 0
            || !int.TryParse(request.Weight, out int weight)
            || weight < 0)
            return Result<CreateStudentResponse>.ValidationError(
                "Enter a valid birth date, telephone, height and weight.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            {
                var seq = connection.Sql(
                transaction,
                "SELECT (Autonumber || EndValue) FROM tblautonumber WHERE Remarks='StudentID'");
                var current = connection.ExecuteScalar(seq);

                if (current is null)
                    return Result<CreateStudentResponse>.NotFoundError("Student sequence missing.");

                if (clock.GetLocalNow().Year + Convert.ToString(current) != request.Id)
                    return Result<CreateStudentResponse>.DuplicateRecordError(
                        "Student number changed. Start a new registration.");
            }

            if (connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblstudent(IDNO,FNAME,LNAME,MNAME,SEX,BDAY,BPLACE,AGE,HOME_ADD,GUARDIAN,GUARDIAN_ADD,GUARDIAN_TEL,LASTSCHOOLATTEND,HEIGTH,WEIGTH) VALUES(@id,@first,@last,@middle,@gender,@birth,@place,@age,@address,@guardian,@guardianaddress,@phone,@school,@height,@weight)",
                ("@id", request.Id),
                ("@first", request.FirstName),
                ("@last", request.LastName),
                ("@middle", request.MiddleName),
                ("@gender", request.Gender),
                ("@birth", request.BirthDate.Date),
                ("@place", request.BirthPlace),
                ("@age", age),
                ("@address", request.Address),
                ("@guardian", request.Guardian),
                ("@guardianaddress", request.GuardianAddress),
                ("@phone", telephone),
                ("@school", request.LastSchool),
                ("@height", height),
                ("@weight", weight))) == 0)
                return Result<CreateStudentResponse>.NotFoundError("Student not found.");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblrequirements(IDNO,NSO,PICID,REPORTCARD,CERTIFICATE_OF_TRANSFER) VALUES(@id,@birth,@picture,@report,@transfer)",
                ("@id", request.Id),
                ("@birth", request.BirthCertificate ? "Yes" : "No"),
                ("@picture", request.Picture ? "Yes" : "No"),
                ("@report", request.ReportCard ? "Yes" : "No"),
                ("@transfer", request.TransferCertificate ? "Yes" : "No")));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblautonumber SET EndValue=EndValue+Incrementvalue WHERE Remarks='StudentID'"));

            transaction.Commit();

            return Result<CreateStudentResponse>.Success(new(), "Student saved.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateStudentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateStudentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
