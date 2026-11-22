using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.Reports.PayrollReports;

public sealed class PayrollReportsGetWeeklyPayrollReportService(IDatabaseConnections connections)
{
    public Result<GetWeeklyPayrollReportResponse> GetWeeklyPayrollReport(GetWeeklyPayrollReportRequest request)
    {
        #region Get Weekly Payroll Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT CONCAT(  `emp_lname` ,  ' , ',  `emp_fname` ),`num_days` ,  `d_rate` ,  `r_wage` ,  `overtime` , `hol_pay` ,  `gross_sal` ,  `cash_ad` ,  `bread_vale` ,  `philhealth` ,  `deduct1` ,  `ded_amount1` , `deduct2` ,  `ded_amount2` ,  `deduct3` ,  `ded_amount3` ,  `total_ded` ,  `net_income` ,`dateissued` FROM  `employee` e,  `employee_workinfo` we,  `payroll` p,  `other_deduction` od WHERE e.`emp_code` = p.`emp_code` AND p.`emp_code` = we.`emp_code` AND p.`trans_id` = od.`trans_id` ");

            return Result<GetWeeklyPayrollReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetWeeklyPayrollReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetWeeklyPayrollReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
