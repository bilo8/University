using University.DAL.Models;

namespace University.DAL.Repositories;

public interface IRegistrationRepository
{
    Task<IReadOnlyList<Registration>> GetAllAsync();
    Task<Registration?> GetByIdAsync(int registrationId);

    Task<IReadOnlyList<Registration>> GetByStudentAsync(
        int studentId,
        int? semesterId = null);

    Task<IReadOnlyList<Registration>> GetByCourseAsync(
        int courseId,
        int semesterId);

    Task<bool> ExistsAsync(
        int studentId,
        int courseId,
        int semesterId);

    Task AddAsync(Registration registration);
    Task RemoveAsync(Registration registration);
}