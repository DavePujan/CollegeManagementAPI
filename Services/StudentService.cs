using CollegeManagementAPI.Data;
using CollegeManagementAPI.Dtos;
using CollegeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementAPI.Services;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;

    public StudentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StudentResponseDto>> GetAllAsync()
    {
        var students = await _context.Students
            .AsNoTracking()
            .Include(s => s.Department)
            .OrderBy(s => s.StudentId)
            .ToListAsync();

        return students.Select(MapToDto);
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .Include(s => s.Department)
            .FirstOrDefaultAsync(s => s.StudentId == id);

        return student is null ? null : MapToDto(student);
    }

    public async Task<(StudentResponseDto? Student, string? Error)> CreateAsync(CreateStudentDto dto)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DepartmentId == dto.DepartmentId);

        if (department is null)
        {
            return (null, $"Department with ID {dto.DepartmentId} was not found.");
        }

        var student = new Student
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.Trim(),
            DepartmentId = dto.DepartmentId
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        student.Department = department;
        return (MapToDto(student), null);
    }

    public async Task<(bool Found, StudentResponseDto? Student, string? Error)> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return (false, null, null);
        }

        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DepartmentId == dto.DepartmentId);

        if (department is null)
        {
            return (true, null, $"Department with ID {dto.DepartmentId} was not found.");
        }

        student.Name = dto.Name.Trim();
        student.Email = dto.Email.Trim();
        student.Phone = dto.Phone.Trim();
        student.DepartmentId = dto.DepartmentId;

        await _context.SaveChangesAsync();

        student.Department = department;
        return (true, MapToDto(student), null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return false;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return true;
    }

    private static StudentResponseDto MapToDto(Student student) => new()
    {
        StudentId = student.StudentId,
        Name = student.Name,
        Email = student.Email,
        Phone = student.Phone,
        DepartmentId = student.DepartmentId,
        DepartmentName = student.Department?.DepartmentName ?? string.Empty
    };
}
