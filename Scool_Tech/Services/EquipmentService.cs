using Scool_Tech.Data.Repositories;
using Scool_Tech.Models;

namespace Scool_Tech.Services;

public class EquipmentService(IEquipmentRepository repository) : IEquipmentService
{
    public Task<List<Equipment>> GetAllAsync(string? search, int? classroomId, int? statusId) =>
        repository.GetAllAsync(search, classroomId, statusId);

    public async Task<(bool Success, string Error)> SaveAsync(Equipment equipment)
    {
        if (string.IsNullOrWhiteSpace(equipment.Name))
        {
            return (false, "Название оборудования обязательно.");
        }

        if (string.IsNullOrWhiteSpace(equipment.InventoryNumber))
        {
            return (false, "Инвентарный номер обязателен.");
        }

        if (equipment.CategoryId <= 0 || equipment.StatusId <= 0)
        {
            return (false, "Нужно выбрать категорию и статус оборудования.");
        }

        if (await repository.ExistsByInventoryNumberAsync(equipment.InventoryNumber.Trim(), equipment.Id == 0 ? null : equipment.Id))
        {
            return (false, "Оборудование с таким инвентарным номером уже существует.");
        }

        equipment.Name = equipment.Name.Trim();
        equipment.InventoryNumber = equipment.InventoryNumber.Trim();
        equipment.Notes = string.IsNullOrWhiteSpace(equipment.Notes) ? null : equipment.Notes.Trim();

        if (equipment.Id == 0)
        {
            await repository.AddAsync(equipment);
        }
        else
        {
            await repository.UpdateAsync(equipment);
        }

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Equipment? equipment)
    {
        if (equipment is null)
        {
            return (false, "Не выбрано оборудование для удаления.");
        }

        await repository.DeleteAsync(equipment);
        return (true, string.Empty);
    }
}
