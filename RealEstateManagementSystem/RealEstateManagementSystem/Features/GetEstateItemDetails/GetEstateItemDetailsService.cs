using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetEstateItemDetails;

public sealed class GetEstateItemDetailsService(IDatabaseConnections connections)
{
    public Result<GetEstateItemDetailsResponse> Execute(GetEstateItemDetailsRequest request)
    {
        #region Get Estate Item Details

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = Sql.Read(connection, "SELECT * FROM ItemMaster WHERE ITEMID=@id", ("@id", request.Id));

            if (rows.Rows.Count == 0)
                return Result<GetEstateItemDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetEstateItemDetailsResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetEstateItemDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateItemDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
