using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.CatalogLookups;

namespace RealEstateManagementSystem;

public partial class PRODUCTCREATION
{
    private void LoadLookups()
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

        #region Prepare data

        var data = result.Data;

        #endregion

        #region Apply operation changes

        Fill(cmbGroup, data.Groups, 1);

        Fill(cmbSearchGroupName, data.Groups, 1);

        Fill(cmbCompany, data.Companies, 1);

        Fill(cmbSearchCompanyName, data.Companies, 1);

        Fill(cmbTax, data.Taxes, 1);

        Fill(cmbUnit, data.Units, 1);

        Fill(cmbAltUnit, data.Units, 1);

        Fill(cmbSearchItemName, data.Items, 1);

        #endregion
    }
}
