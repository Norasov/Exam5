using Application.DTOs.Patients;
using Application.HttpStatusCodes;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IPatientService
{
    Task<ServiceStatusCodes<bool>> AddPatientAsync(PatientDTO patientDTO);
    Task<ServiceStatusCodes<bool>> UpdatePatientAsync(PatientDTO patientDTO, int id);
    Task<ServiceStatusCodes<bool>> PatchPatientAsync(DeactivatePatientDTO patientDTO, int id);
    Task<ServiceStatusCodes<PagedResult<PatientDTO>>> GetPatientsAsync(PatientFilter filter);
    Task<ServiceStatusCodes<PatientDTO>> GetPatientAsync(int id);
}
