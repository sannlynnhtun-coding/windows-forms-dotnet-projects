using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class ViewProductsForm
{
    private void btnAddCategory_Click(object sender, EventArgs e)
    {
        #region btn Add Category Click

        var result = createCategory.CreateCategory(new(txtCategoryName.Text, dataCategory));

        MessageBox.Show(result.Message);

        if (!result.IsSuccess)
            return;

        RefreshCategories();

        AddCategoryEvent?.Invoke();

        #endregion
    }
}
