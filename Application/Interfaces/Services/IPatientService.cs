using Application.DTOs.PatientDtos;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IPatientService
{
    Task<GenericResponse<bool>> AddPatientAsync(PatientDto patientDto);
    Task<GenericResponse<bool>> UpdatePatientAsync(PatientDto patientDto, int id);
    Task<GenericResponse<bool>> PatchPatientAsync(DeactivatePatientDto deactivatePatientDto, int id);
    Task<GenericResponse<PagedResult<PatientDto>>> GetPatientsAsync(PatientFilter filter);
    Task<GenericResponse<PatientDto>> GetPatientAsync(int id);
}
