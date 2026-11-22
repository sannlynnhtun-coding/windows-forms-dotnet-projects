using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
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

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM Pay_Details WHERE Pay_Id = @value0",
                ("@value0", request.PAYID),
                ("@payid", request.PAYID));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<DeletePaymentResponse>.NotFoundError("Record not found.");

            return Result<DeletePaymentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
