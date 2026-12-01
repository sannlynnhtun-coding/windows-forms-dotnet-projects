using ScientificProgrammerCalculator.Shared.Database;

namespace ScientificProgrammerCalculator.Features.Utilities.ScientificProgrammerCalculator;

public sealed class ScientificProgrammerCalculatorTask
{
    private readonly ScientificProgrammerCalculatorDatabase _database;

    public ScientificProgrammerCalculatorTask(ScientificProgrammerCalculatorDatabase database)
    {
        _database = database;
    }

    public Result<ExecuteScientificProgrammerCalculatorResponse> Execute(ExecuteScientificProgrammerCalculatorRequest request)
    {
        #region Validate input

        if (request.RecordId.IsNullOrEmpty() || request.Units <= 0)
            return Result<ExecuteScientificProgrammerCalculatorResponse>.Failure("INVALID_INPUT", "A valid record and positive units are required.");

        #endregion

        #region Commit operation atomically

        using var connection = _database.Open();
        using var transaction = connection.BeginTransaction();

        long valueMinor;
        int availableUnits;
        using (var selectCmd = connection.CreateCommand())
        {
            selectCmd.Transaction = transaction;
            selectCmd.CommandText = "SELECT ValueMinor, Units FROM PracticeRecord WHERE RecordId = $id;";
            var p = selectCmd.CreateParameter();
            p.ParameterName = "$id";
            p.Value = request.RecordId;
            selectCmd.Parameters.Add(p);

            using var reader = selectCmd.ExecuteReader();
            if (!reader.Read())
                return Result<ExecuteScientificProgrammerCalculatorResponse>.Failure("NOT_FOUND", $"Record '{request.RecordId}' was not found.");

            valueMinor = reader.GetInt64(0);
            availableUnits = reader.GetInt32(1);
        }

        if (availableUnits < request.Units)
            return Result<ExecuteScientificProgrammerCalculatorResponse>.Failure("INSUFFICIENT_UNITS", $"Insufficient units. Available: {availableUnits}.");

        var totalMinor = valueMinor * request.Units;
        var logId = "log-" + Guid.NewGuid().ToString("N")[..8];

        using (var logCmd = connection.CreateCommand())
        {
            logCmd.Transaction = transaction;
            logCmd.CommandText = """
                INSERT INTO PracticeActionLog (LogId, RecordId, Units, TotalMinor, CreatedAtUtc)
                VALUES ($logId, $recordId, $units, $total, $createdAt);
                """;
            AddParam(logCmd, "$logId", logId);
            AddParam(logCmd, "$recordId", request.RecordId);
            AddParam(logCmd, "$units", request.Units);
            AddParam(logCmd, "$total", totalMinor);
            AddParam(logCmd, "$createdAt", DateTime.UtcNow.ToString("O"));
            logCmd.ExecuteNonQuery();
        }

        using (var updateCmd = connection.CreateCommand())
        {
            updateCmd.Transaction = transaction;
            updateCmd.CommandText = "UPDATE PracticeRecord SET Units = Units - $units WHERE RecordId = $recordId;";
            AddParam(updateCmd, "$units", request.Units);
            AddParam(updateCmd, "$recordId", request.RecordId);
            updateCmd.ExecuteNonQuery();
        }

        transaction.Commit();

        #endregion

        return Result<ExecuteScientificProgrammerCalculatorResponse>.Success(
            new ExecuteScientificProgrammerCalculatorResponse(logId, request.RecordId, request.Units, totalMinor));
    }

    private static void AddParam(IDbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }
}
