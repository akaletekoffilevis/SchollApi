using Microsoft.EntityFrameworkCore;
using SchoolApi.DTOs;
using SchoolApi.Models;

namespace SchoolApi.Services;

public class CourseService : ICourseService
{
    private readonly SchoolApiContext _db;

    public CourseService(SchoolApiContext db) => _db = db;

    private IQueryable<CourseDto> MapCourse(IQueryable<Course> q) =>
        q.Include(c => c.Teacher).Select(c => new CourseDto(
            c.Id, c.Name, c.Description, c.Credits,
            c.TeacherId, c.Teacher != null ? c.Teacher.FirstName + " " + c.Teacher.LastName : null));

    public async Task<PagedResult<CourseDto>> GetAllAsync(QueryParams qp)
    {
        var query = _db.Courses.AsQueryable();
        if (!string.IsNullOrWhiteSpace(qp.Search))
            query = query.Where(c => c.Name.Contains(qp.Search) || (c.Description != null && c.Description.Contains(qp.Search)));
        query = (qp.SortBy?.ToLower()) switch
        {
            "name" => qp.SortDir == "desc" ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
            "credits" => qp.SortDir == "desc" ? query.OrderByDescending(c => c.Credits) : query.OrderBy(c => c.Credits),
            _ => query.OrderBy(c => c.Id)
        };
        var total = await query.CountAsync();
        var items = await MapCourse(query).Skip((qp.Page - 1) * qp.PageSize).Take(qp.PageSize).ToListAsync();
        return new PagedResult<CourseDto>(items, total, qp.Page, qp.PageSize, (int)Math.Ceiling(total / (double)qp.PageSize));
    }

    public async Task<CourseDto?> GetByIdAsync(int id) =>
        await MapCourse(_db.Courses.Where(c => c.Id == id)).FirstOrDefaultAsync();

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        var course = new Course { Name = dto.Name, Description = dto.Description, Credits = dto.Credits, TeacherId = dto.TeacherId };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(course.Id))!;
    }

    public async Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto dto)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return null;
        course.Name = dto.Name; course.Description = dto.Description; course.Credits = dto.Credits; course.TeacherId = dto.TeacherId;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return false;
        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return true;
    }
}

public class StudentService : IStudentService
{
    private readonly SchoolApiContext _db;

    public StudentService(SchoolApiContext db) => _db = db;

    private static IQueryable<StudentDto> MapStudent(IQueryable<Student> q) =>
        q.Select(s => new StudentDto(s.Id, s.FirstName, s.LastName, s.Email, s.Phone, s.DateOfBirth, s.EnrollmentDate));

    public async Task<PagedResult<StudentDto>> GetAllAsync(QueryParams qp)
    {
        var query = _db.Students.AsQueryable();
        if (!string.IsNullOrWhiteSpace(qp.Search))
            query = query.Where(s => s.FirstName.Contains(qp.Search) || s.LastName.Contains(qp.Search) || s.Email.Contains(qp.Search));
        query = (qp.SortBy?.ToLower()) switch
        {
            "name" => qp.SortDir == "desc" ? query.OrderByDescending(s => s.LastName) : query.OrderBy(s => s.LastName),
            "email" => qp.SortDir == "desc" ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
            _ => query.OrderBy(s => s.Id)
        };
        var total = await query.CountAsync();
        var items = await MapStudent(query).Skip((qp.Page - 1) * qp.PageSize).Take(qp.PageSize).ToListAsync();
        return new PagedResult<StudentDto>(items, total, qp.Page, qp.PageSize, (int)Math.Ceiling(total / (double)qp.PageSize));
    }

