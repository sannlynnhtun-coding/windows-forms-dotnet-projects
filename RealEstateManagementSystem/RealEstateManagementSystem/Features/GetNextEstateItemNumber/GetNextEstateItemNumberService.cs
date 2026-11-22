using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetNextEstateItemNumber;

public sealed class GetNextEstateItemNumberService(IDatabaseConnections connections)
{
    public Result<GetNextEstateItemNumberResponse> Execute(GetNextEstateItemNumberRequest request)
    {
        #region Get Next Estate Item Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextEstateItemNumberResponse>.Success(
                new(
                RecordNumbers.Next(
                connection,
                null,
                "ItemMaster",
                "ITEMID")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextEstateItemNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextEstateItemNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
