using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetAccountLedger;

namespace RealEstateManagementSystem;

public partial class LEDGERAM
{
    private void btnSearch_Click(object sender, EventArgs e)
    {
        #region btn Search Click

        int.TryParse(lblcustid.Text, out int account);

        var result = services.GetRequiredService<GetAccountLedgerService>().Execute(new(lblpath.Text, account));

        if (result.IsSuccess)
            FormUi.Rows(dgvinstallment, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
