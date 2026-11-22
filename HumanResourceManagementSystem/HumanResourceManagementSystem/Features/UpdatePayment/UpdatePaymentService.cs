using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.UpdatePayment;

public sealed class UpdatePaymentService(IDatabaseConnections connections)
{
    public Result<UpdatePaymentResponse> Execute(UpdatePaymentRequest request)
    {
        #region Validate input

        if (request.PAYID.IsNullOrEmpty() || request.EMPID.IsNullOrEmpty())
            return Result<UpdatePaymentResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Prepare operation data

        var salary = Shared.PaymentRules.Total(request.BASICSAL, request.INCENTIVES, request.APPRISAL);

        #endregion

        #region Validate input

        if (salary.IsError)
            return Result<UpdatePaymentResponse>.ValidationError(salary.Message);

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
                "UPDATE Pay_Details SET Emp_Id = @emp_Id,Sal_Date=@saldate,Basic_Sal=@basic,Incentives=@incentiv,Apprisal=@app,Tot_Sal=@totsal WHERE (Pay_Id = @value0)",
                ("@value0", request.PAYID),
                ("@emp_Id", request.EMPID),
                ("@saldate", request.SALDATE),
                ("@basic", request.BASICSAL),
                ("@incentiv", request.INCENTIVES),
                ("@app", request.APPRISAL),
                ("@totsal", total));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdatePaymentResponse>.NotFoundError("Record not found.");

            return Result<UpdatePaymentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<UpdatePaymentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdatePaymentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
