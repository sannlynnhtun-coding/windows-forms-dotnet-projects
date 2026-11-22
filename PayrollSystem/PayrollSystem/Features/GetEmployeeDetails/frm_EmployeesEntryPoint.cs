using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Employees
{
    private void txtcode_TextChanged(object sender, EventArgs e)
    {
        #region txtcode Text Changed

        if (binding)
            return;

        var result = getEmployee.Execute(new(txtcode.Text));

        if (!result.IsSuccess)
        {
            if (result.IsSystemError)
                MessageBox.Show(result.Message);

            binding = true;

            try
            {
                FormPresentation.ClearTextFields(GroupBox10);

                FormPresentation.ClearTextFields(GroupBox9);
            }
            finally
            {
                binding = false;
            }

            btnempsave.Enabled = true;

            btnempupdate.Enabled = false;

            return;
        }

        var row = result.Data.Table.Rows[0];

        binding = true;

        try
        {
            txtdrate.Text = Convert.ToString(row["d_rate"]);

            txtpmethod.Text = Convert.ToString(row["p_method"]);

            txtposition.Text = Convert.ToString(row["position"]);

            txtworkstatus.Text = Convert.ToString(row["w_status"]);

            if (row["d_hired"] is DateTime hired)
                dtpdhired.Value = hired;

            txtfname.Text = Convert.ToString(row["emp_fname"]);

            txtlname.Text = Convert.ToString(row["emp_lname"]);

            txtmname.Text = Convert.ToString(row["emp_mname"]);

            txtaddress.Text = Convert.ToString(row["address"]);

            txtcontact.Text = Convert.ToString(row["contact"]);

            txtstatus.Text = Convert.ToString(row["status"]);

            if (row["birth_date"] is DateTime birth)
                dtpdbirth.Value = birth;

            txtbplace.Text = Convert.ToString(row["birth_place"]);

            rdomale.Checked = Convert.ToString(row["emp_sex"]) == "Male";

            rdofemale.Checked = !rdomale.Checked;

            txtage.Text = Convert.ToString(row["emp_age"]);

            txtemerg.Text = Convert.ToString(row["emerg_contct"]);

            btnempsave.Enabled = false;

            btnempupdate.Enabled = true;
        }
        finally
        {
            binding = false;
        }

        #endregion
    }
}
