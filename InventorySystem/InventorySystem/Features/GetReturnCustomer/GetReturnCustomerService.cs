using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetReturnCustomer;

public sealed class GetReturnCustomerService(IDatabaseConnections connections)
{
    public Result<GetReturnCustomerResponse> Execute(GetReturnCustomerRequest request)
    {
        #region Get Return Customer

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT p.SUPLIERCUSTOMERID AS ID,FIRSTNAME,LASTNAME,ADDRESS FROM tbltransaction t JOIN tblperson p ON t.SUPLIERCUSTOMERID=p.SUPLIERCUSTOMERID WHERE TRANSACTIONNUMBER=@id",
                ("@id", request.TransactionId));

            if (table.Rows.Count == 0)
                return Result<GetReturnCustomerResponse>.NotFoundError("Record not found.");

            return Result<GetReturnCustomerResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetReturnCustomerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnCustomerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
