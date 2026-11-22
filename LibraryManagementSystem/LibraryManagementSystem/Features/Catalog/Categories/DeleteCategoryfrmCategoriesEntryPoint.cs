using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmCategories
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = deleteCategory.DeleteCategory(new(categoryid));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnnew_Click(sender, e);

        #endregion
    }
}
