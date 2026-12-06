namespace FitnessTrackingApp.Models
{
    #region Related declarations

    public class User
    {
        public int Id {
            get;
            set;
        }

        public string Username {
            get;
            set;
        }

        public int GoalCalories {
            get;
            set;
        }

        public string GoalPeriod {
            get;
            set;
        } = GoalPeriodHelper.AllTime;

        public double TotalCaloriesBurned {
            get;
            set;
        }
    }

    #endregion
}
