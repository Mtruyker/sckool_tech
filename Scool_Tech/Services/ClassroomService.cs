using Scool_Tech.Data.Repositories;
using Scool_Tech.Models;

namespace Scool_Tech.Services;

public class ClassroomService(IClassroomRepository repository) : IClassroomService
{
    public Task<List<Classroom>> GetAllAsync(string? search, string? roomType) => repository.GetAllAsync(search, roomType);

    public Task<List<Classroom>> GetAvailableAsync(DateTime startAt, DateTime endAt) => repository.GetAvailableAsync(startAt, endAt);

    public async Task<(bool Success, string Error)> SaveAsync(Classroom classroom)
    {
        if (string.IsNullOrWhiteSpace(classroom.RoomNumber))
        {
            return (false, "Номер кабинета обязателен.");
        }

        if (string.IsNullOrWhiteSpace(classroom.Name))
        {
            return (false, "Название кабинета обязательно.");
        }

        if (classroom.Capacity <= 0)
        {
            return (false, "Вместимость должна быть больше нуля.");
        }

        if (await repository.ExistsByRoomNumberAsync(classroom.RoomNumber.Trim(), classroom.Id == 0 ? null : classroom.Id))
        {
            return (false, "Кабинет с таким номером уже существует.");
        }

        classroom.RoomNumber = classroom.RoomNumber.Trim();
        classroom.Name = classroom.Name.Trim();
        classroom.RoomType = classroom.RoomType.Trim();

        if (classroom.Id == 0)
        {
            await repository.AddAsync(classroom);
        }
        else
        {
            await repository.UpdateAsync(classroom);
        }

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Classroom? classroom)
    {
        if (classroom is null)
        {
            return (false, "Не выбран кабинет для удаления.");
        }

        await repository.DeleteAsync(classroom);
        return (true, string.Empty);
    }
}
