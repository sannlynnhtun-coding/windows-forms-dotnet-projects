using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.Payroll.PayrollProcessing;

public sealed class PayrollProcessingGetPayrollHistoryService(IDatabaseConnections connections)
{
    public Result<GetPayrollHistoryResponse> GetPayrollHistory(GetPayrollHistoryRequest request)
    {
        #region Get Payroll History

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT DISTINCT p.trans_id, e.emp_code AS 'Assign Code', CONCAT(e.emp_fname,' ',e.emp_lname,' ',e.emp_mname) AS Employee, ew.d_rate AS DailyRate, p.num_days AS NumberOfDays, p.r_wage AS RateWage, p.gross_sal AS GrossIncome, od.total_ded AS TotalDeduction, p.net_income AS NetIncome, ew.position AS Postion, p.remarks AS Remarks, p.dateissued AS DateIssued FROM employee e JOIN payroll p ON e.emp_code=p.emp_code JOIN employee_workinfo ew ON p.emp_code=ew.emp_code JOIN other_deduction od ON p.trans_id=od.trans_id WHERE e.emp_fname LIKE @search OR e.emp_lname LIKE @search OR e.emp_code LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetPayrollHistoryResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetPayrollHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPayrollHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
