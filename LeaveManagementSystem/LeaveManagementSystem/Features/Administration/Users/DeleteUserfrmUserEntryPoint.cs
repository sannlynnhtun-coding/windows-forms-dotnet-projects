using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Administration.Users;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = services.GetRequiredService<UsersDeleteUserService>().DeleteUser(
            new(
            Convert.ToString(
            dtglist.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            tstripList_Click(sender, e);

        #endregion
    }
}
