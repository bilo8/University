using Microsoft.AspNetCore.Mvc;
using University.BLL.ResponseResult;
using University.BLL.DTOs;
using University.BLL.Interfaces;

namespace University.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(
        IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse>> GetAll()
    {
        var response = await _registrationService.GetAllAsync();

        return StatusCode((int)response.Status, response);
    }

    [HttpGet("{registrationId:int}")]
    public async Task<ActionResult<ApiResponse>> GetById(int registrationId)
    {
        var response =
            await _registrationService.GetByIdAsync(registrationId);

        return StatusCode((int)response.Status, response);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse>> GetByStudent(
        int studentId,
        [FromQuery] int? semesterId = null)
    {
        var response =
            await _registrationService.GetByStudentAsync(
                studentId,
                semesterId);

        return StatusCode((int)response.Status, response);
    }

    [HttpGet("course/{courseId:int}/semester/{semesterId:int}")]
    public async Task<ActionResult<ApiResponse>> GetByCourse(
        int courseId,
        int semesterId)
    {
        var response =
            await _registrationService.GetByCourseAsync(
                courseId,
                semesterId);

        return StatusCode((int)response.Status, response);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse>> RegisterStudent(
        [FromBody] CreateRegistrationDto registrationDto)
    {
        var response =
            await _registrationService.RegisterStudentAsync(registrationDto);

        return StatusCode((int)response.Status, response);
    }

    [HttpDelete("{registrationId:int}")]
    public async Task<ActionResult<ApiResponse>> CancelRegistration(
        int registrationId)
    {
        var response =
            await _registrationService.CancelRegistrationAsync(registrationId);

        return StatusCode((int)response.Status, response);
    }
}