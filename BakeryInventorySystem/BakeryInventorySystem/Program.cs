using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BakeryInventorySystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            #region Apply operation changes

            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            #endregion

            #region Prepare operation data

            using var services = AppServices.Provider;

            #endregion

            #region Apply operation changes

            Application.Run(services.GetRequiredService<Form1>());

            #endregion
        }
    }
}
