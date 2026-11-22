using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Payroll.Payments;

public sealed class PaymentsGetPaymentDetailsService(IDatabaseConnections connections)
{
    public Result<GetPaymentDetailsResponse> GetPaymentDetails(GetPaymentDetailsRequest request)
    {
        #region Get Payment Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT Pay_Details.Pay_Id, Emp_Details.Full_Name,Emp_Details.Emp_Id, Pay_Details.Emp_Id, Pay_Details.Sal_Date, Pay_Details.Basic_Sal, Pay_Details.Incentives,Pay_Details.Apprisal, Pay_Details.Tot_Sal FROM  Pay_Details INNER JOIN  Emp_Details ON Pay_Details.Emp_Id = Emp_Details.Emp_Id   WHERE Pay_Details.Pay_Id = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetPaymentDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetPaymentDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetPaymentDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPaymentDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
