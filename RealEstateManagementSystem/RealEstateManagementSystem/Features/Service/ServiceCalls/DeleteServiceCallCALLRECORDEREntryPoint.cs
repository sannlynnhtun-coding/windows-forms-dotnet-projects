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
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        int.TryParse(txtCallId.Text, out int id);

        var result = services.GetRequiredService<ServiceCallsDeleteServiceCallService>().DeleteServiceCall(
            new(
            lblpath.Text,
            id));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
