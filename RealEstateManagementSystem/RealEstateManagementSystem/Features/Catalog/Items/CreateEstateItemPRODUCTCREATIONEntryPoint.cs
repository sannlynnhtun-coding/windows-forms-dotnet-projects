using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Catalog.Items;

namespace RealEstateManagementSystem;

public partial class PRODUCTCREATION
{
    private void btnSave_Click(object sender, EventArgs e)
    {
        #region btn Save Click

        var result = services.GetRequiredService<ItemsCreateEstateItemService>().CreateEstateItem(
            new(
            lblpath.Text,
            lblitemid.Text,
            txtItemName.Text,
            cmbGroup.Text,
            cmbCompany.Text,
            cmbUnit.Text,
            cmbTax.Text,
            txtPurchaseRate.Text,
            txtSaleRate.Text,
            txtMrp.Text,
            txtOpStock.Text,
            txtMinimumQty.Text,
            cmbAltUnit.Text,
            txtConversionFactor.Text,
            checkBox1.Checked));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
