using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync(string? search);
    Task<Employee?> GetByIdAsync(int id);
    Task<bool> ExistsByEmailAsync(string? email, int? excludeId = null);
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(Employee employee);
}
