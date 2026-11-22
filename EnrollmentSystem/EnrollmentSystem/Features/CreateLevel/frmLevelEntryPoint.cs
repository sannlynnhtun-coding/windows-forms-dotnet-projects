using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.CreateLevel;

namespace EnrollmentSystem;

public partial class frmLevel
{
    private void Create()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateLevelService>().Execute(new(txtLevel.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            frmLevel_Load(this, EventArgs.Empty);

        #endregion
    }
}
