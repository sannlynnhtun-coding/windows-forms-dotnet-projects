using System.Data;
using System.Reflection;
using System.Windows.Forms;

internal static partial class FeatureChecks
{
    private static void CheckReceiverHelpers(Assembly assembly)
    {
        #region Verify receiver validation semantics

        var helpers = assembly.GetType("Shared.DevCode");

        if (helpers is null)
            return;

        foreach (var value in new[] { null, "", " \t", "password" })
        {
            var whitespace = (bool)helpers.GetMethod("IsNullOrEmpty").Invoke(null, [value]);
            var zeroLength = (bool)helpers.GetMethod("IsNullOrZeroLength").Invoke(null, [value]);

            Require(whitespace == string.IsNullOrWhiteSpace(value), "Whitespace validation stays unchanged");

            Require(
                zeroLength == string.IsNullOrEmpty(value),
                "Password and sequence validation stays whitespace sensitive");
        }

        #endregion

        #region Preserve the birthday policy

        var ageOn = helpers.GetMethod("AgeOn", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);

        if (ageOn is not null)
        {
            var birth = new DateTime(2000, 2, 29);
            var before = ageOn.Invoke(null, [birth, new DateTime(2023, 2, 28)]);
            var after = ageOn.Invoke(null, [birth, new DateTime(2023, 3, 1)]);

            Require((int)before == 22 && (int)after == 23, "Age calculation preserves leap-day birthdays");
        }

        #endregion

        #region Verify input clearing and grid binding

        var clear = helpers.GetMethod("ClearInputFields", BindingFlags.NonPublic | BindingFlags.Static);

        if (clear is not null)
        {
            using var container = new Panel();
            using var nested = new Panel();
            using var direct = new TextBox
            {
                Text = "direct"
            };
            using var child = new TextBox
            {
                Text = "nested"
            };

            container.Controls.Add(direct);
            container.Controls.Add(nested);

            nested.Controls.Add(child);

            clear.Invoke(null, [container]);

            Require(direct.Text == "" && child.Text == "", "Clearing inputs still traverses nested containers");
        }

        var hide = helpers.GetMethod("HideColumns", BindingFlags.NonPublic | BindingFlags.Static);

        if (hide is not null)
        {
            using var grid = new DataGridView();

            grid.Columns.Add("Id", "Id");

            var wasVisible = grid.Visible;

            hide.Invoke(null, [grid, Array.Empty<int>()]);

            Require(grid.Visible == wasVisible, "An empty column list does not hide the grid");

            hide.Invoke(null, [grid, new[] { 0 }]);

            Require(!grid.Columns[0].Visible, "Requested columns are hidden");
        }

        #endregion

        #region Preserve unbound row values

        var load = helpers.GetMethod("LoadRows", BindingFlags.NonPublic | BindingFlags.Static);

        if (load is not null)
        {
            using var table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Text", typeof(string));

            table.Rows.Add(7, DBNull.Value);

            using var grid = new DataGridView();

            grid.Columns.Add("Id", "Id");
            grid.Columns.Add("Text", "Text");

            load.Invoke(null, [grid, table]);

            Require(
                grid.Rows.Count == 1 && (int)grid.Rows[0].Cells[0].Value == 7,
                "Unbound grids receive the same rows");

            Require(grid.Rows[0].Cells[1].Value == DBNull.Value, "Database null values remain unchanged");
        }

        #endregion
    }
}
