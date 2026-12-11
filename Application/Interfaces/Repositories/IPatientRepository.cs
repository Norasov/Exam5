using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IPatientRepository
{
    Task<bool> AddPatientAsync(Patient patient);
    Task<bool> UpdatePatientAsync(Patient patient);
    Task<bool> PatchPatientAsync(Patient patient);
    Task<PagedResult<Patient>> GetPatientsAsync(PatientFilter filter);
    Task<Patient?> GetPatientAsync(int id);
    Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);
}
