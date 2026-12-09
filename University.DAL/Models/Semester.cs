using System.ComponentModel.DataAnnotations;

namespace University.DAL.Entities;

public class Semester
{
    public int SemesterId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public ICollection<Registration> Registrations { get; set; }
        = new List<Registration>();
}