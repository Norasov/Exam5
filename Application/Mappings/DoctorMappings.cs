using Application.DTOs.Doctors;
using Domain.Models;

namespace Application.Mappings;

public static class DoctorMappings
{
    public static DoctorDTO ToDto(this Doctor d) => new()
    {
        FullName = d.FullName,
        Specialty = d.Specialty,
        HireDat = d.HireDat,
        IsActive = d.IsActive
    };
}
