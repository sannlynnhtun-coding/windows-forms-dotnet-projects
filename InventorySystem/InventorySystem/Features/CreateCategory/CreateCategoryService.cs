using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.CreateCategory;

public sealed class CreateCategoryService(IDatabaseConnections connections)
{
    public Result<CreateCategoryResponse> Execute(CreateCategoryRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<CreateCategoryResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var add = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblsettings(DESCRIPTION,PARA) VALUES(@name,'Category')",
                ("@name", request.Name)))
                add.ExecuteNonQuery();

            using (var seq = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblautonumber(STRT,END,INCREMENT,DESCRIPTION) VALUES(@prefix,1,1,@name)",
                ("@prefix", request.Name.Substring(0, 1) + "0000"),
                ("@name", request.Name)))
                seq.ExecuteNonQuery();

            transaction.Commit();

            return Result<CreateCategoryResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateCategoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
