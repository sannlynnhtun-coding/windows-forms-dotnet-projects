# Fitness Tracking App (Windows Forms)

## Application overview

Sign in or register, record fitness activity, and view progress, goals, and activity history. Open [FitnessTrackingSystem.slnx](FitnessTrackingSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Overview workflow](FitnessTrackingSystem/Features/Home/Overview) to find [frmMain](FitnessTrackingSystem/Features/Home/Overview/frmMain.cs). [Login → SignIn](FitnessTrackingSystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

The bundled MySQL sample uses username `test` and password `test`. The default local database starts without an account. Use **Register** to create a local username and password.

## Project Overview
Fitness Tracking App is a Windows Forms desktop application for tracking calories burned from workouts.

The app supports:
- User login and registration
- Goal setup with one active goal period (`Daily`, `Weekly`, or `All-time`)
- Activity recording with automatic calorie calculation
- Progress review on dashboard charts and activity report screen
- Resetting all activity history for the current user

Target users: beginner to intermediate users who want a simple personal fitness tracker on desktop.

## Main User Flow
1. Open app and log in or register.
2. From the main dashboard, set a calorie goal and choose goal period.
3. Record activities (activity type, intensity, metric, duration).
4. App calculates calories burned and saves activity with date/time.
5. Dashboard shows period-based progress:
   - `Daily`: today
   - `Weekly`: Monday to Sunday (local time)
   - `All-time`: all history
6. Open report to view activity list and goal status.
7. Optionally delete all activity history for the current user.

## Modules
- `frmLogin`: login flow
- `frmRegister`: registration flow
- `frmMain`: dashboard + charts + navigation
- `frmGoal`: goal amount + goal period setup
- `frmActivity`: add workout activity
- `frmActivityList`: report/history and reset action

## Build and run

Open [FitnessTrackingSystem.slnx](FitnessTrackingSystem.slnx) in Visual Studio, or run these commands from this directory with the .NET 10 SDK.

```powershell
dotnet build FitnessTrackingSystem.slnx -c Release
dotnet run --project FitnessTrackingSystem/FitnessTrackingSystem.csproj -c Release --no-build
```

Register an account from the login screen on first use.

## Database

The default database is `FitnessTracking.db` beside the executable. The app uses SQLite-compatible storage through the repository's shared Turso library. To use an existing local database, back it up and set `SqliteConnectionString` in the application configuration to its path, for example `Data Source=C:/fitness/FitnessTracking.db`. Startup preserves existing rows and adds missing goal period and activity date columns.

For an existing MySQL installation, set `DatabaseProvider` to `MySQL` in the application configuration and set the `FITNESS_TRACKING_MYSQL_CONNECTION` environment variable to the connection string. [FitnessTrackingApp.sql](FitnessTrackingApp.sql) is the original MySQL sample schema and data.

The original project was imported from [fitness-tracking-windows-forms at ec3b18d](https://github.com/sannlynnhtun-coding/fitness-tracking-windows-forms/tree/ec3b18d7d490677c43036273a65bc2d800f4a692).
