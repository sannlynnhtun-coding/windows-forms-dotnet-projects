using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Security.SignIn;

public sealed class SignInCheckApplicationLicenseService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<CheckApplicationLicenseResponse> CheckApplicationLicense(CheckApplicationLicenseRequest request)
    {
        #region Check Application License

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();
            DateTime? expiration = null, first = null;

            using (var command = connection.CreateSqlCommand(
                transaction,
                "SELECT ExpiryDate,FirstDay FROM Expiry WHERE Sr=1"))
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read())
                    return Result<CheckApplicationLicenseResponse>.NotFoundError("License record not found.");

                if (!reader.IsDBNull(0))
                    expiration = Convert.ToDateTime(reader[0]);

                if (!reader.IsDBNull(1))
                    first = Convert.ToDateTime(reader[1]);
            }

            DateTime today = clock.GetLocalNow().Date;

            if (expiration is null)
            {
                expiration = today.AddDays(10);

                first = today;

                using var initialize = connection.CreateSqlCommand(
                    transaction,
                    "UPDATE Expiry SET ExpiryDate=@expiration,FirstDay=@first WHERE Sr=1",
                    ("@expiration", expiration),
                    ("@first", first));

                initialize.ExecuteNonQuery();
            }

            if (first > today || expiration < today)
                return Result<CheckApplicationLicenseResponse>.InvalidDataError("Please correct your system date.");

            if (expiration.Value.Date == today)
                return Result<CheckApplicationLicenseResponse>.InvalidDataError(
                    "Your trial period has expired. Please purchase this software.");

            transaction.Commit();

            int days = (expiration.Value.Date - today).Days;

            return Result<CheckApplicationLicenseResponse>.Success(
                new(expiration.Value, days),
                "You have " + days + " days left.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CheckApplicationLicenseResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CheckApplicationLicenseResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