    public async Task<StudentDto?> GetByIdAsync(int id) =>
        await MapStudent(_db.Students.Where(s => s.Id == id)).FirstOrDefaultAsync();

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var student = new Student { FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, Phone = dto.Phone, DateOfBirth = dto.DateOfBirth };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(student.Id))!;
    }

    public async Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var s = await _db.Students.FindAsync(id);
        if (s == null) return null;
        s.FirstName = dto.FirstName; s.LastName = dto.LastName; s.Email = dto.Email; s.Phone = dto.Phone; s.DateOfBirth = dto.DateOfBirth;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s == null) return false;
        _db.Students.Remove(s);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<ReportCardDto?> GetReportCardAsync(int studentId)
    {
        var student = await _db.Students.FindAsync(studentId);
        if (student == null) return null;
        var enrollments = await _db.Enrollments.Include(e => e.Course).Include(e => e.Student)
            .Where(e => e.StudentId == studentId)
            .Select(e => new EnrollmentDto(e.Id, e.StudentId, $"{e.Student.FirstName} {e.Student.LastName}", e.CourseId, e.Course.Name, e.EnrollmentDate, e.Grade))
            .ToListAsync();
        var grades = enrollments.Where(e => e.Grade.HasValue).Select(e => e.Grade!.Value).ToList();
        var avg = grades.Count != 0 ? Math.Round(grades.Average(), 2) : 0;
        return new ReportCardDto(studentId, $"{student.FirstName} {student.LastName}", avg, enrollments);
    }
}

public class TeacherService : ITeacherService
{
    private readonly SchoolApiContext _db;

    public TeacherService(SchoolApiContext db) => _db = db;

    private static IQueryable<TeacherDto> MapTeacher(IQueryable<Teacher> q) =>
        q.Select(t => new TeacherDto(t.Id, t.FirstName, t.LastName, t.Email, t.Phone, t.Specialization));

    public async Task<PagedResult<TeacherDto>> GetAllAsync(QueryParams qp)
    {
        var query = _db.Teachers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(qp.Search))
            query = query.Where(t => t.FirstName.Contains(qp.Search) || t.LastName.Contains(qp.Search) || t.Email.Contains(qp.Search) || (t.Specialization != null && t.Specialization.Contains(qp.Search)));
        query = (qp.SortBy?.ToLower()) switch
        {
            "name" => qp.SortDir == "desc" ? query.OrderByDescending(t => t.LastName) : query.OrderBy(t => t.LastName),
            "email" => qp.SortDir == "desc" ? query.OrderByDescending(t => t.Email) : query.OrderBy(t => t.Email),
            _ => query.OrderBy(t => t.Id)
        };
        var total = await query.CountAsync();
        var items = await MapTeacher(query).Skip((qp.Page - 1) * qp.PageSize).Take(qp.PageSize).ToListAsync();
        return new PagedResult<TeacherDto>(items, total, qp.Page, qp.PageSize, (int)Math.Ceiling(total / (double)qp.PageSize));
    }

    public async Task<TeacherDto?> GetByIdAsync(int id) =>
        await MapTeacher(_db.Teachers.Where(t => t.Id == id)).FirstOrDefaultAsync();

    public async Task<TeacherDto> CreateAsync(CreateTeacherDto dto)
    {
        var t = new Teacher { FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, Phone = dto.Phone, Specialization = dto.Specialization };
        _db.Teachers.Add(t);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(t.Id))!;
    }

    public async Task<TeacherDto?> UpdateAsync(int id, UpdateTeacherDto dto)
    {
        var t = await _db.Teachers.FindAsync(id);
        if (t == null) return null;
        t.FirstName = dto.FirstName; t.LastName = dto.LastName; t.Email = dto.Email; t.Phone = dto.Phone; t.Specialization = dto.Specialization;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var t = await _db.Teachers.FindAsync(id);
        if (t == null) return false;
        _db.Teachers.Remove(t);
        await _db.SaveChangesAsync();
        return true;
    }
}

public class EnrollmentService : IEnrollmentService
{
    private readonly SchoolApiContext _db;

    public EnrollmentService(SchoolApiContext db) => _db = db;

