using CollegeManagementAPI.Dtos;

namespace CollegeManagementAPI.Services;

public interface IStudentService
{
    Task<IEnumerable<StudentResponseDto>> GetAllAsync();
    Task<StudentResponseDto?> GetByIdAsync(int id);
    Task<(StudentResponseDto? Student, string? Error)> CreateAsync(CreateStudentDto dto);
    Task<(bool Found, StudentResponseDto? Student, string? Error)> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
}
