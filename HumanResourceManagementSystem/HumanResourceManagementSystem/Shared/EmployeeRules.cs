using System;

namespace HumanResourceManagementSystem.Shared;

internal static class EmployeeRules
{
    internal static int Age(DateTime birth, DateTime today)
    {
        #region Prepare operation data

        int age = today.Year - birth.Year;

        #endregion

        #region Process conditional steps

        if (birth.Date > today.Date.AddYears(-age))
            age--;

        #endregion

        #region Return operation result

        return age;

        #endregion
    }
}
