using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Employees;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void txtcode_TextChanged(object sender, EventArgs e)
    {
        #region txtcode Text Changed

        if (loading || emptitle.Text == "Add New Employee")
            return;

        var result = services.GetRequiredService<EmployeesGetEmployeeDetailsService>().GetEmployeeDetails(
            new(
            txtcode.Text));

        if (result.IsError)
        {
            if (!result.IsNotFound)
                MessageBox.Show(result.Message);

            return;
        }

        var r = result.Data.Table.Rows[0];

        txtdrate.Text = Convert.ToString(r["d_rate"]);

        txtpmethod.Text = Convert.ToString(r["p_method"]);

        txtposition.Text = Convert.ToString(r["position"]);

        dtpdhired.Value = Convert.ToDateTime(r["d_hired"]);

        txtfname.Text = Convert.ToString(r["emp_fname"]);

        txtlname.Text = Convert.ToString(r["emp_lname"]);

        txtmname.Text = Convert.ToString(r["emp_mname"]);

        txtaddress.Text = Convert.ToString(r["address"]);

        txtcontact.Text = Convert.ToString(r["contact"]);

        txtstatus.Text = Convert.ToString(r["status"]);

        dtpdbirth.Value = Convert.ToDateTime(r["birth_date"]);

        txtbplace.Text = Convert.ToString(r["birth_place"]);

        rdomale.Checked = Convert.ToString(r["emp_sex"]) == "MALE";

        rdofemale.Checked = !rdomale.Checked;

        txtemerg.Text = Convert.ToString(r["emerg_contct"]);

        cbodeaprtment.Text = Convert.ToString(r["DEPARTMENT"]);

        cbowtype.Text = Convert.ToString(r["w_type"]);

        #endregion
    }
}
