using API.Extensions;
using Application.DTOs.DoctorDtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V2;

[Authorize]
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class DoctorsController(IDoctorService service) : ControllerBase
{
    private readonly IDoctorService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetDoctors([FromQuery] DoctorFilter filter)
    {
        var doctors = await _service.GetDoctorsAsync(filter);
        if(!doctors.Success)
            return this.ToActionResult(doctors);

        var dataDoctors = new PagedResult<DoctorV2Dto>
        {
            Data = doctors.Data!.Data.Select(d => new DoctorV2Dto {FullName = d.FullName, Specialty = d.Specialty, HireDate = d.HireDat, IsActive = d.IsActive}).ToList(),
            Page = doctors.Data.Page,
            PageSize = doctors.Data.PageSize,
            TotalCount = doctors.Data.TotalCount
        };

        return this.ToActionResult(
            GenericResponse<PagedResult<DoctorV2Dto>>.Ok(dataDoctors, doctors.Message, doctors.Code));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDoctor(int id)
    {
        var doctor = await _service.GetDoctorAsync(id);
        if(!doctor.Success)
            return this.ToActionResult(doctor);

        var d = doctor.Data!;
        var dataDoctor = new DoctorV2Dto {FullName = d.FullName, Specialty = d.Specialty, HireDate = d.HireDat, IsActive = d.IsActive};

        return this.ToActionResult(
            GenericResponse<DoctorV2Dto>.Ok(dataDoctor, doctor.Message, doctor.Code));
    }

    [Authorize(Roles = AppRoles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> AddDoctor(SaveDoctorV2Dto dto)
    {
        var add = await _service.AddDoctorAsync(new DoctorDto {FullName = dto.FullName, Specialty = dto.Specialty, HireDat = dto.HireDate});
        return this.ToActionResult(add);
    }

    [Authorize(Policy = AppPolicies.RegistryDepartment)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDoctor(SaveDoctorV2Dto dto, int id)
    {
        var update = await _service.UpdateDoctorAsync(new DoctorDto {FullName = dto.FullName, Specialty = dto.Specialty, HireDat = dto.HireDate}, id);
        return this.ToActionResult(update);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> PatchDoctor(DeactivateDoctorDto deactivateDoctorDto, int id)
    {
        var patch = await _service.PatchDoctorAsync(deactivateDoctorDto, id);
        return this.ToActionResult(patch);
    }
}
