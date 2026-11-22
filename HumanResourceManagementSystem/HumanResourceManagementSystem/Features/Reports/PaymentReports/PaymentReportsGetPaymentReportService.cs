using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Reports.PaymentReports;

public sealed class PaymentReportsGetPaymentReportService(IDatabaseConnections connections)
{
    public Result<GetPaymentReportResponse> GetPaymentReport(GetPaymentReportRequest request)
    {
        #region Get Payment Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT        Pay_Details.Pay_Id, Pay_Details.Emp_Id, Pay_Details.Sal_Date, Pay_Details.Basic_Sal, Pay_Details.Incentives, Pay_Details.Apprisal, Pay_Details.Tot_Sal, \n                         Emp_Details.Full_Name, Emp_Details.Basic_sal AS Expr1, Emp_Details.Designation\nFROM            Pay_Details INNER JOIN\n                         Emp_Details ON Pay_Details.Emp_Id = Emp_Details.Emp_Id\nWHERE        (Pay_Details.Emp_Id = @empid) AND (Pay_Details.Sal_Date = @saldat)",
                ("@empid", request.EmployeeId),
                ("@saldat", request.SalaryDate.Date));

            return Result<GetPaymentReportResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetPaymentReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPaymentReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
