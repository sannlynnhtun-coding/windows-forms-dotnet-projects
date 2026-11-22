using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmReturned
{
    private void txtrbooksSearch_TextChanged(object sender, EventArgs e)
    {
        #region txtrbooks Search Text Changed

        if (binding)
            return;

        var result = getReturned.Execute(new(txtrbooksSearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtgListreturned, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
