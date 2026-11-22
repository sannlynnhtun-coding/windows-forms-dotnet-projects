using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.CreateEmployee;

public sealed class CreateEmployeeService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<CreateEmployeeResponse> Execute(CreateEmployeeRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Firstname.IsNullOrEmpty()
            || request.Lastname.IsNullOrEmpty()
            || request.MiddleName.IsNullOrEmpty()
            || request.Address.IsNullOrEmpty()
            || request.Contact.IsNullOrEmpty()
            || request.Status.IsNullOrEmpty()
            || request.BirthPlace.IsNullOrEmpty()
            || request.EmergencyContact.IsNullOrEmpty()
            || request.PaymentMethod.IsNullOrEmpty()
            || request.Position.IsNullOrEmpty()
            || request.Department.IsNullOrEmpty()
            || request.WorkType.IsNullOrEmpty())
            return Result<CreateEmployeeResponse>.ValidationError("All employee fields are required.");

        if (!decimal.TryParse(request.DailyRate, out decimal rate) || rate < 0)
            return Result<CreateEmployeeResponse>.InvalidDataError("Enter a valid daily rate.");

        if (!LeaveRules.Adult(request.BirthDate, clock.GetLocalNow().Date))
            return Result<CreateEmployeeResponse>.ValidationError("You must be at least 18 years old.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string next = Sequences.Read(connection, transaction, "employee", clock, true);

            if (next.IsNullOrZeroLength())
                return Result<CreateEmployeeResponse>.NotFoundError("Employee numbering is not configured.");

            if (request.Id != next)
                return Result<CreateEmployeeResponse>.DuplicateRecordError(
                    "Employee number changed. Refresh and retry.");

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO employee (EMPID,emp_fname,emp_lname,emp_mname,address,contact,status,birth_date,birth_place,emp_sex,emerg_contct,REMAININGLEAVE,DEFAULTLEAVE,ONLEAVE) VALUES (@id,@first,@last,@middle,@address,@contact,@status,@birth,@place,@gender,@emergency,30,30,0)",
                ("@id", request.Id),
                ("@first", request.Firstname),
                ("@last", request.Lastname),
                ("@middle", request.MiddleName),
                ("@address", request.Address),
                ("@contact", request.Contact),
                ("@status", request.Status),
                ("@birth", request.BirthDate.Date),
                ("@place", request.BirthPlace),
                ("@gender", request.Gender),
                ("@emergency", request.EmergencyContact)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO employee_workinfo (EMPID,d_rate,p_method,position,d_hired,DEPARTMENT,w_type) VALUES (@id,@rate,@method,@position,@hired,@department,@worktype)",
                ("@id", request.Id),
                ("@rate", rate),
                ("@method", request.PaymentMethod),
                ("@position", request.Position),
                ("@hired", request.HiredDate.Date),
                ("@department", request.Department),
                ("@worktype", request.WorkType)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblleaveinfo (EMPID,LEAVEDAYS,REASONS) VALUES (@id,15,'SICK'),(@id,15,'Vacation')",
                ("@id", request.Id)))
                command.ExecuteNonQuery();

            Sequences.Advance(connection, transaction, "employee");

            transaction.Commit();

            return Result<CreateEmployeeResponse>.Success(new(request.Id), "Employee has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateEmployeeResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateEmployeeResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
