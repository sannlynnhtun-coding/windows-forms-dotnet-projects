namespace FitnessTrackingApp.Shared;

internal sealed class FitnessFeatures
{
    public FitnessFeatures(FitnessDatabase database)
    {
        Login = new AccountLoginService(database);

        Register = new AccountRegisterService(database);

        SetGoal = new GoalSetGoalService(database);

        RecordActivity = new ActivityRecordActivityService(database);

        ViewProgress = new ProgressViewProgressService(database);

        ViewHistory = new ActivityHistoryViewHistoryService(database);

        ResetHistory = new ActivityHistoryResetHistoryService(database);
    }

    public AccountLoginService Login {
        get;
    }

    public AccountRegisterService Register {
        get;
    }

    public GoalSetGoalService SetGoal {
        get;
    }

    public ActivityRecordActivityService RecordActivity {
        get;
    }

    public ProgressViewProgressService ViewProgress {
        get;
    }

    public ActivityHistoryViewHistoryService ViewHistory {
        get;
    }

    public ActivityHistoryResetHistoryService ResetHistory {
        get;
    }
}
