using System;
using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Employees;

#region Related declarations

public static class CreateEmployeeRegistration
{
    public static IServiceCollection AddCreateEmployeeFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmEmployee>(sp => new("", "Add New Employee", sp))
        .AddTransient<Func<string, string, LeaveManagementSystem.frmEmployee>>(sp => (id, title) => new(id, title, sp))
        .AddTransient<EmployeesCreateEmployeeService>();
}

#endregion
