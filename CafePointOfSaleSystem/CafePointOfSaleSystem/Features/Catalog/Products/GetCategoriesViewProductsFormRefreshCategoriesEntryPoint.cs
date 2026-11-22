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
    private void RefreshCategories()
    {
        #region Prepare result

        var result = getCategories.GetCategories(new());

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Configure cmb filter category

        cmbFilterCategory.DisplayMember = "Name";
        cmbFilterCategory.ValueMember = "Id";

        cmbSelectCategoryAddProduct.DisplayMember = "Name";
        cmbSelectCategoryAddProduct.ValueMember = "Id";

        cmbFilterCategory.DataSource = result.Data.Categories.ToList();

        cmbSelectCategoryAddProduct.DataSource = result.Data.Categories.ToList();

        #endregion
    }
}
