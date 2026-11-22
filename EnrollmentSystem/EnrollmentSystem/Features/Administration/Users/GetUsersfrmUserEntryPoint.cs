using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Administration.Users;

namespace EnrollmentSystem;

public partial class frmUser
{
    private void tsNew_Click(object sender, EventArgs e)
    {
        #region ts New Click

        GroupBox1.ClearInputFields();

        lblId.Text = "";

        var result = services.GetRequiredService<UsersGetUsersService>().GetUsers(new());

        if (result.IsSuccess)
        {
            dtglist.BindTable(result.Data.Table);

            dtglist.HideColumns(0);
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
