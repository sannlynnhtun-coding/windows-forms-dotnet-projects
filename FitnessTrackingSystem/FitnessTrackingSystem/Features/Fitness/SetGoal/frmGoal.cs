namespace FitnessTrackingApp
{
    public partial class frmGoal : Form
    {
        private readonly User currentUser;

        private readonly GoalSetGoalService setGoal;

        internal frmGoal(User user, GoalSetGoalService setGoal)
        {
            InitializeComponent();

            currentUser = user;

            this.setGoal = setGoal;

            LoadGoalValues();
        }

        private void LoadGoalValues()
        {
            cboGoalPeriod.Items.Clear();

            cboGoalPeriod.Items.AddRange(new object[] { "Daily", "Weekly", "All-time" });

            cboGoalPeriod.SelectedItem = GoalPeriodHelper.ToDisplayName(currentUser.GoalPeriod);

            if (cboGoalPeriod.SelectedIndex < 0)
            {
                cboGoalPeriod.SelectedItem = "All-time";
            }

            txtGoal.Text = currentUser.GoalCalories > 0 ? currentUser.GoalCalories.ToString() : string.Empty;
        }

        private void btnSaveGoal_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboGoalPeriod.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Please select a goal period.",
                        "Input Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    cboGoalPeriod.Focus();

                    return;
                }

                if (!int.TryParse(txtGoal.Text.Trim(), out int goalCalories) || goalCalories <= 0)
                {
                    MessageBox.Show(
                        "Please enter a positive calorie goal.",
                        "Input Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtGoal.Focus();

                    return;
                }

                string goalPeriod = GoalPeriodHelper.FromDisplayName(cboGoalPeriod.SelectedItem.ToString());
                var result = setGoal.SetGoal(new SetGoalRequest(currentUser.Id, goalCalories, goalPeriod));

                if (result.IsError)
                {
                    MessageBox.Show(result.Message);

                    return;
                }

                currentUser.GoalCalories = result.Data.Calories;
                currentUser.GoalPeriod = result.Data.Period;

                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                Trace.TraceError("btnSaveGoal_Click could not save the goal ({0}).", ex.GetType().Name);

                MessageBox.Show("Could not save the goal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
