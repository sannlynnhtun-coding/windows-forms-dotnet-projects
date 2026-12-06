using Shared;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Sales.Checkout;

public sealed class CheckoutAddCartItemService(CafeCart cart)
{
    public Result<AddCartItemResponse> AddCartItem(AddCartItemRequest request)
    {
        #region Validate input

        if (request.ProductId <= 0 || request.Name.IsNullOrEmpty() || request.Price is not decimal price
            || price < 0)
            return Result<AddCartItemResponse>.InvalidDataError("Select a valid product.");

        #endregion

        #region Add

        cart.Items.Add(new(request.ProductId, request.Name, price));

        #endregion

        #region Return operation result

        return Result<AddCartItemResponse>.Success(new(cart.Total));

        #endregion
    }
}
