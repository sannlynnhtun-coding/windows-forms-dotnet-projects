namespace BillingSystem.Features.Sales.Billing;

#region CalculateBill contracts

public sealed record CalculateBillRequest(
    string Latte,
    string Mocha,
    string Espresso,
    string ValeCoffee,
    string Cappuccino,
    string AfricanCoffee,
    string MilkTea,
    string ChineseTea,
    string CoffeeCake,
    string RedVelvetCake,
    string BlackForestCake,
    string BostonCreamCake,
    string LagosChocolateCake,
    string KilburnChocolateCake,
    string Cheesecake,
    string RainbowCake,
    string ServiceCharge);

public sealed record CalculateBillResponse(
    decimal DrinkCost,
    decimal CakeCost,
    decimal ServiceCharge,
    decimal SubTotal,
    decimal Tax,
    decimal Total);

#endregion
