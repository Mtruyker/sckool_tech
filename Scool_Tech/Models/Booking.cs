using System;
using Scool_Tech.Helpers;

namespace Scool_Tech.Models;

public class Booking
{
    public int Id { get; set; }
    public int ClassroomId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public int AttendeeCount { get; set; }
    public string Status { get; set; } = "Активно";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Classroom? Classroom { get; set; }
    public User? User { get; set; }

    public DateTime LocalStartAt => DateTimeHelper.ToLocal(StartAt);
    public DateTime LocalEndAt => DateTimeHelper.ToLocal(EndAt);
    public string PeriodLabel => $"{LocalStartAt:dd.MM.yyyy HH:mm} - {LocalEndAt:HH:mm}";
}
