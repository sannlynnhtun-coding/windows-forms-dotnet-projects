using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.QuickPayments;

public sealed class QuickPaymentsGetNextQuickPaymentNumberService(IDatabaseConnections connections)
{
    public Result<GetNextQuickPaymentNumberResponse> GetNextQuickPaymentNumber(GetNextQuickPaymentNumberRequest request)
    {
        #region Get Next Quick Payment Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "SELECT MAX(VOCHERNO) FROM LedgerPosting WHERE VOUCHERTYPE=@kind",
                ("@kind", "QUICK PAYMENT"));
            var value = connection.ExecuteScalar(command);

            return Result<GetNextQuickPaymentNumberResponse>.Success(
                new(
                value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(
                value) + 1)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetNextQuickPaymentNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextQuickPaymentNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
