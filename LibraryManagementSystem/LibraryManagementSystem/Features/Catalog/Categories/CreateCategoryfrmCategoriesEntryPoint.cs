using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmCategories
{
    private bool CreateCurrentCategory()
    {
        #region Prepare result

        var result = createCategory.CreateCategory(new(txtCategory.Text, txtDeweyDecimal.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
