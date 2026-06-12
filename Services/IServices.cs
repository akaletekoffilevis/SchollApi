using SchoolApi.DTOs;

namespace SchoolApi.Services;

public interface ICourseService
{
    Task<PagedResult<CourseDto>> GetAllAsync(QueryParams qp);
    Task<CourseDto?> GetByIdAsync(int id);
    Task<CourseDto> CreateAsync(CreateCourseDto dto);
    Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetAllAsync(QueryParams qp);
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<ReportCardDto?> GetReportCardAsync(int studentId);
}

public interface ITeacherService
{
    Task<PagedResult<TeacherDto>> GetAllAsync(QueryParams qp);
    Task<TeacherDto?> GetByIdAsync(int id);
    Task<TeacherDto> CreateAsync(CreateTeacherDto dto);
    Task<TeacherDto?> UpdateAsync(int id, UpdateTeacherDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IEnrollmentService
{
    Task<PagedResult<EnrollmentDto>> GetAllAsync(QueryParams qp);
    Task<EnrollmentDto?> GetByIdAsync(int id);
    Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<EnrollmentDto?> UpdateGradeAsync(int id, UpdateGradeDto dto);
    Task<List<EnrollmentDto>> GetByStudentAsync(int studentId);
    Task<List<EnrollmentDto>> GetByCourseAsync(int courseId);
}

public interface IScheduleService
{
    Task<List<ScheduleDto>> GetAllAsync();
    Task<ScheduleDto?> GetByIdAsync(int id);
    Task<ScheduleDto> CreateAsync(CreateScheduleDto dto);
    Task<ScheduleDto?> UpdateAsync(int id, UpdateScheduleDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IAttendanceService
{
    Task<List<AttendanceDto>> GetByScheduleAsync(int scheduleId, DateTime? date = null);
    Task<List<AttendanceDto>> GetByStudentAsync(int studentId);
    Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto);
    Task<AttendanceDto?> UpdateAsync(int id, UpdateAttendanceDto dto);
}
