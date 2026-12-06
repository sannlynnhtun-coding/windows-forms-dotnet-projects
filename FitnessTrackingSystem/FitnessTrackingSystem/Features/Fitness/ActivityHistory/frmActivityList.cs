namespace FitnessTrackingApp;

public partial class frmActivityList : Form
{
    private readonly User user;

    private readonly ActivityHistoryViewHistoryService viewHistory;

    private readonly ActivityHistoryResetHistoryService resetHistory;

    internal frmActivityList(
        User user,
        ActivityHistoryViewHistoryService viewHistory,
        ActivityHistoryResetHistoryService resetHistory)
    {
        InitializeComponent();

        this.user = user;
        this.viewHistory = viewHistory;
        this.resetHistory = resetHistory;

        BindData();
    }

    private void BindData()
    {
        #region Load and display the current goal and activities

        try
        {
            var result = viewHistory.ViewHistory(new ViewHistoryRequest(user.Id, user.GoalPeriod));

            if (result.IsError)
            {
                MessageBox.Show(result.Message);

                return;
            }

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = result.Data.Activities;

            string periodName = GoalPeriodHelper.ToDisplayName(user.GoalPeriod);

            label1.Text = $"{periodName} Goal:";

            label2.Text = $"{periodName} Calories Burned:";

            textBox1.Text = user.GoalCalories.ToString();

            textBox2.Text = result.Data.CaloriesBurned.ToString("0");

            label3.BackColor = Color.LightYellow;
            label3.Text = $"{periodName} goal not yet achieved. Keep going!";

            if (user.GoalCalories == 0)
            {
                label3.Text = $"{periodName} goal is not set. Please add a new goal.";
            }
            else if (result.Data.CaloriesBurned >= user.GoalCalories)
            {
                label3.Text = $"{periodName} goal achieved! Great job.";
                label3.BackColor = Color.Green;
            }
        }
        catch (Exception exception)
        {
            Trace.TraceError("BindData could not load activity history ({0}).", exception.GetType().Name);

            MessageBox.Show("Could not load activity history.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }

    private void button1_Click(object sender, EventArgs e)
    {
        #region Confirm the reset and refresh the activity list

        var confirmation = MessageBox.Show(
            "Are you sure you want to delete all activity history? This cannot be undone.",
            "Delete Activity History",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
            return;

        try
        {
            var result = resetHistory.ResetHistory(new ResetHistoryRequest(user.Id));

            MessageBox.Show(result.Message);

            if (result.IsError)
                return;

            user.TotalCaloriesBurned = 0;

            BindData();
        }
        catch (Exception exception)
        {
            Trace.TraceError("button1_Click could not reset activity history ({0}).", exception.GetType().Name);

            MessageBox.Show("Could not delete activities.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
