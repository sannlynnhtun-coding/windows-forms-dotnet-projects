using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmCategories
{
    private bool UpdateCurrentCategory()
    {
        #region Prepare result

        var result = updateCategory.UpdateCategory(new(categoryid, txtCategory.Text, txtDeweyDecimal.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
