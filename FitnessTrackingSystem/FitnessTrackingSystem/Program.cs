namespace FitnessTrackingApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        #region Start Windows Forms and prepare the configured database

        Application.EnableVisualStyles();

        Application.SetCompatibleTextRenderingDefault(false);

        FitnessDatabase database;

        try
        {
            database = FitnessDatabase.FromConfiguration();

            DatabaseMigrationService.EnsureLatestSchema(database);
        }
        catch (Exception exception)
        {
            Trace.TraceError("Main database initialization failed ({0}).", exception.GetType().Name);

            MessageBox.Show(
                "Could not open the fitness database. Check the database configuration and try again.",
                "Fitness Tracker",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return;
        }

        #endregion

        #region Open the login screen

        var features = new FitnessFeatures(database);

        Application.Run(new frmLogin(features));

        #endregion
    }
}
