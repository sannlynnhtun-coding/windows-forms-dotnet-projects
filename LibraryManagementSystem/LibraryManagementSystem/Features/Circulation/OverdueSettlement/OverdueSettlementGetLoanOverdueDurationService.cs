using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

public sealed class OverdueSettlementGetLoanOverdueDurationService(IDatabaseConnections connections)
{
    public Result<GetLoanOverdueDurationResponse> GetLoanOverdueDuration(GetLoanOverdueDurationRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.LoanId, out int id) || id <= 0)
            return Result<GetLoanOverdueDurationResponse>.InvalidDataError("Select a loan.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "SELECT MAX(-3020399,MIN(3020399,unixepoch('now','localtime')-unixepoch(DueDate))) FROM tblborrow WHERE BorrowId=@id",
                ("@id", id));
            var seconds = connection.ExecuteScalar<long?>(command);

            if (seconds is null)
                return Result<GetLoanOverdueDurationResponse>.NotFoundError("Loan not found.");

            var duration = TimeSpan.FromSeconds(seconds.Value);

            return Result<GetLoanOverdueDurationResponse>.Success(new(duration, Math.Max(0, (int)duration.TotalHours)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetLoanOverdueDurationResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLoanOverdueDurationResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
