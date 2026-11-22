using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmCategories
{
    private bool UpdateCurrentCategory()
    {
        #region Prepare operation data

        var result = updateCategory.Execute(new(categoryid, txtCategory.Text, txtDeweyDecimal.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
