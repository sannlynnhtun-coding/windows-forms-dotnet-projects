using EmployeePayrollPayslip.Shared.Database;

namespace EmployeePayrollPayslip.Features.Enterprise.EmployeePayrollPayslip;

public sealed class EmployeePayrollPayslipShowEmployeePayrollPayslipService
{
    private readonly EmployeePayrollPayslipDatabase _database;

    public EmployeePayrollPayslipShowEmployeePayrollPayslipService(EmployeePayrollPayslipDatabase database)
    {
        _database = database;
    }

    public Result<ShowEmployeePayrollPayslipResponse> ShowEmployeePayrollPayslip(ShowEmployeePayrollPayslipRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<EmployeePayrollPayslipRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new EmployeePayrollPayslipRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowEmployeePayrollPayslipResponse>.Success(new ShowEmployeePayrollPayslipResponse(records));
    }
}
