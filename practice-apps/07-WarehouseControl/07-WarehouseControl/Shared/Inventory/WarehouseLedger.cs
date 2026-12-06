namespace WarehouseControl.Shared.Inventory;

public sealed class WarehouseLedger(WarehouseControlDatabase database, WarehouseSession session, TimeProvider clock)
{
    public Result<MovementReview> Review(MovementKind kind, MovementDraft draft)
    {
        #region Authorize and prepare a read-only stock review

        var access = Authorize(kind);

        if (access is not null)
            return Result<MovementReview>.Failure(access.Code, access.Reason);

        var validated = MovementValidation.Validate(kind, draft);

        if (validated.Data is not { } input)
        {
            Trace.TraceWarning("Review {0} rejected an invalid request. {1}", kind, validated.Error!.Code);

            return Result<MovementReview>.Failure(validated.Error.Code, validated.Error.Reason);
        }

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction(deferred: true);
        var result = MovementEligibility.Prepare(connection, transaction, kind, draft, input, Guid.NewGuid());

        if (result.IsFailure)
            Trace.TraceWarning("Review {0} rejected SKU {1}. {2}", kind, input.Sku, result.Error!.Code);

        return result;

        #endregion
    }

    public Result<PostedMovement> Post(MovementKind kind, MovementReview review)
    {
        #region Authorize the operation and identify the exact reviewed attempt

        var access = Authorize(kind);

        if (access is not null)
            return Result<PostedMovement>.Failure(access.Code, access.Reason);

        if (review.OperationKey == Guid.Empty || review.Kind != kind)
            return Result<PostedMovement>.Failure("ATTEMPT", "Review the movement before posting.");

        var validated = MovementValidation.Validate(kind, review.Draft);

        if (validated.Data is not { } input)
            return Result<PostedMovement>.Failure(validated.Error!.Code, validated.Error.Reason);

        var key = review.OperationKey.ToString("N");
        var fingerprint = Convert.ToHexString(
            SHA256.HashData(
            JsonSerializer.SerializeToUtf8Bytes(
            new
            {
                Kind = kind,
                Input = input,
                Operator = session.Name,
                review.Changes,
                review.Product
            })));

        #endregion

        #region Replay an existing receipt or recheck and post the full movement

        using var connection = database.Open();
        using var transaction = WarehouseControlDatabase.BeginWarehouseWrite(connection);
        var prior = LedgerPersistence.FindAttempt(connection, transaction, key);

        if (prior is not null)
        {
            if (!string.Equals(prior.Value.Fingerprint, fingerprint, StringComparison.Ordinal))
                return Result<PostedMovement>.Failure(
                    "ATTEMPT_REUSED",
                    "This posting attempt is already linked to a different movement.");

            return Result<PostedMovement>.Success(prior.Value.Movement);
        }

        var checkedStock = MovementEligibility.Prepare(
            connection,
            transaction,
            kind,
            review.Draft,
            input,
            review.OperationKey);

        if (checkedStock.Data is not { } current || current.Product != review.Product
            || !current.Changes.SequenceEqual(
            review.Changes))
        {
            Trace.TraceWarning("Post {0} refused a stale review for {1}. Attempt {2}", kind, input.Sku, key);

            return Result<PostedMovement>.Failure(
                "STOCK_CHANGED",
                "Stock or product details changed. Go back and review the movement again.");
        }

        var saved = LedgerPersistence.Save(
            connection,
            transaction,
            current,
            input,
            session.Name,
            fingerprint,
            clock.GetUtcNow());

        if (saved.Data is not { } movement)
            return saved;

        transaction.Commit();

        Trace.TraceInformation("Post {0} saved {1} for {2}. Attempt {3}", kind, movement.Number, input.Sku, key);

        return saved;

        #endregion
    }

    private ResultError? Authorize(MovementKind kind)
    {
        if (!session.CanOperate)
            return new("SIGN_IN", "Sign in to post warehouse movements.");

        if (!Enum.IsDefined(kind))
            return new("MOVEMENT", "Choose a supported warehouse movement.");

        if (kind == MovementKind.Count && !session.IsManager)
            return new("ROLE", "A Manager must post cycle-count adjustments.");

        return null;
    }
}
