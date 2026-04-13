using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;
using Scool_Tech.Models;
using Scool_Tech.ViewModels.Dialogs;
using Scool_Tech.Views.Dialogs;

namespace Scool_Tech.Services;

public class DialogService(IServiceProvider serviceProvider) : IDialogService
{
    public async Task<bool> ShowClassroomEditorAsync(Classroom classroom, string title)
    {
        using var scope = serviceProvider.CreateScope();
        var vm = scope.ServiceProvider.GetRequiredService<ClassroomEditorViewModel>();
        await vm.ConfigureAsync(classroom, title);
        var window = new ClassroomEditorWindow { DataContext = vm };
        return await ShowDialogAsync(window);
    }

    public async Task<bool> ShowEquipmentEditorAsync(Equipment equipment, string title)
    {
        using var scope = serviceProvider.CreateScope();
        var vm = scope.ServiceProvider.GetRequiredService<EquipmentEditorViewModel>();
        await vm.ConfigureAsync(equipment, title);
        var window = new EquipmentEditorWindow { DataContext = vm };
        return await ShowDialogAsync(window);
    }

    public async Task<bool> ShowBookingEditorAsync(Booking booking, string title)
    {
        using var scope = serviceProvider.CreateScope();
        var vm = scope.ServiceProvider.GetRequiredService<BookingEditorViewModel>();
        await vm.ConfigureAsync(booking, title);
        var window = new BookingEditorWindow { DataContext = vm };
        return await ShowDialogAsync(window);
    }

    public async Task<bool> ShowEmployeeEditorAsync(Employee employee, string title)
    {
        using var scope = serviceProvider.CreateScope();
        var vm = scope.ServiceProvider.GetRequiredService<EmployeeEditorViewModel>();
        await vm.ConfigureAsync(employee, title);
        var window = new EmployeeEditorWindow { DataContext = vm };
        return await ShowDialogAsync(window);
    }

    public async Task ShowMessageAsync(string title, string message)
    {
        var owner = GetOwnerWindow();
        if (owner is null)
        {
            return;
        }

        var window = new MessageDialogWindow(title, message);
        await window.ShowDialog(owner);
    }

    public async Task<bool> ShowConfirmationAsync(string title, string message)
    {
        var owner = GetOwnerWindow();
        if (owner is null)
        {
            return false;
        }

        var window = new ConfirmationDialogWindow(title, message);
        return await window.ShowDialog<bool>(owner);
    }

    private static async Task<bool> ShowDialogAsync(Window window)
    {
        var owner = GetOwnerWindow();
        if (owner is null)
        {
            return false;
        }

        return await window.ShowDialog<bool>(owner);
    }

    private static Window? GetOwnerWindow()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            return null;
        }

        return desktop.Windows.FirstOrDefault(x => x.IsActive) ?? desktop.MainWindow;
    }
}
