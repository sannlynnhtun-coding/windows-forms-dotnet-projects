using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetNextQuickReceiptNumber;

public sealed class GetNextQuickReceiptNumberService(IDatabaseConnections connections)
{
    public Result<GetNextQuickReceiptNumberResponse> Execute(GetNextQuickReceiptNumberRequest request)
    {
        #region Get Next Quick Receipt Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "SELECT MAX(VOCHERNO) FROM LedgerPosting WHERE VOUCHERTYPE=@kind",
                ("@kind", "QUICK RECEIPT"));
            var value = command.ExecuteScalar();

            return Result<GetNextQuickReceiptNumberResponse>.Success(
                new(
                value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(
                value) + 1)));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextQuickReceiptNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextQuickReceiptNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
