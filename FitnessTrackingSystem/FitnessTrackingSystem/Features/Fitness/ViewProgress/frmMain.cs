namespace FitnessTrackingApp
{
    public partial class frmMain : Form
    {
        private User currentUser;

        private readonly FitnessFeatures features;

        internal frmMain(User user, FitnessFeatures features)
        {
            InitializeComponent();

            currentUser = user;

            this.features = features;
        }

        private void LoadData()
        {
            #region Load the selected period and show calorie progress

            try
            {
                var result = features.ViewProgress.ViewProgress(new ViewProgressRequest(currentUser.Id));

                if (result.IsError)
                {
                    MessageBox.Show(result.Message);

                    return;
                }

                currentUser = result.Data.User;

                string periodName = GoalPeriodHelper.ToDisplayName(currentUser.GoalPeriod);
                double calories = result.Data.CaloriesBurned;

                lblWelcome.Text = $"Welcome, {currentUser.Username}";

                lblCalories.Text = $"{periodName} Calories Burned: {calories:0}";

                lblGoal.Text = currentUser.GoalCalories > 0
                    ? $"{periodName} Goal: {calories:0} / {currentUser.GoalCalories} calories"
                    : $"{periodName} Goal: Not set";

                if (result.Data.ActivityTotals.Rows.Count == 0)
                {
                    chartCaloriesBurned.Hide();

                    chartCaloriesBurned2.Hide();

                    lblEmptyState.Text = $"No {periodName.ToLower()} activities yet. Record an activity to see progress.";

                    lblEmptyState.Show();

                    return;
                }

                lblEmptyState.Hide();

                LoadCaloriesBurnedChart(result.Data.ActivityTotals, currentUser.Username, periodName);

                LoadCaloriesBurnedPieChart(result.Data.ActivityTotals, currentUser.Username, periodName);
            }
            catch (Exception exception)
            {
                Trace.TraceError("LoadData could not load progress ({0}).", exception.GetType().Name);

                MessageBox.Show("Could not load calorie progress.");
            }

            #endregion
        }

        private void LoadCaloriesBurnedChart(DataTable dt, string username, string periodName)
        {
            chartCaloriesBurned.Show();

            chartCaloriesBurned.Series.Clear();

            Series series = new Series("Calories Burned");
            series.ChartType = SeriesChartType.Bar;

            foreach (DataRow row in dt.Rows)
            {
                string activityName = row["ActivityName"].ToString();
                double totalCaloriesBurned = Convert.ToDouble(row["TotalCaloriesBurned"]);

                series.Points.AddXY(activityName, totalCaloriesBurned);
            }

            chartCaloriesBurned.Series.Add(series);

            chartCaloriesBurned.Titles.Clear();

            chartCaloriesBurned.Titles.Add($"{periodName} Calories Burned by Activity for {username}");

            chartCaloriesBurned.ChartAreas[0].AxisX.Title = "Activity Name";

            chartCaloriesBurned.ChartAreas[0].AxisY.Title = "Calories Burned";
        }

        private void LoadCaloriesBurnedPieChart(DataTable dt, string username, string periodName)
        {
            chartCaloriesBurned2.Show();

            chartCaloriesBurned2.Series.Clear();

            chartCaloriesBurned2.Titles.Clear();

            Series series = new Series("Calories Burned");
            series.ChartType = SeriesChartType.Pie;

            foreach (DataRow row in dt.Rows)
            {
                string activityName = row["ActivityName"].ToString();
                double totalCaloriesBurned = Convert.ToDouble(row["TotalCaloriesBurned"]);

                series.Points.AddXY(activityName, totalCaloriesBurned);
            }

            chartCaloriesBurned2.Series.Add(series);

            chartCaloriesBurned2.Titles.Add($"{periodName} Share by Activity for {username}");

            series.IsValueShownAsLabel = true;
            series.Label = "#PERCENT";
            series.LegendText = "#VALX";

            chartCaloriesBurned2.ChartAreas[0].Area3DStyle.Enable3D = true;
        }

        private void setGoalToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            using var frmGoal = new frmGoal(currentUser, features.SetGoal);

            frmGoal.ShowDialog();

            LoadData();
        }

        private void recordActivityToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            using var frmActivity = new frmActivity(currentUser, features.RecordActivity);

            frmActivity.ShowDialog();

            LoadData();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            //DialogResult dr = MessageBox.Show("Are you sure you want to close this form?", "Confirmation of Form Closure", MessageBoxButtons.YesNo);
            //if (dr == DialogResult.No) e.Cancel = true;

            //Application.Exit();
        }

        private void logoutToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void exitToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
                "Are you sure you want to exit?",
                "Fitness Tracker",
                MessageBoxButtons.YesNo);

            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }

            return;
        }

        private void reportToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            using var frm = new frmActivityList(currentUser, features.ViewHistory, features.ResetHistory);

            frm.ShowDialog();

            LoadData();
        }

        private void frmMain_Load(object sender, System.EventArgs e)
        {
            LoadData();
        }
    }
}
