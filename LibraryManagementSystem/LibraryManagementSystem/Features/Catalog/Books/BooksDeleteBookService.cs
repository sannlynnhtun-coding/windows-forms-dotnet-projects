using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Catalog.Books;

public sealed class BooksDeleteBookService(IDatabaseConnections connections)
{
    public Result<DeleteBookResponse> DeleteBook(DeleteBookRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty())
            return Result<DeleteBookResponse>.InvalidDataError("Select a book.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string title, status;

            using (var reader = connection.ExecuteReader(
                connection.Sql(
                transaction,
                "SELECT BookTitle,Status FROM tblbooks WHERE AccessionNo=@id",
                ("@id", request.AccessionNo))))
            {
                if (!reader.Read())
                    return Result<DeleteBookResponse>.NotFoundError("Book not found.");

                title = Convert.ToString(reader[0]);

                status = Convert.ToString(reader[1]);
            }

            if (status != "Available")
                return Result<DeleteBookResponse>.ValidationError("Return the book before deleting it.");

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblbooks WHERE AccessionNo=@id",
                ("@id", request.AccessionNo)));

            BookCopies.Sync(connection, transaction, title);

            transaction.Commit();

            return Result<DeleteBookResponse>.Success(
                new(request.AccessionNo),
                "Books has been deleted in the database");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteBookResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteBookResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
