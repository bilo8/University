using Microsoft.EntityFrameworkCore;
using University.DAL.Data;
using University.DAL.Models;

namespace University.DAL.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly UniversityDbContext _context;

    public RegistrationRepository(UniversityDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Registration>> GetAllAsync()
    {
        return await _context.Registrations
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Registration?> GetByIdAsync(int registrationId)
    {
        return await _context.Registrations
            .FirstOrDefaultAsync(r => r.RegistrationId == registrationId);
    }

    public async Task<IReadOnlyList<Registration>> GetByStudentAsync(
        int studentId,
        int? semesterId = null)
    {
        var query = _context.Registrations
            .AsNoTracking()
            .Where(r => r.StudentId == studentId);

        if (semesterId.HasValue)
        {
            query = query.Where(r => r.SemesterId == semesterId.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyList<Registration>> GetByCourseAsync(
        int courseId,
        int semesterId)
    {
        return await _context.Registrations
            .AsNoTracking()
            .Where(r => r.CourseId == courseId &&
                        r.SemesterId == semesterId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(
        int studentId,
        int courseId,
        int semesterId)
    {
        return await _context.Registrations
            .AnyAsync(r => r.StudentId == studentId &&
                           r.CourseId == courseId &&
                           r.SemesterId == semesterId);
    }

    public async Task AddAsync(Registration registration)
    {
        await _context.Registrations.AddAsync(registration);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Registration registration)
    {
        _context.Registrations.Remove(registration);
        await _context.SaveChangesAsync();
    }
}