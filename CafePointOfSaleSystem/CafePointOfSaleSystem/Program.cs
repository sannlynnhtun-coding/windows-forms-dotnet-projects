using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafePointOfSaleSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            #region Register factory

            System.Data.Common.DbProviderFactories.RegisterFactory(
                "Microsoft.Data.SqlClient",
                Microsoft.Data.SqlClient.SqlClientFactory.Instance);

            AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);

            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            #endregion

            #region Prepare services

            using var services = AppServices.Provider;

            #endregion

            #region Run

            Application.Run(services.GetRequiredService<LoginForm>());

            #endregion
        }
    }
}
