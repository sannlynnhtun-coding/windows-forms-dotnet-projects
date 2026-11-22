using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.CreateBorrower;

public sealed class CreateBorrowerService(IDatabaseConnections connections, BorrowerPhotos photos)
{
    public Result<CreateBorrowerResponse> Execute(CreateBorrowerRequest request)
    {
        #region Validate input

        if (request.BorrowerId.IsNullOrEmpty() || request.Firstname.IsNullOrEmpty()
            || request.Lastname.IsNullOrEmpty()
            || request.MiddleName.IsNullOrEmpty()
            || request.CourseYear.IsNullOrEmpty())
            return Result<CreateBorrowerResponse>.ValidationError("All borrower fields are required.");

        if (!request.SourcePhoto.IsNullOrEmpty() && !System.IO.File.Exists(request.SourcePhoto))
            return Result<CreateBorrowerResponse>.InvalidDataError("The selected photo does not exist.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            int exists;

            using (var command = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblborrower WHERE BorrowerId=@id",
                ("@id", request.BorrowerId)))
                exists = Convert.ToInt32(command.ExecuteScalar());

            if (exists > 0)
                return Result<CreateBorrowerResponse>.DuplicateRecordError("Borrower ID already exists.");

            using var photo = photos.Stage(request.SourcePhoto, request.ExistingPhoto);

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblborrower (BorrowerId,Firstname,Lastname,MiddleName,Address,Sex,ContactNo,CourseYear,BorrowerPhoto,BorrowerType,Stats) VALUES (@id,@first,@last,@middle,@address,@sex,@contact,@course,@photo,'Student','Active')",
                ("@id", request.BorrowerId),
                ("@first", request.Firstname),
                ("@last", request.Lastname),
                ("@middle", request.MiddleName),
                ("@address", request.Address),
                ("@sex", request.Sex),
                ("@contact", request.Contact),
                ("@course", request.CourseYear),
                ("@photo", photo.FileName)))
                command.ExecuteNonQuery();

            transaction.Commit();

            photo.Commit();

            return Result<CreateBorrowerResponse>.Success(
                new(request.BorrowerId),
                "Borrower has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateBorrowerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateBorrowerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
