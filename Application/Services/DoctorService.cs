using Application.DTOs.DoctorDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class DoctorService(IDoctorRepository repository, IMemoryCache cache) : IDoctorService
{
    // Списки кэшируются по фильтру. При любой записи увеличиваем версию —
    // все старые ключи списков сразу перестают использоваться и сами истекут.
    private const string ListVersionKey = "doctors:version";
    private readonly IDoctorRepository _repository = repository;
    private readonly IMemoryCache _cache = cache;

    private static string DoctorKey(int id) => $"doctors:{id}";

    private int ListVersion => _cache.GetOrCreate(ListVersionKey, entry =>
    {
        entry.Priority = CacheItemPriority.NeverRemove;
        return 0;
    });

    private string ListKey(DoctorFilter f) =>
        $"doctors:v{ListVersion}:{f.FullName}:{f.Specialty}:{f.Hiredat}:{f.IsActive}:{f.Page}:{f.PageSize}";

    private void InvalidateCache(int? id = null)
    {
        _cache.Set(ListVersionKey, ListVersion + 1,
            new MemoryCacheEntryOptions { Priority = CacheItemPriority.NeverRemove });

        if (id is not null)
            _cache.Remove(DoctorKey(id.Value));
    }

    public async Task<GenericResponse<bool>> AddDoctorAsync(DoctorDto doctorDto)
    {
        if (string.IsNullOrWhiteSpace(doctorDto.FullName))
            return GenericResponse<bool>.Fail("Необходимо заполнить полное имя.");

        if (string.IsNullOrWhiteSpace(doctorDto.Specialty))
            return GenericResponse<bool>.Fail("Необходимо заполнить специальность.");

        Doctor doctor = new()
        {
            FullName = doctorDto.FullName.Trim(),
            Specialty = doctorDto.Specialty.Trim(),
            HireDat = doctorDto.HireDat
        };

        var add = await _repository.AddDoctorAsync(doctor);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        InvalidateCache();

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<DoctorDto>> GetDoctorAsync(int id)
    {
        if (_cache.TryGetValue(DoctorKey(id), out DoctorDto? cached))
            return GenericResponse<DoctorDto>.Ok(cached!);

        var doctor = await _repository.GetDoctorAsync(id);
        if (doctor is null)
            return GenericResponse<DoctorDto>.Fail("Нет доктора с таким идентификатором.", 404);

        var dto = doctor.ToDto();
        _cache.Set(DoctorKey(id), dto, TimeSpan.FromMinutes(10));

        return GenericResponse<DoctorDto>.Ok(dto);
    }

    public async Task<GenericResponse<PagedResult<DoctorDto>>> GetDoctorsAsync(DoctorFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        filter.FullName = string.IsNullOrWhiteSpace(filter.FullName) ? null : filter.FullName.Trim();
        filter.Specialty = string.IsNullOrWhiteSpace(filter.Specialty) ? null : filter.Specialty.Trim();

        var key = ListKey(filter);
        if (_cache.TryGetValue(key, out PagedResult<DoctorDto>? cached))
            return GenericResponse<PagedResult<DoctorDto>>.Ok(cached!);

        var result = await _repository.GetDoctorsAsync(filter);

        var dto = new PagedResult<DoctorDto>
        {
            Data = result.Data.Select(d => d.ToDto()).ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };

        _cache.Set(key, dto, TimeSpan.FromMinutes(10));

        return GenericResponse<PagedResult<DoctorDto>>.Ok(dto);
    }

    public async Task<GenericResponse<bool>> PatchDoctorAsync(DeactivateDoctorDto deactivateDoctorDto, int id)
    {
        var patch = await _repository.GetDoctorAsync(id);
        if (patch is null)
            return GenericResponse<bool>.Fail("Нет доктора с таким идентификатором.", 404);

        patch.IsActive = deactivateDoctorDto.IsActive;

        var updated = await _repository.PatchDoctorAsync(patch);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        InvalidateCache(id);

        return GenericResponse<bool>.Ok(updated);
    }

    public async Task<GenericResponse<bool>> UpdateDoctorAsync(DoctorDto doctorDto, int id)
    {
        var update = await _repository.GetDoctorAsync(id);
        if (update is null)
            return GenericResponse<bool>.Fail("Нет доктора с таким идентификатором.", 404);

        if (string.IsNullOrWhiteSpace(doctorDto.FullName))
            return GenericResponse<bool>.Fail("Необходимо заполнить полное имя.");

        if (string.IsNullOrWhiteSpace(doctorDto.Specialty))
            return GenericResponse<bool>.Fail("Необходимо заполнить специальность.");

        update.FullName = doctorDto.FullName.Trim();
        update.Specialty = doctorDto.Specialty.Trim();
        update.HireDat = doctorDto.HireDat;

        var updated = await _repository.UpdateDoctorAsync(update);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        InvalidateCache(id);

        return GenericResponse<bool>.Ok(updated);
    }
}
