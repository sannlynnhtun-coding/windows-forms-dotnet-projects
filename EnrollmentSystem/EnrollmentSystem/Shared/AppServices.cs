using EnrollmentSystem.Features.ShowEnrollmentDashboard;
using EnrollmentSystem.Features.ShowEnrollmentReports;
using EnrollmentSystem.Features.GetAcademicYears;
using EnrollmentSystem.Features.GetLevels;
using EnrollmentSystem.Features.GetSections;
using EnrollmentSystem.Features.GetLevelSections;
using EnrollmentSystem.Features.GetLevelSubjects;
using EnrollmentSystem.Features.GetSubjectDetails;
using EnrollmentSystem.Features.GetStudents;
using EnrollmentSystem.Features.GetEnrolledStudents;
using EnrollmentSystem.Features.GetSubjects;
using EnrollmentSystem.Features.GetStudentDetails;
using EnrollmentSystem.Features.GetEnrollmentStudent;
using EnrollmentSystem.Features.GetUsers;
using EnrollmentSystem.Features.GetUserDetails;
using EnrollmentSystem.Features.CreateAcademicYear;
using EnrollmentSystem.Features.UpdateAcademicYear;
using EnrollmentSystem.Features.DeleteAcademicYear;
using EnrollmentSystem.Features.CreateLevel;
using EnrollmentSystem.Features.UpdateLevel;
using EnrollmentSystem.Features.DeleteLevel;
using EnrollmentSystem.Features.CreateSection;
using EnrollmentSystem.Features.UpdateSection;
using EnrollmentSystem.Features.DeleteSection;
using EnrollmentSystem.Features.CreateSubject;
using EnrollmentSystem.Features.UpdateSubject;
using EnrollmentSystem.Features.DeleteSubject;
using EnrollmentSystem.Features.CreateUser;
using EnrollmentSystem.Features.UpdateUser;
using EnrollmentSystem.Features.DeleteUser;
using EnrollmentSystem.Features.GetNextStudentNumber;
using EnrollmentSystem.Features.CalculateStudentAge;
using EnrollmentSystem.Features.CreateStudent;
using EnrollmentSystem.Features.UpdateStudent;
using EnrollmentSystem.Features.DeleteStudent;
using EnrollmentSystem.Features.EnrollStudent;
using EnrollmentSystem.Features.GetEnrolledSubjectsReport;
using EnrollmentSystem.Features.GetStudentsByGenderReport;
using EnrollmentSystem.Features.GetEnrollmentChartReport;
using EnrollmentSystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace EnrollmentSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare operation data

        var services = new ServiceCollection();

        #endregion

        #region Apply operation changes

        services.AddSingleton<EnrollmentSystem.Shared.IDatabaseConnections, EnrollmentSystem.Shared.DatabaseConnections>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddGetAcademicYearsFeature();

        services.AddGetLevelsFeature();

        services.AddGetSectionsFeature();

        services.AddGetLevelSectionsFeature();

        services.AddGetLevelSubjectsFeature();

        services.AddGetSubjectDetailsFeature();

        services.AddGetStudentsFeature();

        services.AddGetEnrolledStudentsFeature();

        services.AddGetSubjectsFeature();

        services.AddGetStudentDetailsFeature();

        services.AddGetEnrollmentStudentFeature();

        services.AddGetUsersFeature();

        services.AddGetUserDetailsFeature();

        services.AddCreateAcademicYearFeature();

        services.AddUpdateAcademicYearFeature();

        services.AddDeleteAcademicYearFeature();

        services.AddCreateLevelFeature();

        services.AddUpdateLevelFeature();

        services.AddDeleteLevelFeature();

        services.AddCreateSectionFeature();

        services.AddUpdateSectionFeature();

        services.AddDeleteSectionFeature();

        services.AddCreateSubjectFeature();

        services.AddUpdateSubjectFeature();

        services.AddDeleteSubjectFeature();

        services.AddCreateUserFeature();

        services.AddUpdateUserFeature();

        services.AddDeleteUserFeature();

        services.AddGetNextStudentNumberFeature();

        services.AddCalculateStudentAgeFeature();

        services.AddCreateStudentFeature();

        services.AddUpdateStudentFeature();

        services.AddDeleteStudentFeature();

        services.AddEnrollStudentFeature();

        services.AddGetEnrolledSubjectsReportFeature();

        services.AddGetStudentsByGenderReportFeature();

        services.AddGetEnrollmentChartReportFeature();

        services.AddShowEnrollmentReportsFeature();

        services.AddShowEnrollmentDashboardFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
