using CollegeManagementAPI.Dtos;

namespace CollegeManagementAPI.Services;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto?> GetByIdAsync(int id);
    Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto);
    Task<DepartmentResponseDto?> UpdateAsync(int id, UpdateDepartmentDto dto);
    Task<(bool Found, bool Deleted, string? Error)> DeleteAsync(int id);
}
