using AutoMapper;
using University.BLL.DTOs;
using University.BLL.Interfaces;
using University.BLL.ResponseResult;
using University.DAL.Models;
using University.DAL.Repositories;

namespace University.BLL.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IMapper _mapper;

    public RegistrationService(
        IRegistrationRepository registrationRepository,
        IMapper mapper)
    {
        _registrationRepository = registrationRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var registrations = await _registrationRepository.GetAllAsync();

        if (registrations.Count == 0)
        {
            return new ApiResponse(
                null,
                "No registrations found.",
                ApiResponseCode.NoContent);
        }

        var registrationDtos =
            _mapper.Map<List<RegistrationDto>>(registrations);

        return new ApiResponse(
            registrationDtos,
            "Registrations retrieved successfully.");
    }

    public async Task<ApiResponse> GetByIdAsync(int registrationId)
    {
        var registration =
            await _registrationRepository.GetByIdAsync(registrationId);

        if (registration is null)
        {
            return new ApiResponse(
                null,
                "Registration not found.",
                ApiResponseCode.NotFound);
        }

        var registrationDto = _mapper.Map<RegistrationDto>(registration);

        return new ApiResponse(registrationDto, "Registration found.");
    }

    public async Task<ApiResponse> GetByStudentAsync(
        int studentId,
        int? semesterId = null)
    {
        var registrations =
            await _registrationRepository.GetByStudentAsync(
                studentId,
                semesterId);

        var registrationDtos =
            _mapper.Map<List<RegistrationDto>>(registrations);

        return new ApiResponse(
            registrationDtos,
            "Student registrations retrieved successfully.");
    }

    public async Task<ApiResponse> GetByCourseAsync(
        int courseId,
        int semesterId)
    {
        var registrations =
            await _registrationRepository.GetByCourseAsync(
                courseId,
                semesterId);

        var registrationDtos =
            _mapper.Map<List<RegistrationDto>>(registrations);

        return new ApiResponse(
            registrationDtos,
            "Course registrations retrieved successfully.");
    }

    public async Task<ApiResponse> RegisterStudentAsync(
        CreateRegistrationDto registrationDto)
    {
        var alreadyRegistered =
            await _registrationRepository.ExistsAsync(
                registrationDto.StudentId,
                registrationDto.CourseId,
                registrationDto.SemesterId);

        if (alreadyRegistered)
        {
            return new ApiResponse(
                null,
                "The student is already registered for this course in this semester.",
                ApiResponseCode.Conflict);
        }

        var registration = _mapper.Map<Registration>(registrationDto);

        await _registrationRepository.AddAsync(registration);

        var resultDto = _mapper.Map<RegistrationDto>(registration);

        return new ApiResponse(
            resultDto,
            "Registration created successfully.",
            ApiResponseCode.Created);
    }

    public async Task<ApiResponse> CancelRegistrationAsync(
        int registrationId)
    {
        var registration =
            await _registrationRepository.GetByIdAsync(registrationId);

        if (registration is null)
        {
            return new ApiResponse(
                null,
                "Registration not found.",
                ApiResponseCode.NotFound);
        }

        await _registrationRepository.RemoveAsync(registration);

        return new ApiResponse(
            null,
            "Registration cancelled successfully.",
            ApiResponseCode.Success);
    }
}