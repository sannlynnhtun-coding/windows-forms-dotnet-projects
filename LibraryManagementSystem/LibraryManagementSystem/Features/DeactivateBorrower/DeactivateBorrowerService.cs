using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.DeactivateBorrower;

public sealed class DeactivateBorrowerService(IDatabaseConnections connections)
{
    public Result<DeactivateBorrowerResponse> Execute(DeactivateBorrowerRequest request)
    {
        #region Validate input

        if (request.BorrowerId.IsNullOrEmpty())
            return Result<DeactivateBorrowerResponse>.InvalidDataError("Select a borrower.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "UPDATE tblborrower SET Stats='NotActive' WHERE BorrowerId=@id",
                ("@id", request.BorrowerId));

            return command.ExecuteNonQuery() == 0 ? Result<DeactivateBorrowerResponse>.NotFoundError(
                "Borrower not found.") : Result<DeactivateBorrowerResponse>.Success(
                new(request.BorrowerId),
                "Borrower has been deleted in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeactivateBorrowerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeactivateBorrowerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
