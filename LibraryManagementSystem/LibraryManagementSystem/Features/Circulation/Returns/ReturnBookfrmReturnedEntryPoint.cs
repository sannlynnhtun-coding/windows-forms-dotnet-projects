using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmReturned
{
    private void btn_Rsave_Click(object sender, EventArgs e)
    {
        #region btn Rsave Click

        var result = returnBook.ReturnBook(new(selectedLoan));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnNew_Click(sender, e);

        #endregion
    }
}
