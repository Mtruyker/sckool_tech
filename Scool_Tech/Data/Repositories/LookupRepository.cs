using Microsoft.EntityFrameworkCore;
using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public class LookupRepository(SchoolDbContext context) : ILookupRepository
{
    public Task<List<Role>> GetRolesAsync() => context.Roles.OrderBy(x => x.Name).ToListAsync();

    public Task<List<EquipmentCategory>> GetEquipmentCategoriesAsync() =>
        context.EquipmentCategories.OrderBy(x => x.Name).ToListAsync();

    public Task<List<EquipmentStatus>> GetEquipmentStatusesAsync() =>
        context.EquipmentStatuses.OrderBy(x => x.Name).ToListAsync();

    public Task<List<string>> GetRoomTypesAsync() =>
        context.Classrooms.Select(x => x.RoomType).Distinct().OrderBy(x => x).ToListAsync();
}
