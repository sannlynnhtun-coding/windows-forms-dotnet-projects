using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.Returns;

public sealed class ReturnsGetReturnedBooksService(IDatabaseConnections connections)
{
    public Result<GetReturnedBooksResponse> GetReturnedBooks(GetReturnedBooksRequest request)
    {
        #region Get Returned Books

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT bw.BorrowerId,Firstname,Lastname,DateBorrowed,b.AccessionNo,BookTitle,BookDesc,DateReturned FROM tblreturn r JOIN tblborrow br ON r.BorrowId=br.BorrowId JOIN tblbooks b ON br.AccessionNo=b.AccessionNo JOIN tblborrower bw ON br.BorrowerId=bw.BorrowerId WHERE br.Status='Returned' AND (bw.BorrowerId LIKE @search OR b.AccessionNo LIKE @search OR Firstname LIKE @search OR Lastname LIKE @search OR BookTitle LIKE @search) ORDER BY ReturnId DESC",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetReturnedBooksResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetReturnedBooksResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnedBooksResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
