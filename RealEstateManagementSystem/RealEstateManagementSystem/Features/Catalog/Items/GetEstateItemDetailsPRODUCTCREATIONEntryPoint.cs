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
    private void dgwItem_MouseClick(object sender, MouseEventArgs e)
    {
        #region dgw Item Mouse Click

        if (dgwItem.CurrentRow is null || !int.TryParse(Convert.ToString(dgwItem.CurrentRow.Cells[0].Value), out int id))
            return;

        var result = services.GetRequiredService<ItemsGetEstateItemDetailsService>().GetEstateItemDetails(
            new(
            lblpath.Text,
            id));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        lblitemid.Text = Convert.ToString(row["ITEMID"]);

        txtItemName.Text = Convert.ToString(row["ITEMNAME"]);

        lblgroupid.Text = Convert.ToString(row["GROUPID"]);

        cmbGroup.Text = Convert.ToString(row["GROUPNAME"]);

        lblcompanyid.Text = Convert.ToString(row["PRODUCTCOMPANYID"]);

        cmbCompany.Text = Convert.ToString(row["PRODUCTCOMPANYNAME"]);

        lbUnit.Text = Convert.ToString(row["UNITID"]);

        cmbUnit.Text = Convert.ToString(row["UNITNAME"]);

        lbltaxid.Text = Convert.ToString(row["TAXID"]);

        cmbTax.Text = Convert.ToString(row["TAXNAME"]);

        txtPurchaseRate.Text = Convert.ToString(row["PURCHASERATE"]);

        txtSaleRate.Text = Convert.ToString(row["SALERATE"]);

        txtMrp.Text = Convert.ToString(row["MRP"]);

        txtOpStock.Text = Convert.ToString(row["OPSTOCK"]);

        txtOpStockValue.Text = Convert.ToString(row["OPSTOCKVALUE"]);

        txtMinimumQty.Text = Convert.ToString(row["MINIMUMQTY"]);

        lblaltunit.Text = Convert.ToString(row["ALTUNITID"]);

        cmbAltUnit.Text = Convert.ToString(row["ALTUNITNAME"]);

        txtConversionFactor.Text = Convert.ToString(row["CONVERSIONFACTOR"]);

        checkBox1.Checked = Convert.ToString(row["MAINTAINBATCH"]) is "true" or "Yes";

        btnSave.Enabled = false;

        btnUpdate.Enabled = true;

        btnDelete.Enabled = true;

        #endregion
    }
}
