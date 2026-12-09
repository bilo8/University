namespace University.DAL.Entities;

public class Registration
{
    public int RegistrationId { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
}