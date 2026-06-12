namespace SchoolApi.Models;

public enum AttendanceStatus
{
    Present,
    Absent,
    Late,
    Excused
}

public class Attendance
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }

    public Schedule? Schedule { get; set; }
    public Student? Student { get; set; }
}
