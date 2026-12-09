using System.ComponentModel.DataAnnotations;

namespace University.DAL.Entities;

public class Student
{
    public int StudentId { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    public ICollection<Registration> Registrations { get; set; }
        = new List<Registration>();
}