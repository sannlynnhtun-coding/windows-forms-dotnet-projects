namespace FitnessTrackingApp
{
    public partial class frmActivity : Form
    {
        private readonly User currentUser;

        private readonly ActivityRecordActivityService recordActivity;

        private string activity;

        internal frmActivity(User user, ActivityRecordActivityService recordActivity)
        {
            InitializeComponent();

            currentUser = user;

            this.recordActivity = recordActivity;
            // Bind the CheckedChanged event for all activity radio buttons
            rbSwimming.CheckedChanged += (s, e) => UpdateActivityDetails();

            rbDancing.CheckedChanged += (s, e) => UpdateActivityDetails();

            rbRopeJump.CheckedChanged += (s, e) => UpdateActivityDetails();

            rbBicycling.CheckedChanged += (s, e) => UpdateActivityDetails();

            rbRunning.CheckedChanged += (s, e) => UpdateActivityDetails();

            rbWalking.CheckedChanged += (s, e) => UpdateActivityDetails();
        }

        private void UpdateActivityDetails()
        {
            // Check which activity radio button is selected
            if (rbSwimming.Checked)
            {
                activity = "Swimming";

                lblMetric2.Text = "Lap Count:";

                lblUnit.Text = "Laps";
            }
            else if (rbDancing.Checked)
            {
                activity = "Dancing";

                lblMetric2.Text = "Heart Rate:";

                lblUnit.Text = "bpm";
            }
            else if (rbRopeJump.Checked)
            {
                activity = "Rope Jump";

                lblMetric2.Text = "Counter numbers:";

                lblUnit.Text = "jumps";
            }
            else if (rbBicycling.Checked)
            {
                activity = "Bicycling";

                lblMetric2.Text = "Heart Rate:";

                lblUnit.Text = "bpm";
            }
            else if (rbRunning.Checked)
            {
                activity = "Running";

                lblMetric2.Text = "Heart Rate:";

                lblUnit.Text = "bpm";
            }
            else if (rbWalking.Checked)
            {
                activity = "Walking";

                lblMetric2.Text = "Step Count:";

                lblUnit.Text = "steps";
            }
        }

        private void btnRecordActivity_Click(object sender, EventArgs e)
        {
            btnRecordActivity.Enabled = false;

            // Determine selected activity
            if (rbWalking.Checked) activity = "Walking";
            else if (rbRunning.Checked) activity = "Running";
            else if (rbSwimming.Checked) activity = "Swimming";
            else if (rbDancing.Checked) activity = "Dancing";
            else if (rbRopeJump.Checked) activity = "Rope Jump";
            else if (rbBicycling.Checked) activity = "Bicycling";

            if (string.IsNullOrWhiteSpace(activity))
            {
                MessageBox.Show(
                    "Please choose an activity.",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                btnRecordActivity.Enabled = true;

                return;
            }

            // Determine selected intensity
            string intensity = string.Empty;

            if (rbNormal.Checked) intensity = "Normal";
            else if (rbModerate.Checked) intensity = "Moderate";
            else if (rbIntense.Checked) intensity = "Intense";

            if (string.IsNullOrWhiteSpace(intensity))
            {
                MessageBox.Show(
                    "Please choose an intensity.",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                btnRecordActivity.Enabled = true;

                return;
            }

            // Check that inputs are valid integers
            if (int.TryParse(txtMetric2.Text, out int metric2) && metric2 > 0
                &&
                int.TryParse(txtMetric3.Text, out int durationInMinutes)
                && durationInMinutes > 0)
            {
                try
                {
                    var result = recordActivity.RecordActivity(
                        new RecordActivityRequest(currentUser.Id, activity, intensity, metric2, durationInMinutes));

                    MessageBox.Show(result.Message);

                    if (result.IsSuccess)
                    {
                        currentUser.TotalCaloriesBurned += result.Data.CaloriesBurned;

                        Close();

                        return;
                    }

                    btnRecordActivity.Enabled = true;
                }
                catch (Exception exception)
                {
                    Trace.TraceError("btnRecordActivity_Click could not save activity ({0}).", exception.GetType().Name);

                    MessageBox.Show("Could not record the activity.");

                    btnRecordActivity.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show(
                    "Please enter positive numbers for the activity metric and duration.",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                btnRecordActivity.Enabled = true;
            }
        }
    }
}
