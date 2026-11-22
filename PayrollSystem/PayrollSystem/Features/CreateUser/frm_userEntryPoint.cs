using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_user
{
    private bool CreateCurrentUser()
    {
        #region Prepare operation data

        var result = createUser.Execute(new(txtname.Text, txtuser.Text, txtpass.Text, cbotype.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
