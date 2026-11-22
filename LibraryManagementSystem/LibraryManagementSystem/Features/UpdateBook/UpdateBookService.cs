using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.UpdateBook;

public sealed class UpdateBookService(IDatabaseConnections connections)
{
    public Result<UpdateBookResponse> Execute(UpdateBookRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty() || request.Title.IsNullOrEmpty()
            || request.Description.IsNullOrEmpty()
            || request.Author.IsNullOrEmpty()
            || request.Publisher.IsNullOrEmpty())
            return Result<UpdateBookResponse>.ValidationError("All fields are required to be filled up.");

        if (!int.TryParse(request.CategoryId, out int category) || category <= 0)
            return Result<UpdateBookResponse>.InvalidDataError("Select a category.");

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
                    return Result<UpdateBookResponse>.NotFoundError("Category not found.");

            string oldTitle;

            using (var command = Sql.Command(
                connection,
                transaction,
                "SELECT BookTitle FROM tblbooks WHERE AccessionNo=@id FOR UPDATE",
                ("@id", request.AccessionNo)))
            {
                object value = command.ExecuteScalar();

                if (value == null)
                    return Result<UpdateBookResponse>.NotFoundError("Book not found.");

                oldTitle = Convert.ToString(value);
            }

            using (var command = Sql.Command(
                connection,
                transaction,
                "UPDATE tblbooks SET BookTitle=@title,BookDesc=@description,Author=@author,PublishDate=@published,BookPublisher=@publisher,CategoryId=@category,DeweyDecimal=@dewey,Remark='Donate',BookType=@type WHERE AccessionNo=@id",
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

            BookCopies.Sync(connection, transaction, oldTitle);

            if (oldTitle != request.Title)
                BookCopies.Sync(connection, transaction, request.Title);

            transaction.Commit();

            return Result<UpdateBookResponse>.Success(
                new(request.AccessionNo),
                "Books has been updated in the database");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateBookResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateBookResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
