using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Shared.LibraryLookups;

public sealed class LibraryLookupsGetBookDetailsService(IDatabaseConnections connections)
{
    public Result<GetBookDetailsResponse> GetBookDetails(GetBookDetailsRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty())
            return Result<GetBookDetailsResponse>.NotFoundError("Record not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT b.*,c.Category FROM tblbooks b JOIN tblcategory c ON b.CategoryId=c.CategoryId WHERE AccessionNo=@id",
                ("@id", request.AccessionNo));

            if (table.Rows.Count == 0)
                return Result<GetBookDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetBookDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetBookDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBookDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
