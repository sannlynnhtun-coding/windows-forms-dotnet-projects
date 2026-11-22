using Shared;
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

        var result = getReturned.GetReturnedBooks(new(txtrbooksSearch.Text));

        if (result.IsSuccess)
            dtgListreturned.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
