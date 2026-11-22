using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.People.Customers;

public sealed class CustomersCreateCustomerService(IDatabaseConnections connections)
{
    public Result<CreateCustomerResponse> CreateCustomer(CreateCustomerRequest request)
    {
        #region Validate input

        if (request.CUSTOMERNAME.IsNullOrEmpty())
            return Result<CreateCustomerResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Customer(CUSTOMERNAME,ADDRESS,PHONENO,MOBILENO,EMAIL,EXTRADETAIL,EXTRADETAIL1) VALUES(@CUSTOMERNAME,@ADDRESS,@PHONENO,@MOBILENO,@EMAIL,@EXTRADETAIL,@EXTRADETAIL1)",
                ("@CUSTOMERNAME", request.CUSTOMERNAME),
                ("@ADDRESS", request.ADDRESS),
                ("@PHONENO", request.PHONENO),
                ("@MOBILENO", request.MOBILENO),
                ("@EMAIL", request.EMAIL),
                ("@EXTRADETAIL", request.EXTRADETAIL),
                ("@EXTRADETAIL1", request.EXTRADETAIL1));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateCustomerResponse>.NotFoundError("Record not found.");

            return Result<CreateCustomerResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateCustomerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateCustomerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
