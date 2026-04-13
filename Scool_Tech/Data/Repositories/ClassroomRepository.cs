using Microsoft.EntityFrameworkCore;
using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public class ClassroomRepository(SchoolDbContext context) : IClassroomRepository
{
    public async Task<List<Classroom>> GetAllAsync(string? search, string? roomType)
    {
        var query = context.Classrooms
            .Include(x => x.ResponsibleEmployee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(x => x.RoomNumber.ToLower().Contains(search) || x.Name.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(roomType))
        {
            query = query.Where(x => x.RoomType == roomType);
        }

        return await query.OrderBy(x => x.RoomNumber).ToListAsync();
    }

    public async Task<List<Classroom>> GetAvailableAsync(DateTime startAt, DateTime endAt)
    {
        return await context.Classrooms
            .Include(x => x.ResponsibleEmployee)
            .Where(x => x.IsAvailable)
            .Where(x => !x.Bookings.Any(b => startAt < b.EndAt && endAt > b.StartAt))
            .OrderBy(x => x.RoomNumber)
            .ToListAsync();
    }

    public Task<Classroom?> GetByIdAsync(int id) => context.Classrooms.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> ExistsByRoomNumberAsync(string roomNumber, int? excludeId = null)
    {
        var query = context.Classrooms.Where(x => x.RoomNumber == roomNumber);
        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        return query.AnyAsync();
    }

    public async Task AddAsync(Classroom classroom)
    {
        await context.Classrooms.AddAsync(classroom);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Classroom classroom)
    {
        context.Classrooms.Update(classroom);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Classroom classroom)
    {
        context.Classrooms.Remove(classroom);
        await context.SaveChangesAsync();
    }
}
