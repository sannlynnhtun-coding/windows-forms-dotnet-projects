using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.UpdateEmployee;

public sealed class UpdateEmployeeService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<UpdateEmployeeResponse> Execute(UpdateEmployeeRequest request)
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
            return Result<UpdateEmployeeResponse>.ValidationError("All employee fields are required.");

        if (!decimal.TryParse(request.DailyRate, out decimal rate) || rate < 0)
            return Result<UpdateEmployeeResponse>.InvalidDataError("Enter a valid daily rate.");

        if (!LeaveRules.Adult(request.BirthDate, clock.GetLocalNow().Date))
            return Result<UpdateEmployeeResponse>.ValidationError("You must be at least 18 years old.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var exists = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM employee WHERE EMPID=@id",
                ("@id", request.Id)))
                if (Convert.ToInt32(exists.ExecuteScalar()) == 0)
                    return Result<UpdateEmployeeResponse>.NotFoundError("Employee not found.");

            using (var command = Sql.Command(
                connection,
                transaction,
                "UPDATE employee SET emp_fname=@first,emp_lname=@last,emp_mname=@middle,address=@address,contact=@contact,status=@status,birth_date=@birth,birth_place=@place,emp_sex=@gender,emerg_contct=@emergency WHERE EMPID=@id",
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
                "UPDATE employee_workinfo SET d_rate=@rate,p_method=@method,position=@position,d_hired=@hired,DEPARTMENT=@department,w_type=@worktype WHERE EMPID=@id",
                ("@id", request.Id),
                ("@rate", rate),
                ("@method", request.PaymentMethod),
                ("@position", request.Position),
                ("@hired", request.HiredDate.Date),
                ("@department", request.Department),
                ("@worktype", request.WorkType)))
                command.ExecuteNonQuery();

            transaction.Commit();

            return Result<UpdateEmployeeResponse>.Success(new(request.Id), "Employee has been saved in the database.");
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
