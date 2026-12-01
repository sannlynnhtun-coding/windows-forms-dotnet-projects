using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Units;

public sealed class UnitsCreateUnitService(IDatabaseConnections connections)
{
    public Result<CreateUnitResponse> CreateUnit(CreateUnitRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.UNITID, out var valueUNITID))
            return Result<CreateUnitResponse>.ValidationError("Enter a valid unitid.");

        if (request.UNITNAME.IsNullOrEmpty())
            return Result<CreateUnitResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "INSERT INTO Unit(UNITID,UNITNAME) VALUES(@UNITID,@UNITNAME)",
                ("@UNITID", valueUNITID),
                ("@UNITNAME", request.UNITNAME));

            if (connection.Execute(command) == 0)
                return Result<CreateUnitResponse>.NotFoundError("Record not found.");

            return Result<CreateUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateUnitResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateUnitResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
