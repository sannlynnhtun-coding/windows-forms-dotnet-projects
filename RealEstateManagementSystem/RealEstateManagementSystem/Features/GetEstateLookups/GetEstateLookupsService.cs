using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetEstateLookups;

public sealed class GetEstateLookupsService(IDatabaseConnections connections)
{
    public Result<GetEstateLookupsResponse> Execute(GetEstateLookupsRequest request)
    {
        #region Get Estate Lookups

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetEstateLookupsResponse>.Success(
                new(
                Sql.Read(connection, "SELECT GROUPID,GROUPNAME FROM ProductGroup"),
                Sql.Read(connection, "SELECT PRODUCTCOMPANYID,PRODUCTCOMPANYNAME FROM ProductCompany"),
                Sql.Read(connection, "SELECT UNITID,UNITNAME FROM Unit"),
                Sql.Read(connection, "SELECT TAXID,TAXNAME,TAXPER FROM Tax"),
                Sql.Read(connection, "SELECT ITEMID,ITEMNAME FROM ItemMaster"),
                Sql.Read(connection, "SELECT ACCOUNTID,ACCOUNTNAME,ACCOUNTGROUPNAME FROM Account")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetEstateLookupsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateLookupsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
