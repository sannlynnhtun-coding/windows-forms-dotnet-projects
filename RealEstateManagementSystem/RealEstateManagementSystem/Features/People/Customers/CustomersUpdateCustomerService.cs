using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.People.Customers;

public sealed class CustomersUpdateCustomerService(IDatabaseConnections connections)
{
    public Result<UpdateCustomerResponse> UpdateCustomer(UpdateCustomerRequest request)
    {
        #region Validate input

        if (request.CUSTOMERNAME.IsNullOrEmpty())
            return Result<UpdateCustomerResponse>.ValidationError("Enter a name.");

        if (!int.TryParse(request.CUSTOMERID, out var valueCUSTOMERID))
            return Result<UpdateCustomerResponse>.ValidationError("Enter a valid customerid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Customer SET CUSTOMERNAME=@CUSTOMERNAME,ADDRESS=@ADDRESS,PHONENO=@PHONENO,MOBILENO=@MOBILENO,EMAIL=@EMAIL,EXTRADETAIL=@EXTRADETAIL,EXTRADETAIL1=@EXTRADETAIL1 WHERE CUSTOMERID=@CUSTOMERID",
                ("@CUSTOMERNAME", request.CUSTOMERNAME),
                ("@ADDRESS", request.ADDRESS),
                ("@PHONENO", request.PHONENO),
                ("@MOBILENO", request.MOBILENO),
                ("@EMAIL", request.EMAIL),
                ("@EXTRADETAIL", request.EXTRADETAIL),
                ("@EXTRADETAIL1", request.EXTRADETAIL1),
                ("@CUSTOMERID", valueCUSTOMERID));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateCustomerResponse>.NotFoundError("Record not found.");

            return Result<UpdateCustomerResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdateCustomerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateCustomerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
