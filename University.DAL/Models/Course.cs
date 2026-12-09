using System.ComponentModel.DataAnnotations;

namespace University.DAL.Entities;

public class Course
{
    public int CourseId { get; set; }

    [Required]
    [MaxLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string CourseName { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Credits { get; set; }

    public ICollection<Registration> Registrations { get; set; }
        = new List<Registration>();
}