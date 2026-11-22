using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.CreateBook;

public sealed class CreateBookService(IDatabaseConnections connections)
{
    public Result<CreateBookResponse> Execute(CreateBookRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty() || request.Title.IsNullOrEmpty()
            || request.Description.IsNullOrEmpty()
            || request.Author.IsNullOrEmpty()
            || request.Publisher.IsNullOrEmpty())
            return Result<CreateBookResponse>.ValidationError("All fields are required to be filled up.");

        if (!int.TryParse(request.CategoryId, out int category) || category <= 0)
            return Result<CreateBookResponse>.InvalidDataError("Select a category.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var command = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblcategory WHERE CategoryId=@id",
                ("@id", category)))
                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    return Result<CreateBookResponse>.NotFoundError("Category not found.");

            using (var duplicate = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblbooks WHERE AccessionNo=@id",
                ("@id", request.AccessionNo)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<CreateBookResponse>.DuplicateRecordError("Accession number is already in use.");

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblbooks (AccessionNo,BookTitle,BookDesc,Author,PublishDate,BookPublisher,CategoryId,BookPrice,BookQuantity,Status,DeweyDecimal,OverAllQty,Remark,BookType) VALUES (@id,@title,@description,@author,@published,@publisher,@category,0,1,'Available',@dewey,1,'Donate',@type)",
                ("@id", request.AccessionNo),
                ("@title", request.Title),
                ("@description", request.Description),
                ("@author", request.Author),
                ("@published", request.Published.Date),
                ("@publisher", request.Publisher),
                ("@category", category),
                ("@dewey", request.DeweyDecimal),
                ("@type", request.BookType)))
                command.ExecuteNonQuery();

            BookCopies.Sync(connection, transaction, request.Title);

            transaction.Commit();

            return Result<CreateBookResponse>.Success(new(request.AccessionNo), "Books has been saved in the database");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateBookResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateBookResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
