using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PizzaOrderingSystem.Shared;

namespace PizzaOrderingSystem.Features.Ordering.PizzaOrders;

public sealed class PizzaOrdersQuotePizzaOrderService
{
    private static readonly IReadOnlyDictionary<string, decimal> toppings = new Dictionary<string, decimal>
    {
        ["  Pepperoni Toppings"] = 0.75m,
        ["  Extra Cheese Toppings"] = 0.75m,
        ["  Mushroom Toppings"] = 0.75m,
        ["  Ham Toppings"] = 0.75m,
        ["  Bacon Toppings"] = 0.75m,
        ["  Ground Beef Toppings"] = 0.75m,
        ["  Jalapeno Toppings"] = 0.75m,
        ["  Pineapple Toppings"] = 0.75m,
        ["  Dried Shrimps Toppings"] = 0.75m,
        ["  Anchovies Toppings"] = 0.75m,
        ["  Sun Dried Tomatoes Toppings"] = 0.75m,
        ["  Spinach Toppings"] = 0.75m,
        ["  Roasted Garlic Toppings"] = 0.75m,
        ["  Shredded Chicken Toppings"] = 0.75m,
    };

    private static readonly IReadOnlyDictionary<string, decimal> drinks = new Dictionary<string, decimal>
    {
        ["Coke - Can"] = 1.45m,
        ["Diet Coke - Can"] = 1.45m,
        ["Iced Tea - Can"] = 1.45m,
        ["Ginger Ale - Can"] = 1.45m,
        ["Sprite - Can"] = 1.45m,
        ["Root Beer - Can"] = 1.45m,
        ["Bottled Water"] = 1.25m,
    };

    private static readonly IReadOnlyDictionary<string, decimal> extras = new Dictionary<string, decimal>
    {
        ["Chicken Wings"] = 3.00m,
        ["Poutine"] = 3.00m,
        ["Onion Rings"] = 3.00m,
        ["Cheesy Garlic Bread"] = 3.00m,
        ["Garlic Dip"] = 0.00m,
        ["BBQ Dip"] = 0.00m,
        ["Sour Cream Dip"] = 0.00m,
    };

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

            if (request.PizzaSize is int size && request.Crust != null)
            {
                string[] sizes = ["Small", "Medium", "Large", "Extra Large"];
                decimal[] prices = [4m, 7m, 10m, 13m];

                if (size < 0 || size >= sizes.Length
                    || request.Crust is not ("Normal Crust" or "Cheesy Crust" or "Sausage Crust"))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Select a valid pizza size and crust.");

                items.Add(new(request.Crust + " " + sizes[size] + " Pizza", "1", prices[size]));
            }

            foreach (string topping in request.Toppings)
            {
                if (!toppings.TryGetValue(topping, out var price))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Unknown topping.");

                items.Add(new(topping, "", price));
            }

            foreach (var drink in request.Drinks)
            {
                if (!drinks.TryGetValue(drink.Description, out var price))
                    return Result<QuotePizzaOrderResponse>.InvalidDataError("Unknown drink.");

                if (!int.TryParse(drink.Quantity, out int quantity) || quantity <= 0)
                    return Result<QuotePizzaOrderResponse>.ValidationError(
                        "Enter a positive quantity for each selected drink.");

                items.Add(new(drink.Description, quantity.ToString(CultureInfo.CurrentCulture), quantity * price));
            }

            foreach (string extra in request.Extras)
            {
                if (!extras.TryGetValue(extra, out var price))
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

        #endregion
    }
}
