using Shared;
using System;
using System.Data;
using System.Linq;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.Payroll.PayrollProcessing;

public sealed class PayrollProcessingGetNextPayrollNumberService(IDatabaseConnections connections)
{
    public Result<GetNextPayrollNumberResponse> GetNextPayrollNumber(GetNextPayrollNumberRequest request)
    {
        #region Get Next Payroll Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "SELECT (autoname || strnum) FROM autonumber WHERE id=1");
            var number = Convert.ToString(connection.ExecuteScalar(command));

            return number.IsNullOrZeroLength() ? Result<GetNextPayrollNumberResponse>.NotFoundError(
                "Payroll numbering is not configured.") : Result<GetNextPayrollNumberResponse>.Success(
                new(
                number));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetNextPayrollNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextPayrollNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
