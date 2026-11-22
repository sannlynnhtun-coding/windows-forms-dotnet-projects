using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.UpdateCategory;

public sealed class UpdateCategoryService(IDatabaseConnections connections)
{
    public Result<UpdateCategoryResponse> Execute(UpdateCategoryRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Name.IsNullOrEmpty())
            return Result<UpdateCategoryResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string oldName;

            using (var get = Sql.Command(
                connection,
                transaction,
                "SELECT DESCRIPTION FROM tblsettings WHERE ID=@id AND PARA='Category' FOR UPDATE",
                ("@id", request.Id)))
            {
                var value = get.ExecuteScalar();

                if (value is null)
                    return Result<UpdateCategoryResponse>.NotFoundError("Category not found.");

                oldName = Convert.ToString(value);
            }

            using (var edit = Sql.Command(
                connection,
                transaction,
                "UPDATE tblsettings SET DESCRIPTION=@name WHERE ID=@id",
                ("@name", request.Name),
                ("@id", request.Id)))
                edit.ExecuteNonQuery();

            using (var seq = Sql.Command(
                connection,
                transaction,
                "UPDATE tblautonumber SET DESCRIPTION=@name WHERE DESCRIPTION=@old",
                ("@name", request.Name),
                ("@old", oldName)))
                seq.ExecuteNonQuery();

            using (var items = Sql.Command(
                connection,
                transaction,
                "UPDATE tblitems SET TYPE=@name WHERE TYPE=@old",
                ("@name", request.Name),
                ("@old", oldName)))
                items.ExecuteNonQuery();

            transaction.Commit();

            return Result<UpdateCategoryResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateCategoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
