using Microsoft.EntityFrameworkCore;
using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public class EquipmentRepository(SchoolDbContext context) : IEquipmentRepository
{
    public async Task<List<Equipment>> GetAllAsync(string? search, int? classroomId, int? statusId)
    {
        var query = context.Equipment
            .Include(x => x.Category)
            .Include(x => x.Status)
            .Include(x => x.Classroom)
            .Include(x => x.ResponsibleEmployee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(x =>
                x.Name.ToLower().Contains(search) ||
                x.InventoryNumber.ToLower().Contains(search) ||
                x.Category!.Name.ToLower().Contains(search));
        }

        if (classroomId.HasValue)
        {
            query = query.Where(x => x.ClassroomId == classroomId.Value);
        }

        if (statusId.HasValue)
        {
            query = query.Where(x => x.StatusId == statusId.Value);
        }

        return await query.OrderBy(x => x.Name).ToListAsync();
    }

    public Task<Equipment?> GetByIdAsync(int id) => context.Equipment.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> ExistsByInventoryNumberAsync(string inventoryNumber, int? excludeId = null)
    {
        var query = context.Equipment.Where(x => x.InventoryNumber == inventoryNumber);
        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        return query.AnyAsync();
    }

    public async Task AddAsync(Equipment equipment)
    {
        await context.Equipment.AddAsync(equipment);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Equipment equipment)
    {
        context.Equipment.Update(equipment);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Equipment equipment)
    {
        context.Equipment.Remove(equipment);
        await context.SaveChangesAsync();
    }
}
