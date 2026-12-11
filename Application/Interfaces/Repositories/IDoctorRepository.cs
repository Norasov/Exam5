using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IDoctorRepository
{
    Task<bool> AddDoctorAsync(Doctor doctor);
    Task<bool> UpdateDoctorAsync(Doctor doctor);
    Task<bool> PatchDoctorAsync(Doctor doctor);
    Task<PagedResult<Doctor>> GetDoctorsAsync(DoctorFilter filter);
    Task<Doctor?> GetDoctorAsync(int id);
}