using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetQuickReceiptReport;

public sealed class GetQuickReceiptReportService(IDatabaseConnections connections)
{
    public Result<GetQuickReceiptReportResponse> Execute(GetQuickReceiptReportRequest request)
    {
        #region Get Quick Receipt Report

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var data = new DataSet();

            {
                var table = Sql.Read(
                    connection,
                    "SELECT * FROM LedgerPosting WHERE LEDGERPOSTINGID=@id",
                    ("@id", request.PostingId));

                table.TableName = "LedgerPosting";

                data.Tables.Add(table);
            }

            {
                var table = Sql.Read(connection, "SELECT * FROM Company", ("@id", request.PostingId));

                table.TableName = "Company";

                data.Tables.Add(table);
            }

            return Result<GetQuickReceiptReportResponse>.Success(new(data));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetQuickReceiptReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetQuickReceiptReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
