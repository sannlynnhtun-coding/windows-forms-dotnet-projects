using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

public sealed class SuppliersUpdateSupplierService(IDatabaseConnections connections)
{
    public Result<UpdateSupplierResponse> UpdateSupplier(UpdateSupplierRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.ACCOUNTID, out var valueACCOUNTID))
            return Result<UpdateSupplierResponse>.ValidationError("Enter a valid accountid.");

        if (request.ACCOUNTNAME.IsNullOrEmpty())
            return Result<UpdateSupplierResponse>.ValidationError("Enter a name.");

        if (!int.TryParse(request.OPBAL, out var valueOPBAL))
            return Result<UpdateSupplierResponse>.ValidationError("Enter a valid opbal.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE Account SET ACCOUNTNAME=@ACCOUNTNAME,ADDRESS=@ADDRESS,PHONE=@PHONE,EMAIL=@EMAIL,EXTRA=@EXTRA,EXTRA1=@EXTRA1,OPBAL=@OPBAL,DC=@DC WHERE ACCOUNTID=@ACCOUNTID",
                ("@ACCOUNTID", valueACCOUNTID),
                ("@ACCOUNTNAME", request.ACCOUNTNAME),
                ("@ADDRESS", request.ADDRESS),
                ("@PHONE", request.PHONE),
                ("@EMAIL", request.EMAIL),
                ("@EXTRA", request.EXTRA),
                ("@EXTRA1", request.EXTRA1),
                ("@OPBAL", valueOPBAL),
                ("@DC", request.DC));

            if (connection.Execute(command) == 0)
                return Result<UpdateSupplierResponse>.NotFoundError("Record not found.");

            return Result<UpdateSupplierResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateSupplierResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateSupplierResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
