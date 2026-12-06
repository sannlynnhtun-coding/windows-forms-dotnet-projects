# Pizza Ordering database

## Application overview

Choose pizza options and quantities on the order screen and review the total. Open [PizzaOrderingSystem.slnx](PizzaOrderingSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [PizzaOrders workflow](PizzaOrderingSystem/Features/Home/PizzaOrders) to find [Form1](PizzaOrderingSystem/Features/Home/PizzaOrders/Form1.cs).

## Sign-in

Username and password are not required. The application opens Home directly.

Pizza Ordering reads menu prices through Dapper from its own Turso database. By
default it creates an embedded database at
`%LOCALAPPDATA%\PizzaOrderingSystem\pizza.db`.

For hosted Turso, set `PIZZA_ORDERING_TURSO_URL` and
`PIZZA_ORDERING_TURSO_AUTH_TOKEN` in the application environment. Use a dedicated
database. The first quote creates the price table and fills missing entries
with the original defaults. Existing prices remain in place. Prices are stored
in cents, and menu descriptions match the text used by the order form.
