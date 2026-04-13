using Microsoft.EntityFrameworkCore;
using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public class EmployeeRepository(SchoolDbContext context) : IEmployeeRepository
{
    public async Task<List<Employee>> GetAllAsync(string? search)
    {
        var query = context.Employees.Include(x => x.User).ThenInclude(x => x!.Role).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(x =>
                x.LastName.ToLower().Contains(search) ||
                x.FirstName.ToLower().Contains(search) ||
                (x.Email != null && x.Email.ToLower().Contains(search)) ||
                x.Position.ToLower().Contains(search));
        }

        return await query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync();
    }

    public Task<Employee?> GetByIdAsync(int id) => context.Employees.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> ExistsByEmailAsync(string? email, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Task.FromResult(false);
        }

        var query = context.Employees.Where(x => x.Email == email);
        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        return query.AnyAsync();
    }

    public async Task AddAsync(Employee employee)
    {
        await context.Employees.AddAsync(employee);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        context.Employees.Update(employee);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Employee employee)
    {
        context.Employees.Remove(employee);
        await context.SaveChangesAsync();
    }
}
