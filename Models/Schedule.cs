namespace SchoolApi.Models;

public class Schedule
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int? TeacherId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Room { get; set; } = string.Empty;

    public Course? Course { get; set; }
    public Teacher? Teacher { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
