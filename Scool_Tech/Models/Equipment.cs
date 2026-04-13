using System;

namespace Scool_Tech.Models;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int StatusId { get; set; }
    public int? ClassroomId { get; set; }
    public int? ResponsibleEmployeeId { get; set; }
    public DateOnly ReceiptDate { get; set; }
    public decimal? Cost { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public EquipmentCategory? Category { get; set; }
    public EquipmentStatus? Status { get; set; }
    public Classroom? Classroom { get; set; }
    public Employee? ResponsibleEmployee { get; set; }
}
