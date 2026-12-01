namespace EmployeePayrollPayslip.Features.Enterprise.EmployeePayrollPayslip;

public sealed class EmployeePayrollPayslipExecuteEmployeePayrollPayslipService
{
    private readonly EmployeePayrollPayslipTask _task;

    public EmployeePayrollPayslipExecuteEmployeePayrollPayslipService(EmployeePayrollPayslipTask task)
    {
        _task = task;
    }

    public Result<ExecuteEmployeePayrollPayslipResponse> ExecuteEmployeePayrollPayslip(ExecuteEmployeePayrollPayslipRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
