using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models;

public class Teacher
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Specialization { get; set; }

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
