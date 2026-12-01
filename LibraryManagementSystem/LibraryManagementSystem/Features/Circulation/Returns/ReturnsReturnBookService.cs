using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.Returns;

public sealed class ReturnsReturnBookService(IDatabaseConnections connections)
{
    public Result<ReturnBookResponse> ReturnBook(ReturnBookRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.LoanId, out int id) || id <= 0)
            return Result<ReturnBookResponse>.InvalidDataError("Select a loan.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string accession, status;
            int overdue;

            using (var reader = connection.ExecuteReader(
                connection.Sql(
                transaction,
                "SELECT AccessionNo,Status,Due FROM tblborrow WHERE BorrowId=@id",
                ("@id", id))))
            {
                if (!reader.Read())
                    return Result<ReturnBookResponse>.NotFoundError("Loan not found.");

                accession = Convert.ToString(reader[0]);

                status = Convert.ToString(reader[1]);

                overdue = Convert.ToInt32(reader[2]);
            }

            if (status != "Borrowed")
                return Result<ReturnBookResponse>.DuplicateRecordError("This book was already returned.");

            if (overdue != 0)
                return Result<ReturnBookResponse>.ValidationError("Settle this loan in the overdue screen.");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblreturn (BorrowId,NoCopies,DateReturned,Remarks) VALUES (@id,1,datetime('now','localtime'),'Returned')",
                ("@id", id)));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblborrow SET Status='Returned',Remarks='On Time' WHERE BorrowId=@id",
                ("@id", id)));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblbooks SET Status='Available' WHERE AccessionNo=@id",
                ("@id", accession)));

            transaction.Commit();

            return Result<ReturnBookResponse>.Success(new(accession), "Book has been returned in the library.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<ReturnBookResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<ReturnBookResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
