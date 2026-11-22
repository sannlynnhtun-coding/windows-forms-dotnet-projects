using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.DeleteServiceCall;

namespace RealEstateManagementSystem;

public partial class CALLRECORDER
{
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        int.TryParse(txtCallId.Text, out int id);

        var result = services.GetRequiredService<DeleteServiceCallService>().Execute(new(lblpath.Text, id));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
