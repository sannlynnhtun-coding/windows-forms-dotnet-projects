using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetPayments;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void RefreshList()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetPaymentsService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(dataGridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
