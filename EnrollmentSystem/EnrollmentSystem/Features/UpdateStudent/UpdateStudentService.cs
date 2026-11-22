using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.UpdateStudent;

public sealed class UpdateStudentService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<UpdateStudentResponse> Execute(UpdateStudentRequest request)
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
            return Result<UpdateStudentResponse>.ValidationError("Complete all required fields.");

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
            return Result<UpdateStudentResponse>.ValidationError(
                "Enter a valid birth date, telephone, height and weight.");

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
                "UPDATE tblstudent SET FNAME=@first,LNAME=@last,MNAME=@middle,SEX=@gender,BDAY=@birth,BPLACE=@place,AGE=@age,HOME_ADD=@address,GUARDIAN=@guardian,GUARDIAN_ADD=@guardianaddress,GUARDIAN_TEL=@phone,LASTSCHOOLATTEND=@school,HEIGTH=@height,WEIGTH=@weight WHERE IDNO=@id",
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
                    return Result<UpdateStudentResponse>.NotFoundError("Student not found.");

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblrequirements WHERE IDNO=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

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

            transaction.Commit();

            return Result<UpdateStudentResponse>.Success(new(), "Student saved.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateStudentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateStudentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
