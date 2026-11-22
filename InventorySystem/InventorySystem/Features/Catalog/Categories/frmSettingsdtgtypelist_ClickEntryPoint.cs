using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmSettings
{

    private string typeid = "";

    private void dtgtypelist_Click(object sender, EventArgs e)
    {
        #region dtgtypelist Click

        var r = dtgtypelist.CurrentRow;

        if (r is null)
            return;

        typeid = Convert.ToString(r.Cells[0].Value);

        txtCategory.Text = Convert.ToString(r.Cells[1].Value);

        #endregion
    }

}
