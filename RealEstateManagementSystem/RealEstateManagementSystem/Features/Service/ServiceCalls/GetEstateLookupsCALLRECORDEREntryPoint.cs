using Shared;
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
    private void LoadChoices()
    {
        #region Prepare result

        var result = services.GetRequiredService<CatalogLookupsGetEstateLookupsService>().GetEstateLookups(
            new(
            lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Choices

        cmbCustomer.LoadChoices(result.Data.Accounts, "ACCOUNTNAME");

        cmbItemName.LoadChoices(result.Data.Items, "ITEMNAME");

        cmbEmployeeName.Items.Clear();

        #endregion

        #region Process items

        foreach (DataRow row in result.Data.Accounts.Rows)
            if (Convert.ToString(row["ACCOUNTGROUPNAME"]) == "EMPLOYEE")
                cmbEmployeeName.Items.Add(Convert.ToString(row["ACCOUNTNAME"]));

        #endregion
    }
}
