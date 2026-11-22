using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.CreateEmployee;

public sealed class CreateEmployeeService(IDatabaseConnections connections)
{
    public Result<CreateEmployeeResponse> Execute(CreateEmployeeRequest request)
    {
        #region Validate input

        if (request.EMPID.IsNullOrEmpty() || request.DEPID.IsNullOrEmpty()
            || request.NIC.IsNullOrEmpty())
            return Result<CreateEmployeeResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Prepare operation data

        int age = Shared.EmployeeRules.Age(request.DOB, DateTime.Today);

        #endregion

        #region Validate input

        if (age < 0)
            return Result<CreateEmployeeResponse>.ValidationError("Birth date cannot be in the future.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "INSERT INTO Emp_Details VALUES(@Emp_Id,@Dep_Id,@NIC,@conf,@First_Name,@Last_Name,@Full_Name,@Sex,@msta,@Age,@DOB,@Address,@City,@Country,@Bus_Number,@Home_Number,@basic,@designation)",
                ("@Emp_Id", request.EMPID),
                ("@Dep_Id", request.DEPID),
                ("@NIC", request.NIC),
                ("@conf", request.CONFIRM),
                ("@First_Name", request.FIRSTNAME),
                ("@Last_Name", request.LASTNAME),
                ("@Full_Name", request.FULLNAME),
                ("@Sex", request.SEX),
                ("@msta", request.MSTATUS),
                ("@Age", age),
                ("@DOB", request.DOB),
                ("@Address", request.ADDRESS),
                ("@City", request.CITY),
                ("@Country", request.COUNTRY),
                ("@Bus_Number", request.BUSNUMBER),
                ("@Home_Number", request.HOMENUMBER),
                ("@basic", request.BASIC),
                ("@designation", request.DESIGNATION));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreateEmployeeResponse>.NotFoundError("Record not found.");

            return Result<CreateEmployeeResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
