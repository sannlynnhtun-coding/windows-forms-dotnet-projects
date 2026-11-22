using System;
using System.Windows.Forms;

namespace InventorySystem;

public partial class frmLogin
{
    private void Button1_Click(object sender, EventArgs e)
    {
        #region Prepare operation data

        var result = authenticateUser.Execute(new(txtusername.Text, txtpass.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        #endregion

        #region Apply operation changes

        frm.enabled_menu();

        Close();

        #endregion
    }
}
