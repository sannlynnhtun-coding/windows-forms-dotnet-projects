using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class Form1
{
    private void AddButtons()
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

        #region Apply operation changes

        ClearButtons(flpCategories);

        #endregion

        #region Process items

        foreach (var category in result.Data.Categories)
        {
            var button = MakeButton(category.Name, category.Image);
            button.Tag = category.Id;
            button.Click += btn_Click;

            flpCategories.Controls.Add(button);
        }

        #endregion
    }
}
