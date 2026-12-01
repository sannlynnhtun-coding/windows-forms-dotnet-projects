using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

public sealed class SuppliersCreateSupplierService(IDatabaseConnections connections)
{
    public Result<CreateSupplierResponse> CreateSupplier(CreateSupplierRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.ACCOUNTID, out var valueACCOUNTID))
            return Result<CreateSupplierResponse>.ValidationError("Enter a valid accountid.");

        if (request.ACCOUNTNAME.IsNullOrEmpty())
            return Result<CreateSupplierResponse>.ValidationError("Enter a name.");

        if (!int.TryParse(request.OPBAL, out var valueOPBAL))
            return Result<CreateSupplierResponse>.ValidationError("Enter a valid opbal.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "INSERT INTO Account(ACCOUNTID,ACCOUNTNAME,ADDRESS,PHONE,EMAIL,EXTRA,EXTRA1,OPBAL,DC,ACCOUNTGROUPID,ACCOUNTGROUPNAME) VALUES(@ACCOUNTID,@ACCOUNTNAME,@ADDRESS,@PHONE,@EMAIL,@EXTRA,@EXTRA1,@OPBAL,@DC,33,'SUPPLIERS')",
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
                return Result<CreateSupplierResponse>.NotFoundError("Record not found.");

            return Result<CreateSupplierResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateSupplierResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateSupplierResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
