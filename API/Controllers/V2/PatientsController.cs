using API.Extensions;
using Application.DTOs.PatientDtos;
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
public class PatientsController(IPatientService service) : ControllerBase
{
    private readonly IPatientService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] PatientFilter filter)
    {
        var patients = await _service.GetPatientsAsync(filter);
        if(!patients.Success)
            return this.ToActionResult(patients);

        var dataPatients = new PagedResult<PatientV2Dto>
        {
            Data = patients.Data!.Data.Select(p => new PatientV2Dto {Name = p.FullName, Phone = p.Phone, BirthDate = p.BirthDate, IsActive = p.IsActive}).ToList(),
            Page = patients.Data.Page,
            PageSize = patients.Data.PageSize,
            TotalCount = patients.Data.TotalCount
        };

        return this.ToActionResult(
            GenericResponse<PagedResult<PatientV2Dto>>.Ok(dataPatients, patients.Message, patients.Code));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPatient(int id)
    {
        var patient = await _service.GetPatientAsync(id);
        if(!patient.Success)
            return this.ToActionResult(patient);

        var p = patient.Data!;
        var dataPatient = new PatientV2Dto {Name = p.FullName, Phone = p.Phone, BirthDate = p.BirthDate, IsActive = p.IsActive};

        return this.ToActionResult(
            GenericResponse<PatientV2Dto>.Ok(dataPatient, patient.Message, patient.Code));
    }

    [Authorize(Roles = AppRoles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> AddPatient(SavePatientV2Dto dto)
    {
        var add = await _service.AddPatientAsync(new PatientDto {FullName = dto.Name, Phone = dto.Phone, BirthDate = dto.BirthDate});
        return this.ToActionResult(add);
    }

    [Authorize(Policy = AppPolicies.RegistryDepartment)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePatient(SavePatientV2Dto dto, int id)
    {
        var update = await _service.UpdatePatientAsync(new PatientDto {FullName = dto.Name, Phone = dto.Phone, BirthDate = dto.BirthDate}, id);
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
