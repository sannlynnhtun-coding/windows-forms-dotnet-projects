namespace ElectronicsStock.Features.Counter.Checkout;

public sealed class CheckoutCompleteSaleService(
    ElectronicsStockDatabase database,
    TechHubSession session,
    TimeProvider clock)
{
    public Result<CheckoutResponse> CompleteSale(CheckoutRequest request)
    {
        #region Validate the operator and checkout attempt

        if (!session.CanOperate)
            return Result<CheckoutResponse>.Failure("SIGN_IN", "Sign in to complete a sale.");

        var validation = CheckoutValidation.Validate(request, session.Name);

        if (validation.Data is not { } fingerprint)
        {
            Trace.TraceWarning("CompleteSale rejected attempt {0}. {1}", request.Attempt, validation.Error!.Code);

            return Result<CheckoutResponse>.Failure(validation.Error.Code, validation.Error.Reason);
        }

        var attempt = request.Attempt.ToString("N");

        #endregion

        #region Replay, revalidate, then commit the payment and stock together

        try
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();
            var existing = CheckoutPersistence.FindReceipt(connection, transaction, attempt, fingerprint);

            if (existing is not null)
                return existing;

            var eligibility = CheckoutEligibility.Prepare(connection, transaction, request, clock.GetUtcNow());

            if (eligibility.Data is not { } plan)
            {
                Trace.TraceWarning("CompleteSale rejected attempt {0}. {1}", attempt, eligibility.Error!.Code);

                return Result<CheckoutResponse>.Failure(eligibility.Error.Code, eligibility.Error.Reason);
            }

            var saved = CheckoutPersistence.Save(
                connection,
                transaction,
                plan,
                request.CashMinor,
                attempt,
                fingerprint,
                session.Name);

            if (saved.IsFailure || saved.Data is not { } receipt)
                return saved;

            transaction.Commit();

            Trace.TraceInformation("CompleteSale committed {0} for attempt {1}", receipt.Receipt.Number, attempt);

            return saved;
        }
        catch (SqliteException error)
        {
            Trace.TraceError("CompleteSale failed for attempt {0}. Provider code {1}", attempt, error.SqliteErrorCode);

            return Result<CheckoutResponse>.Failure(
                "SALE_WRITE",
                "Payment could not be confirmed. Retry this payment to check for a receipt before starting a new sale.");
        }

        #endregion
    }
}
