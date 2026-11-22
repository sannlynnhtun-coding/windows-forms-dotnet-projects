using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetSubjectDetails;

public sealed class GetSubjectDetailsService(IDatabaseConnections connections)
{
    public Result<GetSubjectDetailsResponse> Execute(GetSubjectDetailsRequest request)
    {
        #region Get Subject Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT * FROM subject WHERE SUBJ_ID=@id", ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetSubjectDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetSubjectDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetSubjectDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSubjectDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
