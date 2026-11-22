using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetCategoriesService(IDatabaseConnections connections)
{
    public Result<GetCategoriesResponse> GetCategories(GetCategoriesRequest request)
    {
        #region Get Categories

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT ID,DESCRIPTION AS Category FROM tblsettings WHERE PARA='Category'");

            return Result<GetCategoriesResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetCategoriesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCategoriesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
