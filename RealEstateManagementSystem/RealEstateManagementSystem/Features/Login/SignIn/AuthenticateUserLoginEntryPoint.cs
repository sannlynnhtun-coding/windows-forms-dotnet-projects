using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class Login
{
    private void OK_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = authenticateUser.AuthenticateUser(new(UserID.Text, Password.Text, lblpath.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        #endregion

        #region Validate input

        if (!CheckLicense())
            return;

        #endregion

        #region Apply operation changes

        Hide();

        #endregion

        #region Prepare main

        var main = Shared.AppServices.Provider.GetRequiredService<MAINFORM>();

        #endregion

        #region Configure main.lblcompanypath

        main.lblcompanypath.Text = lblpath.Text;

        main.lblcompanyname.Text = lblcompanyname.Text;

        main.Show();

        #endregion
    }
}
