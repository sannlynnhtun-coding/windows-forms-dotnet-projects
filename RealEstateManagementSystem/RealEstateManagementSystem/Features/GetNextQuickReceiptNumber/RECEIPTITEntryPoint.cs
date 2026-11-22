using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetNextQuickReceiptNumber;

namespace RealEstateManagementSystem;

public partial class RECEIPTIT
{
    private void LoadNumber()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<GetNextQuickReceiptNumberService>().Execute(new(lblpath.Text));

        #endregion

        #region Apply operation changes

        txtReceiptNo.Text = result.IsSuccess ? result.Data.Id.ToString() : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
