using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scool_Tech.Data;
using Scool_Tech.Data.Repositories;
using Scool_Tech.Services;
using Scool_Tech.ViewModels;
using Scool_Tech.ViewModels.Dialogs;
using Scool_Tech.ViewModels.Pages;

namespace Scool_Tech.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceProvider Build()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<AppEnvironment>();

        services.AddDbContext<SchoolDbContext>((provider, options) =>
        {
            var environment = provider.GetRequiredService<AppEnvironment>();
            options.UseNpgsql(environment.ConnectionString);
        });

        services.AddScoped<IClassroomRepository, ClassroomRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ILookupRepository, LookupRepository>();

        services.AddSingleton<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IClassroomService, ClassroomService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IEquipmentService, EquipmentService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ILookupService, LookupService>();
        services.AddSingleton<IDialogService, DialogService>();

        services.AddTransient<LoginWindowViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<ClassroomsViewModel>();
        services.AddTransient<EquipmentViewModel>();
        services.AddTransient<BookingsViewModel>();
        services.AddTransient<EmployeesViewModel>();
        services.AddTransient<ClassroomEditorViewModel>();
        services.AddTransient<EquipmentEditorViewModel>();
        services.AddTransient<BookingEditorViewModel>();
        services.AddTransient<EmployeeEditorViewModel>();

        return services.BuildServiceProvider();
    }
}
