using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.People.Borrowers;

public sealed class BorrowersDeactivateBorrowerService(IDatabaseConnections connections)
{
    public Result<DeactivateBorrowerResponse> DeactivateBorrower(DeactivateBorrowerRequest request)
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

            var command = connection.Sql(
                null,
                "UPDATE tblborrower SET Stats='NotActive' WHERE BorrowerId=@id",
                ("@id", request.BorrowerId));

            return connection.Execute(command) == 0 ? Result<DeactivateBorrowerResponse>.NotFoundError(
                "Borrower not found.") : Result<DeactivateBorrowerResponse>.Success(
                new(request.BorrowerId),
                "Borrower has been deleted in the database.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