    private IQueryable<EnrollmentDto> MapEnrollment(IQueryable<Enrollment> q) =>
        q.Include(e => e.Student).Include(e => e.Course)
            .Select(e => new EnrollmentDto(e.Id, e.StudentId, e.Student.FirstName + " " + e.Student.LastName,
                e.CourseId, e.Course.Name, e.EnrollmentDate, e.Grade));

    public async Task<PagedResult<EnrollmentDto>> GetAllAsync(QueryParams qp)
    {
        var query = _db.Enrollments.AsQueryable();
        if (!string.IsNullOrWhiteSpace(qp.Search))
            query = query.Where(e => e.Student.FirstName.Contains(qp.Search) || e.Student.LastName.Contains(qp.Search) || e.Course.Name.Contains(qp.Search));
        var total = await query.CountAsync();
        var items = await MapEnrollment(query.OrderBy(e => e.Id)).Skip((qp.Page - 1) * qp.PageSize).Take(qp.PageSize).ToListAsync();
        return new PagedResult<EnrollmentDto>(items, total, qp.Page, qp.PageSize, (int)Math.Ceiling(total / (double)qp.PageSize));
    }

    public async Task<EnrollmentDto?> GetByIdAsync(int id) =>
        await MapEnrollment(_db.Enrollments.Where(e => e.Id == id)).FirstOrDefaultAsync();

    public async Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto)
    {
        if (await _db.Enrollments.AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId))
            throw new InvalidOperationException("Student already enrolled in this course");
        var enrollment = new Enrollment { StudentId = dto.StudentId, CourseId = dto.CourseId };
        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(enrollment.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var e = await _db.Enrollments.FindAsync(id);
        if (e == null) return false;
        _db.Enrollments.Remove(e);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<EnrollmentDto?> UpdateGradeAsync(int id, UpdateGradeDto dto)
    {
        var e = await _db.Enrollments.FindAsync(id);
        if (e == null) return null;
        e.Grade = dto.Grade;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<List<EnrollmentDto>> GetByStudentAsync(int studentId) =>
        await _db.Enrollments.Include(e => e.Student).Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .Select(e => new EnrollmentDto(e.Id, e.StudentId, $"{e.Student.FirstName} {e.Student.LastName}", e.CourseId, e.Course.Name, e.EnrollmentDate, e.Grade))
            .ToListAsync();

    public async Task<List<EnrollmentDto>> GetByCourseAsync(int courseId) =>
        await _db.Enrollments.Include(e => e.Student).Include(e => e.Course)
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentDto(e.Id, e.StudentId, $"{e.Student.FirstName} {e.Student.LastName}", e.CourseId, e.Course.Name, e.EnrollmentDate, e.Grade))
            .ToListAsync();
}

public class ScheduleService : IScheduleService
{
    private readonly SchoolApiContext _db;

    public ScheduleService(SchoolApiContext db) => _db = db;

