using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace RealEstateManagementSystem
{
    public partial class GlassPurchase : Form
    {
        public GlassPurchase()
        {
            #region Initialize Glass Purchase

            InitializeComponent();

            #endregion
        }

        DataTable dtable = new DataTable();

        DataTable dt = new DataTable();

        private void txtrnaxis_Leave(object sender, EventArgs e)
        {
            #region txtrnaxis Leave

            try
            {
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            #endregion
        }
    }
}
