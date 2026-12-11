using API.Extensions;
using Application.DTOs.PatientDtos;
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
public class PatientsController(IPatientService service) : ControllerBase
{
    private readonly IPatientService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] PatientFilter filter)
    {
        var patients = await _service.GetPatientsAsync(filter);
        return this.ToActionResult(patients);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPatient(int id)
    {
        var patient = await _service.GetPatientAsync(id);
        return this.ToActionResult(patient);
    }

    [Authorize(Roles = AppRoles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> AddPatient(PatientDto patientDto)
    {
        var add = await _service.AddPatientAsync(patientDto);
        return this.ToActionResult(add);
    }

    [Authorize(Policy = AppPolicies.RegistryDepartment)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePatient(PatientDto patientDto, int id)
    {
        var update = await _service.UpdatePatientAsync(patientDto, id);
        return this.ToActionResult(update);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> PatchPatient(DeactivatePatientDto deactivatePatientDto, int id)
    {
        var patch = await _service.PatchPatientAsync(deactivatePatientDto, id);
        return this.ToActionResult(patch);
    }
}
