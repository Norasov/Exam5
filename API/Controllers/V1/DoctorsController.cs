using API.Extensions;
using Application.DTOs.DoctorDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Constants;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class DoctorsController(IDoctorService service) : ControllerBase
{
    private readonly IDoctorService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetDoctors([FromQuery] DoctorFilter filter)
    {
        var doctors = await _service.GetDoctorsAsync(filter);
        return this.ToActionResult(doctors);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDoctor(int id)
    {
        var doctor = await _service.GetDoctorAsync(id);
        return this.ToActionResult(doctor);
    }

    [Authorize(Roles = AppRoles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> AddDoctor(DoctorDto doctorDto)
    {
        var add = await _service.AddDoctorAsync(doctorDto);
        return this.ToActionResult(add);
    }

    [Authorize(Policy = AppPolicies.RegistryDepartment)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDoctor(DoctorDto doctorDto, int id)
    {
        var update = await _service.UpdateDoctorAsync(doctorDto, id);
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
