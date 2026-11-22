using System;
using System.Windows.Forms;

namespace MemberManagementSystem;

public partial class Main
{
    private void Update(object sender, EventArgs e)
    {
        #region Validate input

        if (!isDoubleClick)
            return;

        #endregion

        #region Prepare operation data

        var result = updateMember.Execute(
            new(
            id,
            txt_firstname.Text,
            txt_lastname.Text,
            txt_address.Text,
            txt_age.Text,
            Convert.ToString(cbox_gender.SelectedItem)));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Check operation result

        if (!result.IsSuccess)
            return;

        #endregion

        #region Apply operation changes

        Clear(sender, e);

        ReadData();

        dataGridView1.ClearSelection();

        dataGridView1.CurrentCell = null;

        #endregion
    }
}
