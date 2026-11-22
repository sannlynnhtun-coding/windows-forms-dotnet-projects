using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.GetDepartments;
using LeaveManagementSystem.Features.GetPositions;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void LoadChoices()
    {
        #region Prepare operation data

        var departments = services.GetRequiredService<GetDepartmentsService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (departments.IsSuccess)
        {
            cbodeaprtment.Items.Clear();

            foreach (DataRow row in departments.Data.Table.Rows)
                cbodeaprtment.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(departments.Message);

        #endregion

        #region Prepare operation data

        var positions = services.GetRequiredService<GetPositionsService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (positions.IsSuccess)
        {
            txtposition.Items.Clear();

            foreach (DataRow row in positions.Data.Table.Rows)
                txtposition.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(positions.Message);

        #endregion
    }
}
