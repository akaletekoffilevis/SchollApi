using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchollApi.Models;

namespace SchollApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly SchollApiContext _db;

    public CoursesController(SchollApiContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> Get()
    {
        return await _db.Courses.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Course>> Get(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<Course>> Post(Course course)
    {
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Course>> Put(int id, Course course)
    {
        if (id != course.Id) return BadRequest();

        _db.Entry(course).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null) return NotFound();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
