using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using var command = connection.CreateSqlCommand(
                null,
                "SELECT TIMEDIFF(NOW(),DueDate) FROM tblborrow WHERE BorrowId=@id",
                ("@id", id));
            object value = command.ExecuteScalar();

            if (value is not TimeSpan duration)
                return Result<GetLoanOverdueDurationResponse>.NotFoundError("Loan not found.");

            return Result<GetLoanOverdueDurationResponse>.Success(new(duration, Math.Max(0, (int)duration.TotalHours)));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
