using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.ApplyLeave;

public sealed class ApplyLeaveService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<ApplyLeaveResponse> Execute(ApplyLeaveRequest request)
    {
        #region Validate input

        if (request.EmployeeId.IsNullOrEmpty() || request.ApplicationCode.IsNullOrEmpty())
            return Result<ApplyLeaveResponse>.ValidationError("Select an employee and application number.");

        if (request.Format is not ("With Pay" or "Without Pay"))
            return Result<ApplyLeaveResponse>.ValidationError("Select a leave format.");

        if (request.LeaveType is not ("Sick" or "Vacation" or "Funeral" or "Paternity" or "Maternity" or "AccidentOnDuty"))
            return Result<ApplyLeaveResponse>.ValidationError("Select a leave type.");

        #endregion

        #region Prepare operation data

        var days = LeaveRules.Duration(request.Start, request.End);

        #endregion

        #region Check operation result

        if (!days.IsSuccess)
            return Result<ApplyLeaveResponse>.ValidationError(days.Message);

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            decimal balance;
            string worktype;

            using (var employee = Sql.Command(
                connection,
                transaction,
                "SELECT e.REMAININGLEAVE,w.w_type FROM employee e JOIN employee_workinfo w ON e.EMPID=w.EMPID WHERE e.EMPID=@id FOR UPDATE",
                ("@id", request.EmployeeId)))
            using (var reader = employee.ExecuteReader())
            {
                if (!reader.Read())
                    return Result<ApplyLeaveResponse>.NotFoundError("Employee not found.");

                balance = Convert.ToDecimal(reader[0]);

                worktype = Convert.ToString(reader[1]);
            }

            if (request.Format == "With Pay" && worktype != "Regular")
                return Result<ApplyLeaveResponse>.ValidationError("Paid leave is available only to regular employees.");

            if (balance < days.Data)
                return Result<ApplyLeaveResponse>.ValidationError("Insufficient remaining leave.");

            string next = Sequences.Read(connection, transaction, "applicationcode", clock, true);

            if (next.IsNullOrZeroLength())
                return Result<ApplyLeaveResponse>.NotFoundError(
                    "The applicationcode numbering counter is not configured.");

            if (next != request.ApplicationCode)
                return Result<ApplyLeaveResponse>.DuplicateRecordError("Application number changed. Refresh and retry.");

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO `leave` (EMPID,LEAVECODE,LEAVEFORMAT,LEAVEAPPLIED,DATEFROM,DATETO,LEAVEDATE,LEAVEENDDATE,NODAYS,REASON,DAYOFFSCHEDULE,REMARKS,APPLIED,STATUS) VALUES (@id,@code,@format,@type,@from,@to,@start,@end,@days,@reason,@dayoff,'Approved',1,'Approved')",
                ("@id", request.EmployeeId),
                ("@code", next),
                ("@format", request.Format),
                ("@type", request.LeaveType),
                ("@from", request.TimeFrom),
                ("@to", request.TimeTo),
                ("@start", request.Start.Date),
                ("@end", request.End.Date),
                ("@days", days.Data),
                ("@reason", request.Reason),
                ("@dayoff", request.DayOff.Date)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "UPDATE employee SET ONLEAVE=1,REMAININGLEAVE=REMAININGLEAVE-@days WHERE EMPID=@id",
                ("@days", days.Data),
                ("@id", request.EmployeeId)))
                command.ExecuteNonQuery();

            Sequences.Advance(connection, transaction, "applicationcode");

            transaction.Commit();

            return Result<ApplyLeaveResponse>.Success(
                new(next, days.Data),
                "New leave of absence has saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<ApplyLeaveResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<ApplyLeaveResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
