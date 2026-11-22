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
    private void LoadProductCodes()
    {
        #region Prepare result

        var result = services.GetRequiredService<CatalogLookupsGetProductCodesService>().GetProductCodes(new());

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Prepare entries

        var entries = new AutoCompleteStringCollection();

        #endregion

        #region Process items

        foreach (DataRow row in result.Data.Table.Rows)
            entries.Add(Convert.ToString(row[0]));

        #endregion

        #region Configure txt procode

        txtPROCODE.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txtPROCODE.AutoCompleteSource = AutoCompleteSource.CustomSource;
        txtPROCODE.AutoCompleteCustomSource = entries;

        #endregion
    }
}
