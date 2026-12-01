using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.People.Borrowers;

public sealed class BorrowersUpdateBorrowerService(IDatabaseConnections connections, BorrowerPhotos photos)
{
    public Result<UpdateBorrowerResponse> UpdateBorrower(UpdateBorrowerRequest request)
    {
        #region Validate input

        if (request.BorrowerId.IsNullOrEmpty() || request.Firstname.IsNullOrEmpty()
            || request.Lastname.IsNullOrEmpty()
            || request.MiddleName.IsNullOrEmpty()
            || request.CourseYear.IsNullOrEmpty())
            return Result<UpdateBorrowerResponse>.ValidationError("All borrower fields are required.");

        if (!request.SourcePhoto.IsNullOrEmpty() && !System.IO.File.Exists(request.SourcePhoto))
            return Result<UpdateBorrowerResponse>.InvalidDataError("The selected photo does not exist.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            int exists;
            exists = connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblborrower WHERE BorrowerId=@id",
                ("@id", request.BorrowerId)));

            if (exists == 0)
                return Result<UpdateBorrowerResponse>.NotFoundError("Borrower not found.");

            using var photo = photos.Stage(request.SourcePhoto, request.ExistingPhoto);

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblborrower SET Firstname=@first,Lastname=@last,MiddleName=@middle,Address=@address,Sex=@sex,ContactNo=@contact,CourseYear=@course,BorrowerPhoto=@photo,BorrowerType='Student' WHERE BorrowerId=@id",
                ("@id", request.BorrowerId),
                ("@first", request.Firstname),
                ("@last", request.Lastname),
                ("@middle", request.MiddleName),
                ("@address", request.Address),
                ("@sex", request.Sex),
                ("@contact", request.Contact),
                ("@course", request.CourseYear),
                ("@photo", photo.FileName)));

            transaction.Commit();

            photo.Commit();

            return Result<UpdateBorrowerResponse>.Success(
                new(request.BorrowerId),
                "Borrower has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateBorrowerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateBorrowerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
