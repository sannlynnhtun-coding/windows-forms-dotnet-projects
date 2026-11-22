using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.UpdateEmployee;

public sealed class UpdateEmployeeService(IDatabaseConnections connections)
{
    public Result<UpdateEmployeeResponse> Execute(UpdateEmployeeRequest request)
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

            using (var exists = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM employee WHERE emp_code=@code",
                ("@code", request.Code)))
                if (Convert.ToInt64(exists.ExecuteScalar()) == 0)
                    return Result<UpdateEmployeeResponse>.NotFoundError("Employee not found.");

            using (var command = Sql.Command(
                connection,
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
                ("@emergency", request.EmergencyContact)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "UPDATE employee_workinfo SET d_rate=@rate,p_method=@method,position=@position,w_status=@status,d_hired=@hired WHERE emp_code=@code",
                ("@code", request.Code),
                ("@rate", request.DailyRate),
                ("@method", request.PaymentMethod),
                ("@position", request.Position),
                ("@status", request.WorkStatus),
                ("@hired", request.HiredDate)))
                command.ExecuteNonQuery();

            transaction.Commit();

            return Result<UpdateEmployeeResponse>.Success(new(request.Code), "Data has been updated in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
