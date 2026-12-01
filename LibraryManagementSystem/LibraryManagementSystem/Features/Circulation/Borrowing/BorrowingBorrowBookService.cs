using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.Borrowing;

public sealed class BorrowingBorrowBookService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<BorrowBookResponse> BorrowBook(BorrowBookRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty() || request.BorrowerId.IsNullOrEmpty())
            return Result<BorrowBookResponse>.ValidationError("All fields are required.");

        #endregion

        #region Prepare due

        var due = BorrowingPolicy.DueDate(request.Purpose, clock.GetLocalNow().DateTime);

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

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblborrower WHERE BorrowerId=@id AND Stats='Active'",
                ("@id", request.BorrowerId))) == 0)
                return Result<BorrowBookResponse>.NotFoundError("Active borrower not found.");

            if (connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblbooks SET Status='Not Available' WHERE AccessionNo=@id AND Status='Available'",
                ("@id", request.AccessionNo))) != 1)
                return Result<BorrowBookResponse>.InvalidDataError("This book is not available.");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblborrow (AccessionNo,NoCopies,DateBorrowed,Purpose,Status,DueDate,BorrowerId,Due,Remarks) VALUES (@book,1,datetime('now','localtime'),@purpose,'Borrowed',@due,@borrower,0,'')",
                ("@book", request.AccessionNo),
                ("@purpose", request.Purpose),
                ("@due", due.Data),
                ("@borrower", request.BorrowerId)));

            transaction.Commit();

            return Result<BorrowBookResponse>.Success(new(due.Data), "Book has been borrowed in the library");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
