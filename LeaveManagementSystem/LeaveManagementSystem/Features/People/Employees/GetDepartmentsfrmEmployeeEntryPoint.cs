using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Shared.EmploymentLookups;
using LeaveManagementSystem.Features.People.Positions;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void LoadChoices()
    {
        #region Prepare departments

        var departments = services.GetRequiredService<EmploymentLookupsGetDepartmentsService>().GetDepartments(new());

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

        #region Prepare positions

        var positions = services.GetRequiredService<EmploymentLookupsGetPositionsService>().GetPositions(new());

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
