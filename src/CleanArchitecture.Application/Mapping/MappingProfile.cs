using AutoMapper;
using CleanArchitecture.Application.DTOs.Materials;
using CleanArchitecture.Application.DTOs.Patient;
using CleanArchitecture.Domain.Entities.Materials;
using CleanArchitecture.Domain.Entities.Patient;

namespace CleanArchitecture.Application.Mapping;
public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<MaterialsCreateDto, Material>();
        CreateMap<MaterialsUpdateDto, Material>();
        CreateMap<PatientCreateDto, Patient>();
        CreateMap<PatientUpdateDto, Patient>();
    }
}
