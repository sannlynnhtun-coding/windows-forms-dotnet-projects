namespace RealEstateManagementSystem.CrystalReport
{
    public class QuickReceipt : DesktopMigration.Reporting.ReportDocument
    {
        public QuickReceipt()
        {
            #region Initialize Quick Receipt

            Load(System.IO.Path.Combine(System.AppContext.BaseDirectory, @"CrystalReport\QuickReceipt.rpt"));

            #endregion
        }
    }
}
