using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Sales.Checkout;

public sealed class CheckoutRemoveCartItemService(CafeCart cart)
{
    public Result<RemoveCartItemResponse> RemoveCartItem(RemoveCartItemRequest request)
    {
        #region Validate input

        if (request.Index < 0 || request.Index >= cart.Items.Count)
            return Result<RemoveCartItemResponse>.InvalidDataError("Nothing to delete !");

        #endregion

        #region Remove at

        cart.Items.RemoveAt(request.Index);

        #endregion

        #region Return operation result

        return Result<RemoveCartItemResponse>.Success(new(cart.Total));

        #endregion
    }
}
