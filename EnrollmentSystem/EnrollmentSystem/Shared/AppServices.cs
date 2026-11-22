using EnrollmentSystem.Features.Home.Dashboard;
using EnrollmentSystem.Features.Reports.EnrollmentReports;
using EnrollmentSystem.Shared.AcademicLookups;
using EnrollmentSystem.Features.Academics.Sections;
using EnrollmentSystem.Features.Enrollment.StudentEnrollment;
using EnrollmentSystem.Features.Academics.Subjects;
using EnrollmentSystem.Shared.StudentLookups;
using EnrollmentSystem.Features.Students.StudentRecords;
using EnrollmentSystem.Features.Administration.Users;
using EnrollmentSystem.Features.Academics.AcademicYears;
using EnrollmentSystem.Features.Academics.Levels;
using EnrollmentSystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace EnrollmentSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton<EnrollmentSystem.Shared.IDatabaseConnections, EnrollmentSystem.Shared.DatabaseConnections>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddAcademicYearsScreen();

        services.AddGetAcademicYearsFeature();

        services.AddLevelsScreen();

        services.AddGetLevelsFeature();

        services.AddGetSectionsFeature();

        services.AddGetLevelSectionsFeature();

        services.AddGetLevelSubjectsFeature();

        services.AddGetSubjectDetailsFeature();

        services.AddStudentRecordsScreen();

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
