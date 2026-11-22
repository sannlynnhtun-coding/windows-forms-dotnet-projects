using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.GetBorrowerDetails;

public sealed class GetBorrowerDetailsService(IDatabaseConnections connections)
{
    public Result<GetBorrowerDetailsResponse> Execute(GetBorrowerDetailsRequest request)
    {
        #region Get Borrower Details

        if (request.BorrowerId.IsNullOrEmpty())
            return Result<GetBorrowerDetailsResponse>.NotFoundError("Record not found.");

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT * FROM tblborrower WHERE BorrowerId=@id",
                ("@id", request.BorrowerId));

            if (table.Rows.Count == 0)
                return Result<GetBorrowerDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetBorrowerDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetBorrowerDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBorrowerDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
