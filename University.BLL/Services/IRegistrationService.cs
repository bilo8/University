using University.BLL.DTOs;
using University.BLL.ResponseResult;

namespace University.BLL.Interfaces;

public interface IRegistrationService
{
    Task<ApiResponse> GetAllAsync();
    Task<ApiResponse> GetByIdAsync(int registrationId);

    Task<ApiResponse> GetByStudentAsync(
        int studentId,
        int? semesterId = null);

    Task<ApiResponse> GetByCourseAsync(
        int courseId,
        int semesterId);

    Task<ApiResponse> RegisterStudentAsync(
        CreateRegistrationDto registrationDto);

    Task<ApiResponse> CancelRegistrationAsync(int registrationId);
}