using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Services;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentDto>>> GetAll([FromQuery] QueryParams qp) =>
        Ok(await _service.GetAllAsync(qp));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto>> GetById(int id)
    {
        var s = await _service.GetByIdAsync(id);
        return s is null ? NotFound() : Ok(s);
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> Create(CreateStudentDto dto)
    {
        var s = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentDto>> Update(int id, UpdateStudentDto dto)
    {
        var s = await _service.UpdateAsync(id, dto);
        return s is null ? NotFound() : Ok(s);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();

    [HttpGet("{id:int}/report")]
    public async Task<ActionResult<ReportCardDto>> GetReport(int id)
    {
        var r = await _service.GetReportCardAsync(id);
        return r is null ? NotFound() : Ok(r);
    }
}
