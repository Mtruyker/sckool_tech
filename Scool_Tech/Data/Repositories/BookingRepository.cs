using Microsoft.EntityFrameworkCore;
using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public class BookingRepository(SchoolDbContext context) : IBookingRepository
{
    public async Task<List<Booking>> GetAllAsync(int? classroomId, DateTime? dayStartUtc, DateTime? dayEndUtc)
    {
        var query = context.Bookings
            .Include(x => x.Classroom)
            .Include(x => x.User)
            .ThenInclude(x => x!.Employee)
            .AsQueryable();

        if (classroomId.HasValue)
        {
            query = query.Where(x => x.ClassroomId == classroomId.Value);
        }

        if (dayStartUtc.HasValue && dayEndUtc.HasValue)
        {
            query = query.Where(x => x.StartAt < dayEndUtc.Value && x.EndAt >= dayStartUtc.Value);
        }

        return await query.OrderBy(x => x.StartAt).ToListAsync();
    }

    public async Task<List<Booking>> GetByClassroomAsync(int classroomId)
    {
        return await context.Bookings
            .Include(x => x.User)
            .ThenInclude(x => x!.Employee)
            .Where(x => x.ClassroomId == classroomId)
            .OrderBy(x => x.StartAt)
            .ToListAsync();
    }

    public Task<Booking?> GetByIdAsync(int id) => context.Bookings.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> HasConflictAsync(int classroomId, DateTime startAt, DateTime endAt, int? excludeBookingId = null)
    {
        var query = context.Bookings.Where(x => x.ClassroomId == classroomId && startAt < x.EndAt && endAt > x.StartAt);
        if (excludeBookingId.HasValue)
        {
            query = query.Where(x => x.Id != excludeBookingId.Value);
        }

        return query.AnyAsync();
    }

    public async Task AddAsync(Booking booking)
    {
        await context.Bookings.AddAsync(booking);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        context.Bookings.Update(booking);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
    }
}
