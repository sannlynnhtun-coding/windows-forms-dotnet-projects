using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Catalog.Groups;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class GROUP
{
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        #region btn Update Click

        var result = services.GetRequiredService<GroupsUpdateGroupService>().UpdateGroup(
            new(
            lblpath.Text,
            lblgroupid.Text,
            txtGroupName.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
