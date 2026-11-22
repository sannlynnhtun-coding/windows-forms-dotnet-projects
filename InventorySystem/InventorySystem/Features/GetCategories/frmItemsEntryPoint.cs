using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetCategories;
using InventorySystem.Features.GetUnits;

namespace InventorySystem;

public partial class frmItems
{
    private void LoadChoices()
    {
        #region Prepare operation data

        var categories = services.GetRequiredService<GetCategoriesService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (categories.IsSuccess)
        {
            cbotype.Items.Clear();

            foreach (DataRow row in categories.Data.Table.Rows)
                cbotype.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(categories.Message);

        #endregion

        #region Prepare operation data

        var units = services.GetRequiredService<GetUnitsService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (units.IsSuccess)
        {
            cbounit.Items.Clear();

            foreach (DataRow row in units.Data.Table.Rows)
                cbounit.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(units.Message);

        #endregion
    }
}
