using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.BorrowBook;

public sealed class BorrowBookService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<BorrowBookResponse> Execute(BorrowBookRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty() || request.BorrowerId.IsNullOrEmpty())
            return Result<BorrowBookResponse>.ValidationError("All fields are required.");

        #endregion

        #region Prepare operation data

        var due = LoanRules.DueDate(request.Purpose, clock.GetLocalNow().DateTime);

        #endregion

        #region Check operation result

        if (!due.IsSuccess)
            return Result<BorrowBookResponse>.ValidationError(due.Message);

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var borrower = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblborrower WHERE BorrowerId=@id AND Stats='Active'",
                ("@id", request.BorrowerId)))
                if (Convert.ToInt32(borrower.ExecuteScalar()) == 0)
                    return Result<BorrowBookResponse>.NotFoundError("Active borrower not found.");

            using (var book = Sql.Command(
                connection,
                transaction,
                "UPDATE tblbooks SET Status='Not Available' WHERE AccessionNo=@id AND Status='Available'",
                ("@id", request.AccessionNo)))
                if (book.ExecuteNonQuery() != 1)
                    return Result<BorrowBookResponse>.InvalidDataError("This book is not available.");

            using (var loan = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblborrow (AccessionNo,NoCopies,DateBorrowed,Purpose,Status,DueDate,BorrowerId) VALUES (@book,1,NOW(),@purpose,'Borrowed',@due,@borrower)",
                ("@book", request.AccessionNo),
                ("@purpose", request.Purpose),
                ("@due", due.Data),
                ("@borrower", request.BorrowerId)))
                loan.ExecuteNonQuery();

            transaction.Commit();

            return Result<BorrowBookResponse>.Success(new(due.Data), "Book has been borrowed in the library");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<BorrowBookResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<BorrowBookResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
