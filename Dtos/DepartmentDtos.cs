using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI.Dtos;

public class DepartmentResponseDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}

public class CreateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;
}

public class UpdateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;
}
