using CollegeManagementAPI.Data;
using CollegeManagementAPI.Dtos;
using CollegeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementAPI.Services;

public class DepartmentService(ApplicationDbContext _context) : IDepartmentService
{
    public async Task<IEnumerable<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.DepartmentId)
            .ToListAsync();

        return departments.Select(MapToDto);
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DepartmentId == id);

        return department is null ? null : MapToDto(department);
    }

    public async Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName.Trim()
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return MapToDto(department);
    }

    public async Task<DepartmentResponseDto?> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department is null)
        {
            return null;
        }

        department.DepartmentName = dto.DepartmentName.Trim();
        await _context.SaveChangesAsync();

        return MapToDto(department);
    }

    public async Task<(bool Found, bool Deleted, string? Error)> DeleteAsync(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department is null)
        {
            return (false, false, null);
        }

        var hasStudents = await _context.Students.AnyAsync(s => s.DepartmentId == id);
        if (hasStudents)
        {
            return (true, false, "Cannot delete a department that still has enrolled students.");
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return (true, true, null);
    }

    private static DepartmentResponseDto MapToDto(Department department) => new()
    {
        DepartmentId = department.DepartmentId,
        DepartmentName = department.DepartmentName
    };
}
