using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.GetUsers;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services.GetRequiredService<GetUsersService>().Execute(new(txtsearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtglist, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
