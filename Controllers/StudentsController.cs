using CollegeManagementAPI.Dtos;
using CollegeManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAll()
    {
        var students = await _studentService.GetAllAsync();
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student is null)
        {
            return NotFound(new { message = $"Student with ID {id} was not found." });
        }

        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create([FromBody] CreateStudentDto dto)
    {
        var (created, error) = await _studentService.CreateAsync(dto);
        if (created is null)
        {
            return BadRequest(new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = created.StudentId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> Update(int id, [FromBody] UpdateStudentDto dto)
    {
        var (found, updated, error) = await _studentService.UpdateAsync(id, dto);
        if (!found)
        {
            return NotFound(new { message = $"Student with ID {id} was not found." });
        }

        if (updated is null)
        {
            return BadRequest(new { message = error });
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Student with ID {id} was not found." });
        }

        return NoContent();
    }
}
