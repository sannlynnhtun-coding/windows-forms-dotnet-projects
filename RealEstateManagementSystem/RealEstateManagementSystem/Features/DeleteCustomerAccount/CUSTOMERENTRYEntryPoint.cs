using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.DeleteCustomerAccount;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class CUSTOMERENTRY
{
    private void btn_delete_Click(object sender, EventArgs e)
    {
        #region btn delete Click

        var result = services.GetRequiredService<DeleteCustomerAccountService>().Execute(
            new(
            lblpath.Text,
            txtcustid.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
