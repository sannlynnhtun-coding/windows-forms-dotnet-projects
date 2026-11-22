using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Shared.CatalogLookups;

namespace BakeryInventorySystem;

public partial class frmStockout
{
    private void txtPROCODE_TextChanged(object sender, EventArgs e)
    {
        #region txt PROCODE Text Changed

        var result = services.GetRequiredService<CatalogLookupsGetProductDetailsService>().GetProductDetails(
            new(
            txtPROCODE.Text));

        TXTPRODUCT.Clear();

        TXTDESC.Clear();

        TXTPRICE.Clear();

        if (result.IsSuccess)
        {
            var row = result.Data.Table.Rows[0];

            TXTPRODUCT.Text = Convert.ToString(row["PRONAME"]);

            TXTDESC.Text = Convert.ToString(row["PRODESC"]) + " [" + Convert.ToString(row["CATEGORY"]) + "]";

            TXTPRICE.Text = Convert.ToString(row["PROPRICE"]);

            TXTAVAILQTY.Text = Convert.ToString(row["PROQTY"]);
        }
        else if (result.IsSystemError)
            MessageBox.Show(result.Message);

        TXTQTY_TextChanged(sender, e);

        #endregion
    }
}
