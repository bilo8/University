using AutoMapper;
using University.BLL.DTOs;
using University.DAL.Models;

namespace University.BLL.Mapping;

public class RegistrationProfile : Profile
{
    public RegistrationProfile()
    {
        CreateMap<Registration, RegistrationDto>();
        CreateMap<CreateRegistrationDto, Registration>();
    }
}