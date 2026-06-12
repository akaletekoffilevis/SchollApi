using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Services;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _service;
    public EnrollmentsController(IEnrollmentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<EnrollmentDto>>> GetAll([FromQuery] QueryParams qp) =>
        Ok(await _service.GetAllAsync(qp));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EnrollmentDto>> GetById(int id)
    {
        var e = await _service.GetByIdAsync(id);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpPost]
    public async Task<ActionResult<EnrollmentDto>> Create(CreateEnrollmentDto dto)
    {
        try
        {
            var e = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = e.Id }, e);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();

    [HttpPatch("{id:int}/grade")]
    public async Task<ActionResult<EnrollmentDto>> UpdateGrade(int id, UpdateGradeDto dto)
    {
        var e = await _service.UpdateGradeAsync(id, dto);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpGet("by-student/{studentId:int}")]
    public async Task<ActionResult<List<EnrollmentDto>>> GetByStudent(int studentId) =>
        Ok(await _service.GetByStudentAsync(studentId));

    [HttpGet("by-course/{courseId:int}")]
    public async Task<ActionResult<List<EnrollmentDto>>> GetByCourse(int courseId) =>
        Ok(await _service.GetByCourseAsync(courseId));
}
