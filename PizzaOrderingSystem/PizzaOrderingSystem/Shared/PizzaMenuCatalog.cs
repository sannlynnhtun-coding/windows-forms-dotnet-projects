using System;
using System.Collections.Generic;
using System.IO;
using global::Shared;

namespace PizzaOrderingSystem.Shared;

public sealed class PizzaMenuCatalog(string filePath, string remoteUrl, string authToken)
{
    public IReadOnlyDictionary<(string Category, string Description), decimal> LoadPrices()
    {
        #region Open the pizza database

        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = remoteUrl ?? filePath,
            Pooling = false
        };

        if (remoteUrl is null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath)));
        }
        else
        {
            if (authToken.IsNullOrEmpty())
                throw new InvalidOperationException("The pizza Turso authentication token is missing.");

            settings["Auth Token"] = authToken;
        }

        using var connection = TursoDatabase.TursoDb.CreateConnection(settings.ConnectionString);

        connection.Open();

        #endregion

        #region Initialize and read menu prices

        using var transaction = connection.BeginTransaction();

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS PizzaMenuPrice (
                Category TEXT NOT NULL,
                Description TEXT NOT NULL,
                PriceCents INTEGER NOT NULL CHECK (PriceCents >= 0),
                PRIMARY KEY (Category, Description)
            )
            """,
            transaction: transaction);

        connection.Execute(
            """
            INSERT INTO PizzaMenuPrice (Category, Description, PriceCents) VALUES
                ('Pizza', 'Small', 400),
                ('Pizza', 'Medium', 700),
                ('Pizza', 'Large', 1000),
                ('Pizza', 'Extra Large', 1300),
                ('toppings', '  Pepperoni Toppings', 75),
                ('toppings', '  Extra Cheese Toppings', 75),
                ('toppings', '  Mushroom Toppings', 75),
                ('toppings', '  Ham Toppings', 75),
                ('toppings', '  Bacon Toppings', 75),
                ('toppings', '  Ground Beef Toppings', 75),
                ('toppings', '  Jalapeno Toppings', 75),
                ('toppings', '  Pineapple Toppings', 75),
                ('toppings', '  Dried Shrimps Toppings', 75),
                ('toppings', '  Anchovies Toppings', 75),
                ('toppings', '  Sun Dried Tomatoes Toppings', 75),
                ('toppings', '  Spinach Toppings', 75),
                ('toppings', '  Roasted Garlic Toppings', 75),
                ('toppings', '  Shredded Chicken Toppings', 75),
                ('drinks', 'Coke - Can', 145),
                ('drinks', 'Diet Coke - Can', 145),
                ('drinks', 'Iced Tea - Can', 145),
                ('drinks', 'Ginger Ale - Can', 145),
                ('drinks', 'Sprite - Can', 145),
                ('drinks', 'Root Beer - Can', 145),
                ('drinks', 'Bottled Water', 125),
                ('extras', 'Chicken Wings', 300),
                ('extras', 'Poutine', 300),
                ('extras', 'Onion Rings', 300),
                ('extras', 'Cheesy Garlic Bread', 300),
                ('extras', 'Garlic Dip', 0),
                ('extras', 'BBQ Dip', 0),
                ('extras', 'Sour Cream Dip', 0)
            ON CONFLICT (Category, Description) DO NOTHING
            """,
            transaction: transaction);

        var prices = new Dictionary<(string Category, string Description), decimal>();

        using (var rows = connection.ExecuteReader(
            "SELECT Category, Description, PriceCents FROM PizzaMenuPrice",
            transaction: transaction))
        {
            while (rows.Read())
                prices.Add((rows.GetString(0), rows.GetString(1)), rows.GetInt64(2) / 100m);
        }

        transaction.Commit();

        return prices;

        #endregion
    }
}
