namespace SchoolApi.DTOs;

// ─── Courses ──────────────────────────────────────────────
public record CourseDto(
    int Id, string Name, string? Description, int Credits,
    int? TeacherId, string? TeacherName
);

public record CreateCourseDto(
    string Name, string? Description, int Credits = 1, int? TeacherId = null
);

public record UpdateCourseDto(
    string Name, string? Description, int Credits = 1, int? TeacherId = null
);

// ─── Students ─────────────────────────────────────────────
public record StudentDto(
    int Id, string FirstName, string LastName, string Email,
    string? Phone, DateTime DateOfBirth, DateTime EnrollmentDate
);

public record CreateStudentDto(
    string FirstName, string LastName, string Email,
    string? Phone, DateTime DateOfBirth
);

public record UpdateStudentDto(
    string FirstName, string LastName, string Email,
    string? Phone, DateTime DateOfBirth
);

// ─── Teachers ─────────────────────────────────────────────
public record TeacherDto(
    int Id, string FirstName, string LastName, string Email,
    string? Phone, string? Specialization
);

public record CreateTeacherDto(
    string FirstName, string LastName, string Email,
    string? Phone, string? Specialization
);

public record UpdateTeacherDto(
    string FirstName, string LastName, string Email,
    string? Phone, string? Specialization
);

// ─── Enrollments ──────────────────────────────────────────
public record EnrollmentDto(
    int Id, int StudentId, string StudentName,
    int CourseId, string CourseName,
    DateTime EnrollmentDate, double? Grade
);

public record CreateEnrollmentDto(int StudentId, int CourseId);

public record UpdateGradeDto(double Grade);

// ─── Schedule ─────────────────────────────────────────────
public record ScheduleDto(
    int Id, int CourseId, string? CourseName,
    int? TeacherId, string? TeacherName,
    string DayOfWeek, string StartTime, string EndTime, string Room
);

public record CreateScheduleDto(
    int CourseId, int? TeacherId,
    string DayOfWeek, string StartTime, string EndTime, string Room
);

public record UpdateScheduleDto(
    int? TeacherId, string DayOfWeek,
    string StartTime, string EndTime, string Room
);

// ─── Attendance ───────────────────────────────────────────
public record AttendanceDto(
    int Id, int ScheduleId, int StudentId, string? StudentName,
    DateTime Date, string Status, string? Notes
);

public record CreateAttendanceDto(
    int ScheduleId, int StudentId, DateTime Date, string Status, string? Notes
);

public record UpdateAttendanceDto(string Status, string? Notes);

// ─── Auth ─────────────────────────────────────────────────
public record RegisterDto(string Email, string Password, string FirstName, string LastName, string Role = "Student");

public record LoginDto(string Email, string Password);

public record AuthResponseDto(string Token, string Email, string Role, string FirstName, string LastName);

// ─── Report Card ──────────────────────────────────────────
public record ReportCardDto(
    int StudentId, string StudentName,
    double Average, List<EnrollmentDto> Enrollments
);

// ─── Pagination ───────────────────────────────────────────
public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize, int TotalPages);

public record QueryParams(int Page = 1, int PageSize = 20, string? Search = null, string? SortBy = null, string? SortDir = null);
