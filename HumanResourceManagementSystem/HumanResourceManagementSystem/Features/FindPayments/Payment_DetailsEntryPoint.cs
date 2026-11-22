using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.FindPayments;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void txtfind_TextChanged(object sender, EventArgs e)
    {
        #region txtfind Text Changed

        var result = services.GetRequiredService<FindPaymentsService>().Execute(new(txtfind.Text));

        if (result.IsSuccess)
            FormUi.Bind(dataGridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
