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
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        #region btn Update Click

        var result = services.GetRequiredService<ServiceCallsUpdateServiceCallService>().UpdateServiceCall(
            new(
            lblpath.Text,
            txtCallId.Text,
            dtpDate.Value,
            cmbcalltype.Text,
            cmbWarantyStatus.Text,
            cmbCallOf.Text,
            lblcustid.Text,
            cmbCustomer.Text,
            txtAddress.Text,
            txtMobileNo.Text,
            txtConcernPerson.Text,
            txtSite.Text,
            txtMobileNo1.Text,
            txtitemno.Text,
            cmbItemName.Text,
            txtSerialNo.Text,
            txtModelNo.Text,
            txtOtherDetail.Text,
            txtProblem.Text,
            lblEmployeeid.Text,
            cmbEmployeeName.Text,
            dtpVisitDate.Value,
            dtpVisitTime.Value,
            cmbCallStatus.Text,
            txtProblemFound.Text,
            txtCharges.Text,
            txtPaidAmount.Text,
            txtRepairDetail.Text,
            txtRemarks.Text,
            txtApproExpences.Text,
            txtAgainstBillNo.Text,
            txtBillAmount.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
