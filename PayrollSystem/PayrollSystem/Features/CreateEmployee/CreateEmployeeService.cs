using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.CreateEmployee;

public sealed class CreateEmployeeService(IDatabaseConnections connections)
{
    public Result<CreateEmployeeResponse> Execute(CreateEmployeeRequest request)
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
            return Result<CreateEmployeeResponse>.ValidationError("One of the box is empty. Data is required.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO employee (emp_code,emp_fname,emp_lname,emp_mname,address,contact,status,birth_date,birth_place,emp_sex,emp_age,emerg_contct) VALUES (@code,@firstname,@lastname,@middle,@address,@contact,@status,@birth,@place,@gender,@age,@emergency)",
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
                ("@emergency", request.EmergencyContact)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO employee_workinfo (emp_code,d_rate,p_method,position,w_status,d_hired) VALUES (@code,@rate,@method,@position,@status,@hired)",
                ("@code", request.Code),
                ("@rate", request.DailyRate),
                ("@method", request.PaymentMethod),
                ("@position", request.Position),
                ("@status", request.WorkStatus),
                ("@hired", request.HiredDate)))
                command.ExecuteNonQuery();

            transaction.Commit();

            return Result<CreateEmployeeResponse>.Success(new(request.Code), "Data has been saved in the database.");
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
