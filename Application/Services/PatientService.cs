using Application.DTOs.PatientDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class PatientService(IPatientRepository repository, IMemoryCache cache) : IPatientService
{
    // Списки кэшируются по фильтру. При любой записи увеличиваем версию —
    // все старые ключи списков сразу перестают использоваться и сами истекут.
    private const string ListVersionKey = "patients:version";
    private readonly IPatientRepository _repository = repository;
    private readonly IMemoryCache _cache = cache;

    private static string PatientKey(int id) => $"patients:{id}";

    private int ListVersion => _cache.GetOrCreate(ListVersionKey, entry =>
    {
        entry.Priority = CacheItemPriority.NeverRemove;
        return 0;
    });

    private string ListKey(PatientFilter f) =>
        $"patients:v{ListVersion}:{f.FullName}:{f.Phone}:{f.BirthDate}:{f.IsActive}:{f.Page}:{f.PageSize}";

    private void InvalidateCache(int? id = null)
    {
        _cache.Set(ListVersionKey, ListVersion + 1,
            new MemoryCacheEntryOptions { Priority = CacheItemPriority.NeverRemove });

        if (id is not null)
            _cache.Remove(PatientKey(id.Value));
    }

    public async Task<GenericResponse<bool>> AddPatientAsync(PatientDto patientDto)
    {
        if (string.IsNullOrWhiteSpace(patientDto.FullName))
            return GenericResponse<bool>.Fail("Вам необходимо написать полное имя пациента.");

        if (string.IsNullOrWhiteSpace(patientDto.Phone))
            return GenericResponse<bool>.Fail("Вам необходимо заполнить номер телефона.");

        if (await _repository.PhoneExistsAsync(patientDto.Phone.Trim()))
            return GenericResponse<bool>.Fail("Пациент c таким номером телефона уже существует.", 409);

        Patient patient = new()
        {
            FullName = patientDto.FullName.Trim(),
            Phone = patientDto.Phone.Trim(),
            BirthDate = patientDto.BirthDate
        };

        var add = await _repository.AddPatientAsync(patient);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        InvalidateCache();

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<PatientDto>> GetPatientAsync(int id)
    {
        if (_cache.TryGetValue(PatientKey(id), out PatientDto? cached))
            return GenericResponse<PatientDto>.Ok(cached!);

        var patient = await _repository.GetPatientAsync(id);
        if (patient is null)
            return GenericResponse<PatientDto>.Fail("Нет пациента с таким идентификатором.", 404);

        var dto = patient.ToDto();
        _cache.Set(PatientKey(id), dto, TimeSpan.FromMinutes(10));

        return GenericResponse<PatientDto>.Ok(dto);
    }

    public async Task<GenericResponse<PagedResult<PatientDto>>> GetPatientsAsync(PatientFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        filter.FullName = string.IsNullOrWhiteSpace(filter.FullName) ? null : filter.FullName.Trim();
        filter.Phone = string.IsNullOrWhiteSpace(filter.Phone) ? null : filter.Phone.Trim();

        var key = ListKey(filter);
        if (_cache.TryGetValue(key, out PagedResult<PatientDto>? cached))
            return GenericResponse<PagedResult<PatientDto>>.Ok(cached!);

        var result = await _repository.GetPatientsAsync(filter);

        var dto = new PagedResult<PatientDto>
        {
            Data = result.Data.Select(p => p.ToDto()).ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };

        _cache.Set(key, dto, TimeSpan.FromMinutes(10));

        return GenericResponse<PagedResult<PatientDto>>.Ok(dto);
    }

    public async Task<GenericResponse<bool>> PatchPatientAsync(DeactivatePatientDto deactivatePatientDto, int id)
    {
        var patch = await _repository.GetPatientAsync(id);
        if (patch is null)
            return GenericResponse<bool>.Fail("Нет пациента с таким идентификатором.", 404);

        patch.IsActive = deactivatePatientDto.IsActive;

        var updated = await _repository.PatchPatientAsync(patch);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        InvalidateCache(id);

        return GenericResponse<bool>.Ok(updated);
    }

    public async Task<GenericResponse<bool>> UpdatePatientAsync(PatientDto patientDto, int id)
    {
        var update = await _repository.GetPatientAsync(id);
        if (update is null)
            return GenericResponse<bool>.Fail("Нет пациента с таким идентификатором.", 404);

        if (string.IsNullOrWhiteSpace(patientDto.FullName))
            return GenericResponse<bool>.Fail("Вам необходимо написать полное имя пациента.");

        if (string.IsNullOrWhiteSpace(patientDto.Phone))
            return GenericResponse<bool>.Fail("Вам необходимо заполнить номер телефона.");

        if (await _repository.PhoneExistsAsync(patientDto.Phone.Trim(), id))
            return GenericResponse<bool>.Fail("Пациент c таким номером телефона уже существует.", 409);

        update.FullName = patientDto.FullName.Trim();
        update.Phone = patientDto.Phone.Trim();
        update.BirthDate = patientDto.BirthDate;

        var updated = await _repository.UpdatePatientAsync(update);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        InvalidateCache(id);

        return GenericResponse<bool>.Ok(updated);
    }
}
