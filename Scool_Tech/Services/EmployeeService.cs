using Scool_Tech.Data.Repositories;
using Scool_Tech.Models;

namespace Scool_Tech.Services;

public class EmployeeService(IEmployeeRepository repository) : IEmployeeService
{
    public Task<List<Employee>> GetAllAsync(string? search) => repository.GetAllAsync(search);

    public async Task<(bool Success, string Error)> SaveAsync(Employee employee)
    {
        if (string.IsNullOrWhiteSpace(employee.LastName) || string.IsNullOrWhiteSpace(employee.FirstName))
        {
            return (false, "Фамилия и имя сотрудника обязательны.");
        }

        if (string.IsNullOrWhiteSpace(employee.Position))
        {
            return (false, "Должность сотрудника обязательна.");
        }

        if (await repository.ExistsByEmailAsync(employee.Email?.Trim(), employee.Id == 0 ? null : employee.Id))
        {
            return (false, "Сотрудник с таким email уже существует.");
        }

        employee.LastName = employee.LastName.Trim();
        employee.FirstName = employee.FirstName.Trim();
        employee.MiddleName = string.IsNullOrWhiteSpace(employee.MiddleName) ? null : employee.MiddleName.Trim();
        employee.Position = employee.Position.Trim();
        employee.Email = string.IsNullOrWhiteSpace(employee.Email) ? null : employee.Email.Trim();

        if (employee.Id == 0)
        {
            await repository.AddAsync(employee);
        }
        else
        {
            await repository.UpdateAsync(employee);
        }

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Employee? employee)
    {
        if (employee is null)
        {
            return (false, "Не выбран сотрудник для удаления.");
        }

        await repository.DeleteAsync(employee);
        return (true, string.Empty);
    }
}
