using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetPayments;

public sealed class GetPaymentsService(IDatabaseConnections connections)
{
    public Result<GetPaymentsResponse> Execute(GetPaymentsRequest request)
    {
        #region Get Payments

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT Pay_Details.Pay_Id, Emp_Details.Full_Name, Pay_Details.Emp_Id, Pay_Details.Sal_Date, Pay_Details.Basic_Sal, Pay_Details.Incentives, Pay_Details.Apprisal, Pay_Details.Tot_Sal FROM  Pay_Details INNER JOIN  Emp_Details ON Pay_Details.Emp_Id = Emp_Details.Emp_Id ");

            return Result<GetPaymentsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetPaymentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPaymentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
