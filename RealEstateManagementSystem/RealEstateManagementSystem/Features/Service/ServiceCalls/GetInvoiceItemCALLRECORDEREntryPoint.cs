using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.CatalogLookups;

namespace RealEstateManagementSystem;

public partial class CALLRECORDER
{
    private void cmbItemName_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Item Name Key Down

        if (e.KeyData != Keys.Enter)
            return;

        var result = services.GetRequiredService<CatalogLookupsGetInvoiceItemService>().GetInvoiceItem(
            new(
            lblpath.Text,
            cmbItemName.Text));

        if (result.IsSuccess)
            txtitemno.Text = Convert.ToString(result.Data.Table.Rows[0]["ITEMID"]);
        else
            MessageBox.Show(result.Message);

        txtSerialNo.Focus();

        #endregion
    }
}
