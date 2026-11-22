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
    private void btnSearch_Click(object sender, EventArgs e)
    {
        #region btn Search Click

        var result = services.GetRequiredService<ItemsGetEstateItemsService>().GetEstateItems(
            new(
            lblpath.Text,
            cmbSearchItemName.Text,
            cmbSearchCompanyName.Text,
            cmbSearchGroupName.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dgwItem.Rows.Clear();

        foreach (DataRow row in result.Data.Table.Rows)
            dgwItem.Rows.Add(row.ItemArray);

        #endregion
    }
}
