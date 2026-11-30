using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.Borrowing;

public sealed class BorrowingGetBookLoansService(IDatabaseConnections connections)
{
    public Result<GetBookLoansResponse> GetBookLoans(GetBookLoansRequest request)
    {
        #region Get Book Loans

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT br.AccessionNo,BookTitle,BookDesc AS Description,(Firstname || ' ' || Lastname) AS Borrower,NoCopies,DateBorrowed,Purpose,DueDate FROM tblborrow br JOIN tblbooks b ON br.AccessionNo=b.AccessionNo JOIN tblborrower bw ON br.BorrowerId=bw.BorrowerId WHERE BookTitle LIKE @search OR br.AccessionNo LIKE @search OR (Firstname || ' ' || Lastname) LIKE @search ORDER BY BorrowId DESC",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetBookLoansResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetBookLoansResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBookLoansResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
