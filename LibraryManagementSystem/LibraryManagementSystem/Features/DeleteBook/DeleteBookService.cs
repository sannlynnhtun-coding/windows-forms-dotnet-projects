using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.DeleteBook;

public sealed class DeleteBookService(IDatabaseConnections connections)
{
    public Result<DeleteBookResponse> Execute(DeleteBookRequest request)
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

            using (var command = Sql.Command(
                connection,
                transaction,
                "SELECT BookTitle,Status FROM tblbooks WHERE AccessionNo=@id FOR UPDATE",
                ("@id", request.AccessionNo)))
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read())
                    return Result<DeleteBookResponse>.NotFoundError("Book not found.");

                title = Convert.ToString(reader[0]);

                status = Convert.ToString(reader[1]);
            }

            if (status != "Available")
                return Result<DeleteBookResponse>.ValidationError("Return the book before deleting it.");

            using (var command = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblbooks WHERE AccessionNo=@id",
                ("@id", request.AccessionNo)))
                command.ExecuteNonQuery();

            BookCopies.Sync(connection, transaction, title);

            transaction.Commit();

            return Result<DeleteBookResponse>.Success(
                new(request.AccessionNo),
                "Books has been deleted in the database");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
