using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using var command = connection.CreateSqlCommand(
                null,
                "SELECT CONCAT(autoname,strnum) FROM autonumber WHERE id=1");
            var number = Convert.ToString(command.ExecuteScalar());

            return number.IsNullOrZeroLength() ? Result<GetNextPayrollNumberResponse>.NotFoundError(
                "Payroll numbering is not configured.") : Result<GetNextPayrollNumberResponse>.Success(
                new(
                number));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
