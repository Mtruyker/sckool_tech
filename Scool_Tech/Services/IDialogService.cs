using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface IDialogService
{
    Task<bool> ShowClassroomEditorAsync(Classroom classroom, string title);
    Task<bool> ShowEquipmentEditorAsync(Equipment equipment, string title);
    Task<bool> ShowBookingEditorAsync(Booking booking, string title);
    Task<bool> ShowEmployeeEditorAsync(Employee employee, string title);
    Task ShowMessageAsync(string title, string message);
    Task<bool> ShowConfirmationAsync(string title, string message);
}
