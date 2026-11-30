using Application.DTOs.Patients;
using Domain.Models;

namespace Application.Mappings;

public static class PatientMappings
{
    public static PatientDTO ToDto(this Patient p) => new()
    {
        FullName = p.FullName,
        Phone = p.Phone,
        BirthDate = p.BirthDate,
        IsActive = p.IsActive
    };
}
