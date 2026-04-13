using System;
using System.Collections.Generic;
using System.Linq;

namespace Scool_Tech.Models;

public class Employee
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Position { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public ICollection<Classroom> ResponsibleClassrooms { get; set; } = new List<Classroom>();
    public ICollection<Equipment> ResponsibleEquipment { get; set; } = new List<Equipment>();

    public string FullName => string.Join(" ", new[] { LastName, FirstName, MiddleName }.Where(x => !string.IsNullOrWhiteSpace(x)));
}
