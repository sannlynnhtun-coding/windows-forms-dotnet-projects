using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PizzaOrderingSystem.Shared;

namespace PizzaOrderingSystem.Features.Ordering.PizzaOrders;

public sealed class PizzaOrdersQuotePizzaOrderService(PizzaMenuCatalog catalog)
{
    public Result<QuotePizzaOrderResponse> QuotePizzaOrder(QuotePizzaOrderRequest request)
    {
        #region Quote Pizza Order

        try
        {
            var items = new List<QuotePizzaOrderItem>();

            foreach (var existing in request.ExistingLines)
            {
                if (!decimal.TryParse(existing.Price, NumberStyles.Number, CultureInfo.CurrentCulture, out var price)
                    || price < 0)
                    return Result<QuotePizzaOrderResponse>.InvalidDataError(
                        "An existing order item has an invalid price.");

                items.Add(new(existing.Description, existing.Quantity, price));
            }

            var prices = catalog.LoadPrices();

            if (request.PizzaSize is int size && request.Crust != null)
            {
                string[] sizes = ["Small", "Medium", "Large", "Extra Large"];

                if (size < 0 || size >= sizes.Length
                    || request.Crust is not ("Normal Crust" or "Cheesy Crust" or "Sausage Crust"))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Select a valid pizza size and crust.");

                if (!prices.TryGetValue(("Pizza", sizes[size]), out var pizzaPrice))
                    return Result<QuotePizzaOrderResponse>.SystemError("The selected pizza price is unavailable.");

                items.Add(new(request.Crust + " " + sizes[size] + " Pizza", "1", pizzaPrice));
            }

            foreach (string topping in request.Toppings)
            {
                if (!prices.TryGetValue(("toppings", topping), out var price))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Unknown topping.");

                items.Add(new(topping, "", price));
            }

            foreach (var drink in request.Drinks)
            {
                if (!prices.TryGetValue(("drinks", drink.Description), out var price))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Unknown drink.");

                if (!int.TryParse(drink.Quantity, out int quantity) || quantity <= 0)
                    return Result<QuotePizzaOrderResponse>.ValidationError(
                        "Enter a positive quantity for each selected drink.");

                items.Add(new(drink.Description, quantity.ToString(CultureInfo.CurrentCulture), quantity * price));
            }

            foreach (string extra in request.Extras)
            {
                if (!prices.TryGetValue(("extras", extra), out var price))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Unknown extra.");

                items.Add(new(extra, "", price));
            }

            decimal subtotal = items.Sum(item => item.Price);
            decimal tax = subtotal * 0.13m;

            return Result<QuotePizzaOrderResponse>.Success(new(items, subtotal, tax, subtotal + tax));
        }
        catch (System.OverflowException)
        {
            return Result<QuotePizzaOrderResponse>.ValidationError("The total exceeds the supported range.");
        }

        catch (System.Exception ex)
        when (ex is SqliteException or System.IO.IOException or System.UnauthorizedAccessException or System.InvalidOperationException)
        {
            return Result<QuotePizzaOrderResponse>.SystemError("The pizza menu is unavailable.");
        }

        #endregion
    }
}
