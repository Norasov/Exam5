using Application.DTOs.DoctorDtos;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IDoctorService
{
    Task<GenericResponse<bool>> AddDoctorAsync(DoctorDto doctorDto);
    Task<GenericResponse<bool>> UpdateDoctorAsync(DoctorDto doctorDto, int id);
    Task<GenericResponse<bool>> PatchDoctorAsync(DeactivateDoctorDto deactivateDoctorDto, int id);
    Task<GenericResponse<PagedResult<DoctorDto>>> GetDoctorsAsync(DoctorFilter filter);
    Task<GenericResponse<DoctorDto>> GetDoctorAsync(int id);
}