    public async Task<List<ScheduleDto>> GetAllAsync() =>
        await _db.Schedules.Include(s => s.Course).Include(s => s.Teacher)
            .OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime)
            .Select(s => new ScheduleDto(s.Id, s.CourseId, s.Course.Name, s.TeacherId,
                s.Teacher != null ? $"{s.Teacher.FirstName} {s.Teacher.LastName}" : null,
                s.DayOfWeek.ToString(), s.StartTime.ToString(), s.EndTime.ToString(), s.Room))
            .ToListAsync();

    public async Task<ScheduleDto?> GetByIdAsync(int id) =>
        await _db.Schedules.Include(s => s.Course).Include(s => s.Teacher)
            .Where(s => s.Id == id)
            .Select(s => new ScheduleDto(s.Id, s.CourseId, s.Course.Name, s.TeacherId,
                s.Teacher != null ? $"{s.Teacher.FirstName} {s.Teacher.LastName}" : null,
                s.DayOfWeek.ToString(), s.StartTime.ToString(), s.EndTime.ToString(), s.Room))
            .FirstOrDefaultAsync();

    public async Task<ScheduleDto> CreateAsync(CreateScheduleDto dto)
    {
        var schedule = new Schedule
        {
            CourseId = dto.CourseId,
            TeacherId = dto.TeacherId,
            DayOfWeek = Enum.Parse<DayOfWeek>(dto.DayOfWeek),
            StartTime = TimeSpan.Parse(dto.StartTime),
            EndTime = TimeSpan.Parse(dto.EndTime),
            Room = dto.Room
        };
        _db.Schedules.Add(schedule);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(schedule.Id))!;
    }

    public async Task<ScheduleDto?> UpdateAsync(int id, UpdateScheduleDto dto)
    {
        var s = await _db.Schedules.FindAsync(id);
        if (s == null) return null;
        s.TeacherId = dto.TeacherId;
        s.DayOfWeek = Enum.Parse<DayOfWeek>(dto.DayOfWeek);
        s.StartTime = TimeSpan.Parse(dto.StartTime);
        s.EndTime = TimeSpan.Parse(dto.EndTime);
        s.Room = dto.Room;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var s = await _db.Schedules.FindAsync(id);
        if (s == null) return false;
        _db.Schedules.Remove(s);
        await _db.SaveChangesAsync();
        return true;
    }
}

public class AttendanceService : IAttendanceService
{
    private readonly SchoolApiContext _db;

    public AttendanceService(SchoolApiContext db) => _db = db;

    public async Task<List<AttendanceDto>> GetByScheduleAsync(int scheduleId, DateTime? date = null)
    {
        var query = _db.Attendances.Include(a => a.Student).Where(a => a.ScheduleId == scheduleId);
        if (date.HasValue) query = query.Where(a => a.Date.Date == date.Value.Date);
        return await query.Select(a => new AttendanceDto(a.Id, a.ScheduleId, a.StudentId,
            $"{a.Student.FirstName} {a.Student.LastName}", a.Date, a.Status.ToString(), a.Notes)).ToListAsync();
    }

    public async Task<List<AttendanceDto>> GetByStudentAsync(int studentId) =>
        await _db.Attendances.Include(a => a.Student).Where(a => a.StudentId == studentId)
            .Select(a => new AttendanceDto(a.Id, a.ScheduleId, a.StudentId,
                $"{a.Student.FirstName} {a.Student.LastName}", a.Date, a.Status.ToString(), a.Notes)).ToListAsync();

    public async Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto)
    {
        var attendance = new Attendance
        {
            ScheduleId = dto.ScheduleId,
            StudentId = dto.StudentId,
            Date = dto.Date,
            Status = Enum.Parse<AttendanceStatus>(dto.Status),
            Notes = dto.Notes
        };
        _db.Attendances.Add(attendance);
        await _db.SaveChangesAsync();
        return (await _db.Attendances.Include(a => a.Student)
            .Where(a => a.Id == attendance.Id)
            .Select(a => new AttendanceDto(a.Id, a.ScheduleId, a.StudentId,
                $"{a.Student.FirstName} {a.Student.LastName}", a.Date, a.Status.ToString(), a.Notes))
            .FirstAsync())!;
    }

    public async Task<AttendanceDto?> UpdateAsync(int id, UpdateAttendanceDto dto)
    {
        var a = await _db.Attendances.FindAsync(id);
        if (a == null) return null;
        a.Status = Enum.Parse<AttendanceStatus>(dto.Status);
        a.Notes = dto.Notes;
        await _db.SaveChangesAsync();
        return await _db.Attendances.Include(att => att.Student)
            .Where(att => att.Id == id)
            .Select(att => new AttendanceDto(att.Id, att.ScheduleId, att.StudentId,
                $"{att.Student.FirstName} {att.Student.LastName}", att.Date, att.Status.ToString(), att.Notes))
            .FirstOrDefaultAsync();
    }
}
