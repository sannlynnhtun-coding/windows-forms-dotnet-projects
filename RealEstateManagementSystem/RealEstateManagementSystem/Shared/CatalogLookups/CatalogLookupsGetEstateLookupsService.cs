using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetEstateLookupsService(IDatabaseConnections connections)
{
    public Result<GetEstateLookupsResponse> GetEstateLookups(GetEstateLookupsRequest request)
    {
        #region Get Estate Lookups

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetEstateLookupsResponse>.Success(
                new(
                connection.ReadTable("SELECT GROUPID,GROUPNAME FROM ProductGroup"),
                connection.ReadTable("SELECT PRODUCTCOMPANYID,PRODUCTCOMPANYNAME FROM ProductCompany"),
                connection.ReadTable("SELECT UNITID,UNITNAME FROM Unit"),
                connection.ReadTable("SELECT TAXID,TAXNAME,TAXPER FROM Tax"),
                connection.ReadTable("SELECT ITEMID,ITEMNAME FROM ItemMaster"),
                connection.ReadTable("SELECT ACCOUNTID,ACCOUNTNAME,ACCOUNTGROUPNAME FROM Account")));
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
