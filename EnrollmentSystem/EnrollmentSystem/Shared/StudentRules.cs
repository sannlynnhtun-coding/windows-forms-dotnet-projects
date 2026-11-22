using System;

namespace EnrollmentSystem.Shared;

internal static class StudentRules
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
