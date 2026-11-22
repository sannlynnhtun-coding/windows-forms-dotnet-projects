using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.DeleteDepartment;

public sealed class DeleteDepartmentService(IDatabaseConnections connections)
{
    public Result<DeleteDepartmentResponse> Execute(DeleteDepartmentRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<DeleteDepartmentResponse>.InvalidDataError("Select a department.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(connection, null, "DELETE FROM tbldepartment WHERE ID=@id", ("@id", id));
            int affected = command.ExecuteNonQuery();

            if (affected == 0)
                return Result<DeleteDepartmentResponse>.NotFoundError("Record not found.");

            return Result<DeleteDepartmentResponse>.Success(new(), "Department has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
