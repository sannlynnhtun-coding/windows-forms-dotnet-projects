using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.CreateStudent;

public sealed class CreateStudentService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<CreateStudentResponse> Execute(CreateStudentRequest request)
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

        #region Prepare operation data

        int age = StudentRules.Age(request.BirthDate, clock.GetLocalNow().Date);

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

            using (var seq = Sql.Command(
                connection,
                transaction,
                "SELECT CONCAT(Autonumber,EndValue) FROM tblautonumber WHERE Remarks='StudentID' FOR UPDATE"))
            {
                var current = seq.ExecuteScalar();

                if (current is null)
                    return Result<CreateStudentResponse>.NotFoundError("Student sequence missing.");

                if (clock.GetLocalNow().Year + Convert.ToString(current) != request.Id)
                    return Result<CreateStudentResponse>.DuplicateRecordError(
                        "Student number changed. Start a new registration.");
            }

            using (var student = Sql.Command(
                connection,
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
                ("@weight", weight)))
                if (student.ExecuteNonQuery() == 0)
                    return Result<CreateStudentResponse>.NotFoundError("Student not found.");

            using (var requirements = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblrequirements(IDNO,NSO,PICID,REPORTCARD,CERTIFICATE_OF_TRANSFER) VALUES(@id,@birth,@picture,@report,@transfer)",
                ("@id", request.Id),
                ("@birth", request.BirthCertificate ? "Yes" : "No"),
                ("@picture", request.Picture ? "Yes" : "No"),
                ("@report", request.ReportCard ? "Yes" : "No"),
                ("@transfer", request.TransferCertificate ? "Yes" : "No")))
                requirements.ExecuteNonQuery();

            using (var seq = Sql.Command(
                connection,
                transaction,
                "UPDATE tblautonumber SET EndValue=EndValue+Incrementvalue WHERE Remarks='StudentID'"))
                seq.ExecuteNonQuery();

            transaction.Commit();

            return Result<CreateStudentResponse>.Success(new(), "Student saved.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
