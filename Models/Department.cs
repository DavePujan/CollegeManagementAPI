using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI.Models;

public class Department
{
    [Key]
    public int DepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
