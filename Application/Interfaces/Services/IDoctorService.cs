using Application.DTOs.Doctors;
using Application.HttpStatusCodes;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IDoctorService
{
    Task<ServiceStatusCodes<bool>> AddDoctorAsync(DoctorDTO doctorDTO);
    Task<ServiceStatusCodes<bool>> UpdateDoctorAsync(DoctorDTO doctorDTO, int id);
    Task<ServiceStatusCodes<bool>> PatchDoctorAsync(DeactivateDoctorDTO deactivateDoctorDTO, int id);
    Task<ServiceStatusCodes<PagedResult<DoctorDTO>>> GetDoctorsAsync(DoctorFilter filter);
    Task<ServiceStatusCodes<DoctorDTO>> GetDoctorAsync(int id);

}
