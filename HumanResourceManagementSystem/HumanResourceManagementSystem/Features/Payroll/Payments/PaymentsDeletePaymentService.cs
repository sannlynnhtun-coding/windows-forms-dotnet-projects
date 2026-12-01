using Shared;
using System;
using System.Data;
using System.Linq;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Payroll.Payments;

public sealed class PaymentsDeletePaymentService(IDatabaseConnections connections)
{
    public Result<DeletePaymentResponse> DeletePayment(DeletePaymentRequest request)
    {
        #region Validate input

        if (request.PAYID.IsNullOrEmpty())
            return Result<DeletePaymentResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "DELETE FROM Pay_Details WHERE Pay_Id = @value0",
                ("@value0", request.PAYID),
                ("@payid", request.PAYID));
            int count = connection.Execute(command);

            if (count == 0)
                return Result<DeletePaymentResponse>.NotFoundError("Record not found.");

            return Result<DeletePaymentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeletePaymentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeletePaymentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
