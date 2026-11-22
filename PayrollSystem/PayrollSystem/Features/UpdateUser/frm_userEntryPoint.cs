using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_user
{
    private bool UpdateCurrentUser()
    {
        #region Prepare result

        var result = updateUser.Execute(new(lbl_id.Text, txtname.Text, txtuser.Text, txtpass.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
