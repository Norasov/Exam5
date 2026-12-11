using Application.DTOs.DoctorDtos;
using Domain.Models;

namespace Application.Mappings;

public static class DoctorMappings
{
    public static DoctorDto ToDto(this Doctor d) => new()
    {
        FullName = d.FullName,
        Specialty = d.Specialty,
        HireDat = d.HireDat,
        IsActive = d.IsActive
    };
}
