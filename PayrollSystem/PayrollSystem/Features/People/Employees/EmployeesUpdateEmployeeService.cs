using Shared;
using System;
using System.Data;
using System.Linq;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.People.Employees;

public sealed class EmployeesUpdateEmployeeService(IDatabaseConnections connections)
{
    public Result<UpdateEmployeeResponse> UpdateEmployee(UpdateEmployeeRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty() || request.Firstname.IsNullOrEmpty()
            || request.Lastname.IsNullOrEmpty()
            || request.MiddleName.IsNullOrEmpty()
            || request.Address.IsNullOrEmpty()
            || request.Contact.IsNullOrEmpty()
            || request.Status.IsNullOrEmpty()
            || request.BirthPlace.IsNullOrEmpty()
            || request.Age.IsNullOrEmpty()
            || request.EmergencyContact.IsNullOrEmpty()
            || request.DailyRate.IsNullOrEmpty()
            || request.Position.IsNullOrEmpty())
            return Result<UpdateEmployeeResponse>.ValidationError("One of the box is empty. Data is required.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            if (connection.ExecuteScalar<long>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM employee WHERE emp_code=@code",
                ("@code", request.Code))) == 0)
                return Result<UpdateEmployeeResponse>.NotFoundError("Employee not found.");

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE employee SET emp_fname=@firstname,emp_lname=@lastname,emp_mname=@middle,address=@address,contact=@contact,status=@status,birth_date=@birth,birth_place=@place,emp_sex=@gender,emp_age=@age,emerg_contct=@emergency WHERE emp_code=@code",
                ("@code", request.Code),
                ("@firstname", request.Firstname),
                ("@lastname", request.Lastname),
                ("@middle", request.MiddleName),
                ("@address", request.Address),
                ("@contact", request.Contact),
                ("@status", request.Status),
                ("@birth", request.BirthDate),
                ("@place", request.BirthPlace),
                ("@gender", request.Gender),
                ("@age", request.Age),
                ("@emergency", request.EmergencyContact)));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE employee_workinfo SET d_rate=@rate,p_method=@method,position=@position,w_status=@status,d_hired=@hired WHERE emp_code=@code",
                ("@code", request.Code),
                ("@rate", request.DailyRate),
                ("@method", request.PaymentMethod),
                ("@position", request.Position),
                ("@status", request.WorkStatus),
                ("@hired", request.HiredDate)));

            transaction.Commit();

            return Result<UpdateEmployeeResponse>.Success(new(request.Code), "Data has been updated in the database.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateEmployeeResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateEmployeeResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
