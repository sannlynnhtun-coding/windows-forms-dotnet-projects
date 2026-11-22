using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.UpdateUnit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class UNIT
{
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        #region btn Update Click

        var result = services.GetRequiredService<UpdateUnitService>().Execute(
            new(
            lblpath.Text,
            lblUnitId.Text,
            txtUnit.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
