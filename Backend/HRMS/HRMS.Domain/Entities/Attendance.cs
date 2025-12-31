namespace HRMS.Domain.Entities;

public class Attendance
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public DateTime Date { get; set; }

    public DateTime? ClockInTime { get; set; }
    public DateTime? ClockOutTime { get; set; }
}
