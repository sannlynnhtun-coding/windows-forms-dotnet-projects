using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            #region Enable visual styles

            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            #endregion

            #region Prepare services

            using var services = AppServices.Provider;

            #endregion

            #region Run

            Application.Run(services.GetRequiredService<frm_login>());

            #endregion
        }
    }
}
