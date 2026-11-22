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
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        #region btn Update Click

        var result = services.GetRequiredService<ItemsUpdateEstateItemService>().UpdateEstateItem(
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
