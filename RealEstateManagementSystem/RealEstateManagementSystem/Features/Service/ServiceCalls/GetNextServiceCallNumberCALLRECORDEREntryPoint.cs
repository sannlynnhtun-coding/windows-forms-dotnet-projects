using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Service.ServiceCalls;

namespace RealEstateManagementSystem;

public partial class CALLRECORDER
{
    private void LoadNumber()
    {
        #region Prepare result

        var result = services.GetRequiredService<ServiceCallsGetNextServiceCallNumberService>().GetNextServiceCallNumber(
            new(
            lblpath.Text));

        #endregion

        #region Configure txt call id

        txtCallId.Text = result.IsSuccess ? result.Data.Id.ToString() : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
