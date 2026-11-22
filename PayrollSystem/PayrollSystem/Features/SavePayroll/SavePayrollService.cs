using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.SavePayroll;

public sealed class SavePayrollService(IDatabaseConnections connections)
{
    public Result<SavePayrollResponse> Execute(SavePayrollRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty() || request.Days.IsNullOrEmpty()
            || request.TransactionId.IsNullOrEmpty())
            return Result<SavePayrollResponse>.ValidationError(
                "Employee, number of days, and payroll number are required.");

        #endregion

        #region Prepare operation data

        var calculation = PayrollCalculation.Calculate(
            request.DailyRate,
            request.Days,
            request.OvertimeHours,
            request.HolidayDays,
            request.CashAdvance,
            request.Philhealth,
            request.Pagibig,
            request.Deduction1,
            request.Deduction2,
            request.Deduction3,
            request.Deduction4);

        #endregion

        #region Check operation result

        if (!calculation.IsSuccess)
            return Result<SavePayrollResponse>.ValidationError(calculation.Message);

        #endregion

        #region Prepare operation data

        decimal bread = 0;

        #endregion

        #region Validate input

        if (!request.BreadVale.IsNullOrEmpty() && !decimal.TryParse(request.BreadVale, out bread))
            return Result<SavePayrollResponse>.InvalidDataError("Enter a valid bread vale amount.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            using (var employee = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM employee WHERE emp_code=@code",
                ("@code", request.Code)))
                if (Convert.ToInt64(employee.ExecuteScalar()) == 0)
                    return Result<SavePayrollResponse>.NotFoundError("Employee not found.");

            string number;

            using (var sequence = Sql.Command(
                connection,
                transaction,
                "SELECT CONCAT(autoname,strnum) FROM autonumber WHERE id=1 FOR UPDATE"))
                number = Convert.ToString(sequence.ExecuteScalar());

            if (number.IsNullOrZeroLength())
                return Result<SavePayrollResponse>.NotFoundError("Payroll numbering is not configured.");

            if (number != request.TransactionId)
                return Result<SavePayrollResponse>.DuplicateRecordError(
                    "Payroll number changed. Refresh and save again.");

            var amount = calculation.Data;

            static decimal Number(string value) => value.IsNullOrEmpty() ? 0m : decimal.Parse(value);

            using (var deductions = Sql.Command(
                connection,
                transaction,
                "INSERT INTO other_deduction (emp_code,trans_id,deduct1,ded_amount1,deduct2,ded_amount2,deduct3,ded_amount3,deduct4,ded_amount4,total_ded) VALUES (@code,@number,@n1,@a1,@n2,@a2,@n3,@a3,@n4,@a4,@total)",
                ("@code", request.Code),
                ("@number", number),
                ("@n1", request.DeductionName1),
                ("@a1", Number(request.Deduction1)),
                ("@n2", request.DeductionName2),
                ("@a2", Number(request.Deduction2)),
                ("@n3", request.DeductionName3),
                ("@a3", Number(request.Deduction3)),
                ("@n4", request.DeductionName4),
                ("@a4", Number(request.Deduction4)),
                ("@total", amount.Deductions)))
                deductions.ExecuteNonQuery();

            using (var payroll = Sql.Command(
                connection,
                transaction,
                "INSERT INTO payroll (emp_code,num_days,r_wage,overtime,hol_pay,gross_sal,cash_ad,bread_vale,philhealth,`pag-ibig`,net_income,remarks,dateissued,trans_id) VALUES (@code,@days,@wage,@ot,@holiday,@gross,@advance,@bread,@phic,@pagibig,@net,@remarks,NOW(),@number)",
                ("@code", request.Code),
                ("@days", Number(request.Days)),
                ("@wage", amount.RateWage),
                ("@ot", amount.Overtime),
                ("@holiday", amount.HolidayPay),
                ("@gross", amount.Gross),
                ("@advance", Number(request.CashAdvance)),
                ("@bread", bread),
                ("@phic", Number(request.Philhealth)),
                ("@pagibig", Number(request.Pagibig)),
                ("@net", amount.Net),
                ("@remarks", request.Remarks),
                ("@number", number)))
                payroll.ExecuteNonQuery();

            using (var sequence = Sql.Command(
                connection,
                transaction,
                "UPDATE autonumber SET strnum=strnum+`increment` WHERE id=1"))
                sequence.ExecuteNonQuery();

            transaction.Commit();

            return Result<SavePayrollResponse>.Success(new(number), "Data has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<SavePayrollResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<SavePayrollResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
