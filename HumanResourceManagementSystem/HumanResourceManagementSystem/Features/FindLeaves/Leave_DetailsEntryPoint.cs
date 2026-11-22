using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.FindLeaves;

namespace HumanResourceManagementSystem;

public partial class Leave_Details
{
    private void txtfind_TextChanged(object sender, EventArgs e)
    {
        #region txtfind Text Changed

        var result = services.GetRequiredService<FindLeavesService>().Execute(new(txtfind.Text));

        if (result.IsSuccess)
            FormUi.Bind(dataGridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
