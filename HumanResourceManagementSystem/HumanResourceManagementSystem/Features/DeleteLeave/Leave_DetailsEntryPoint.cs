using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.DeleteLeave;

namespace HumanResourceManagementSystem;

public partial class Leave_Details
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = services.GetRequiredService<DeleteLeaveService>().Execute(new(txtfind.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
