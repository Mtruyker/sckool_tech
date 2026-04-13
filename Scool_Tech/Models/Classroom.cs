using System;
using System.Collections.Generic;

namespace Scool_Tech.Models;

public class Classroom
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int? ResponsibleEmployeeId { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Employee? ResponsibleEmployee { get; set; }
    public ICollection<Equipment> EquipmentItems { get; set; } = new List<Equipment>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public string DisplayName => $"{RoomNumber} - {Name}";
}
