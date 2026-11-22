using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Shared.CatalogLookups;

namespace BakeryInventorySystem;

public partial class frmEditProduct
{
    private void frmEditProduct_Load(object sender, EventArgs e)
    {
        #region frm Edit Product Load

        var result = services.GetRequiredService<CatalogLookupsGetProductDetailsService>().GetProductDetails(new(code));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtPROCODE.Text = Convert.ToString(row["PROCODE"]);

        TXTPRONAME.Text = Convert.ToString(row["PRONAME"]);

        TXTDESC.Text = Convert.ToString(row["PRODESC"]);

        cboCateg.Text = Convert.ToString(row["CATEGORY"]);

        TXTPRICE.Text = Convert.ToString(row["PROPRICE"]);

        #endregion
    }
}
