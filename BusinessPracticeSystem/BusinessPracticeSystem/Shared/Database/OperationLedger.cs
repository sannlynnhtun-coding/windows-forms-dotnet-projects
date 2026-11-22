using Microsoft.Data.Sqlite;
using Shared;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace BusinessPracticeSystem.Shared.Database;

public sealed class OperationLedger(PracticeDatabase database)
{
    public Result<T> Write<T>(
        string scope,
        string operationId,
        string action,
        object payload,
        Func<SqliteConnection, SqliteTransaction, Result<T>> mutation,
        CancellationToken cancellationToken = default)
    {
        #region Validate identity and recover an already committed operation

        if (scope.IsNullOrEmpty() || !Guid.TryParse(operationId, out _))
            return Result<T>.ValidationError("Select a title scope and retain a valid operation reference.");

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var hash = Hash(payload);
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();

            using (var command = connection.Command(
                transaction,
                "SELECT Action,RequestHash,ResponseJson,Message FROM Operation WHERE ScopeId=@scope AND OperationId=@id",
                ("@scope", scope),
                ("@id", operationId)))
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    if (reader.GetString(0) != action || reader.GetString(1) != hash)
                        return Result<T>.InvalidDataError(
                            "This operation reference belongs to different input. Refresh and confirm a new operation.");

                    var saved = JsonSerializer.Deserialize<T>(reader.GetString(2));

                    if (saved is null)
                        return Result<T>.SystemError("The committed response could not be recovered.");

                    return Result<T>.Success(saved, reader.GetString(3));
                }
            }

        #endregion

            #region Commit business state and its response together

            var result = mutation(connection, transaction);

            if (result.IsError)
                return result;

            connection.Apply(
                transaction,
                "INSERT INTO Operation(ScopeId,OperationId,Action,RequestHash,ResponseJson,Message,CommittedAt) VALUES(@scope,@id,@action,@hash,@json,@message,@time)",
                ("@scope", scope),
                ("@id", operationId),
                ("@action", action),
                ("@hash", hash),
                ("@json", JsonSerializer.Serialize(result.Data)),
                ("@message", result.Message),
                ("@time", DateTimeOffset.UtcNow.ToString(
                    "O")));

            database.Checkpoint?.Invoke("BeforeCommit");

            cancellationToken.ThrowIfCancellationRequested();

            transaction.Commit();

            database.Checkpoint?.Invoke("AfterCommit");

            return result;

            #endregion
        }
        catch (OperationCanceledException)
        {
            return Result<T>.BadRequestError(
                "Operation cancelled before confirmation. Retry with the same reference to recover any committed outcome.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return Result<T>.DuplicateRecordError(
                "A duplicate identity or invalid related record prevented the operation.");
        }
        catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException or JsonException)
        {
            return Result<T>.SystemError(
                "The practice store is unavailable or the response was interrupted. Retry with the same operation reference.");
        }
        catch (OverflowException)
        {
            return Result<T>.ValidationError("The requested amount exceeds supported limits.");
        }
    }

    public static string Hash(object value)
    {
        #region Canonicalize semantic JSON values before hashing

        using var output = new MemoryStream();

        using (var writer = new Utf8JsonWriter(output))
            Canonical(writer, JsonSerializer.SerializeToElement(value));

        return Convert.ToHexString(SHA256.HashData(output.ToArray()));

        #endregion
    }

    private static void Canonical(Utf8JsonWriter writer, JsonElement value)
    {
        #region Write stable object ordering and normalized numeric values

        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();

                foreach (var property in value.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(property.Name);

                    Canonical(writer, property.Value);
                }

                writer.WriteEndObject();
                break;

            case JsonValueKind.Array:
                writer.WriteStartArray();

                foreach (var item in value.EnumerateArray())
                    Canonical(writer, item);

                writer.WriteEndArray();
                break;

            case JsonValueKind.Number:
                writer.WriteRawValue(value.GetDecimal().ToString("G29", CultureInfo.InvariantCulture));
                break;

            default:
                value.WriteTo(writer);
                break;
        }

        #endregion
    }
}
