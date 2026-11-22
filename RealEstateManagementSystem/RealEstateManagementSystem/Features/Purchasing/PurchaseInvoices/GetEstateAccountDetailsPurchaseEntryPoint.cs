using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.AccountLookups;

namespace RealEstateManagementSystem;

public partial class Purchase
{
    private void cmbSupplier_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Supplier Key Down

        if (e.KeyData == Keys.Enter)
        {
            var result = services
                .GetRequiredService<AccountLookupsGetEstateAccountDetailsService>()
                .GetEstateAccountDetails(
                new(
                lblpath.Text,
                cmbSupplier.Text));

            if (result.IsSuccess)
                lblSupplierid.Text = Convert.ToString(result.Data.Table.Rows[0]["lblSupplierid"]);
            else
                MessageBox.Show(result.Message);

            dtpCreditDate.Focus();
        }

        if (e.KeyData == Keys.F3)
            new SUPPLIER(this, services).Show(this);

        #endregion
    }
}
