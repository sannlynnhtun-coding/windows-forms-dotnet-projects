using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Shared.LibraryLookups;

public sealed class LibraryLookupsGetBorrowerDetailsService(IDatabaseConnections connections)
{
    public Result<GetBorrowerDetailsResponse> GetBorrowerDetails(GetBorrowerDetailsRequest request)
    {
        #region Validate input

        if (request.BorrowerId.IsNullOrEmpty())
            return Result<GetBorrowerDetailsResponse>.NotFoundError("Record not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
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
