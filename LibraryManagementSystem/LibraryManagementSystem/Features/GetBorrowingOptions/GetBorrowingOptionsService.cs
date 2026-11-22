using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.GetBorrowingOptions;

public sealed class GetBorrowingOptionsService(IDatabaseConnections connections)
{
    public Result<GetBorrowingOptionsResponse> Execute(GetBorrowingOptionsRequest request)
    {
        #region Get Borrowing Options

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var books = Sql.Read(connection, "SELECT AccessionNo FROM tblbooks WHERE Status='Available'");
            var borrowers = Sql.Read(connection, "SELECT BorrowerId FROM tblborrower WHERE Stats='Active'");

            return Result<GetBorrowingOptionsResponse>.Success(new(books, borrowers));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetBorrowingOptionsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBorrowingOptionsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
