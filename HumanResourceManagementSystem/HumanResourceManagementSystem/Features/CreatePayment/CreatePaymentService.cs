using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.CreatePayment;

public sealed class CreatePaymentService(IDatabaseConnections connections)
{
    public Result<CreatePaymentResponse> Execute(CreatePaymentRequest request)
    {
        #region Validate input

        if (request.PAYID.IsNullOrEmpty() || request.EMPID.IsNullOrEmpty())
            return Result<CreatePaymentResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Prepare operation data

        var salary = Shared.PaymentRules.Total(request.BASICSAL, request.INCENTIVES, request.APPRISAL);

        #endregion

        #region Validate input

        if (salary.IsError)
            return Result<CreatePaymentResponse>.ValidationError(salary.Message);

        #endregion

        #region Prepare operation data

        decimal total = salary.Data;

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "INSERT INTO Pay_Details VALUES( @payid, @Emp_Id, @DateTime, @basic, @incentive, @apprasal, @totsal)",
                ("@payid", request.PAYID),
                ("@Emp_Id", request.EMPID),
                ("@DateTime", request.SALDATE),
                ("@basic", request.BASICSAL),
                ("@incentive", request.INCENTIVES),
                ("@apprasal", request.APPRISAL),
                ("@totsal", total));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreatePaymentResponse>.NotFoundError("Record not found.");

            return Result<CreatePaymentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<CreatePaymentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreatePaymentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
