using System;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class Login
{
    private bool CheckLicense()
    {
        #region Prepare operation data

        var result = license.Execute(new(lblpath.Text));

        // The original application does not enforce a trial when no license row is configured.

        #endregion

        #region Validate input

        if (result.IsNotFound)
            return true;

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message, "License");

        #endregion

        #region Process conditional steps

        if (result.IsInvalidData)
        {
            Application.Exit();

            return false;
        }

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
