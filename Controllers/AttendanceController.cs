using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Services;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _service;
    public AttendanceController(IAttendanceService service) => _service = service;

    [HttpGet("by-schedule/{scheduleId:int}")]
    public async Task<ActionResult<List<AttendanceDto>>> GetBySchedule(int scheduleId, [FromQuery] DateTime? date) =>
        Ok(await _service.GetByScheduleAsync(scheduleId, date));

    [HttpGet("by-student/{studentId:int}")]
    public async Task<ActionResult<List<AttendanceDto>>> GetByStudent(int studentId) =>
        Ok(await _service.GetByStudentAsync(studentId));

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto dto)
    {
        var a = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetBySchedule), new { scheduleId = a.ScheduleId }, a);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AttendanceDto>> Update(int id, UpdateAttendanceDto dto)
    {
        var a = await _service.UpdateAsync(id, dto);
        return a is null ? NotFound() : Ok(a);
    }
}
