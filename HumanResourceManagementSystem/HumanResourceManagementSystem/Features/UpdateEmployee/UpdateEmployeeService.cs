using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.UpdateEmployee;

public sealed class UpdateEmployeeService(IDatabaseConnections connections)
{
    public Result<UpdateEmployeeResponse> Execute(UpdateEmployeeRequest request)
    {
        #region Validate input

        if (request.EMPID.IsNullOrEmpty() || request.DEPID.IsNullOrEmpty()
            || request.NIC.IsNullOrEmpty())
            return Result<UpdateEmployeeResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Prepare operation data

        int age = Shared.EmployeeRules.Age(request.DOB, DateTime.Today);

        #endregion

        #region Validate input

        if (age < 0)
            return Result<UpdateEmployeeResponse>.ValidationError("Birth date cannot be in the future.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "UPDATE Emp_Details SET Dep_Id = @dep_Id, NIC= @nic, Confirmation=@conf, First_Name=@fname, Last_Name=@lname, Full_Name=@fullname, Sex=@sex, M_Sta=@msta, Age=@age, D_O_Birth=@dob, Address=@address, City=@city, Country=@country, Business_Number=@bnum, Basic_sal=@basic,Designation=@designation WHERE (Emp_Id = @empid)",
                ("@empid", request.EMPID),
                ("@dep_Id", request.DEPID),
                ("@nic", request.NIC),
                ("@conf", request.CONFIRM),
                ("@fname", request.FIRSTNAME),
                ("@lname", request.LASTNAME),
                ("@fullname", request.FULLNAME),
                ("@sex", request.SEX),
                ("@msta", request.MSTATUS),
                ("@age", age),
                ("@dob", request.DOB),
                ("@address", request.ADDRESS),
                ("@city", request.CITY),
                ("@country", request.COUNTRY),
                ("@bnum", request.BUSNUMBER),
                ("@basic", request.BASIC),
                ("@designation", request.DESIGNATION));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateEmployeeResponse>.NotFoundError("Record not found.");

            return Result<UpdateEmployeeResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
